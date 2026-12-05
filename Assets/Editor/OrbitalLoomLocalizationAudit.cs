using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using OrbitalLoom.Core;
using OrbitalLoom.Gameplay;
using UnityEditor;
using UnityEngine;

namespace OrbitalLoom.Editor
{
    public static class OrbitalLoomLocalizationAudit
    {
        private sealed class Candidate
        {
            public string source;
            public string value;
        }

        public static void Run()
        {
            var findings = new List<Candidate>();
            var campaignAsset = Resources.Load<TextAsset>("EnergyBoxes");
            if (campaignAsset == null) throw new InvalidOperationException("EnergyBoxes resource not found.");
            var campaign = EnergyBoxCampaign.Parse(campaignAsset.text);

            AddJsonStrings(JToken.Parse(campaignAsset.text), "$", findings);
            AddScriptLiterals(findings);
            AddRealmArchiveCompositions(campaign.levels, findings);
            AddTutorialCompositions(campaign.levels, findings);
            AddGameplayCompositions(campaign.levels, findings);
            findings.Add(new Candidate { source = "runtime: solved tutorial status", value = "遗迹已苏醒 · 所有目标均满足" });

            var unique = findings.GroupBy(x => x.value).ToDictionary(g => g.Key, g => string.Join(" | ", g.Select(x => x.source).Distinct()));
            var missing = new List<string>();
            foreach (var entry in unique)
            {
                string translated = OrbitalLoomLocalization.AuditEnglish(entry.Key, campaign.levels);
                if (translated.Contains("[TRANSLATION MISSING]") || ContainsHan(translated))
                    missing.Add(entry.Value + "\n  SOURCE: " + entry.Key + "\n  OUTPUT: " + translated);
            }

            string reportPath = Path.GetFullPath("Builds/Localization-Audit.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(reportPath));
            var probes = new[] { "H 未装", "月未装", "星未装", "日未装", "H 未装 / I 未装", "月未装 / 星未装 / 日未装" }
                .Select(value => value + " => " + OrbitalLoomLocalization.AuditEnglish(value, campaign.levels));
            File.WriteAllText(reportPath,
                "Candidates=" + findings.Count + "\nUnique=" + unique.Count + "\nMissing=" + missing.Count + "\n\nPROBES\n" +
                string.Join("\n", probes) + "\n\n" + string.Join("\n\n", missing),
                new UTF8Encoding(false));
            Debug.Log("[Orbital Loom] LOCALIZATION_AUDIT candidates=" + findings.Count + " unique=" + unique.Count + " missing=" + missing.Count + " report=" + reportPath);
            EditorApplication.delayCall += () => EditorApplication.Exit(missing.Count == 0 ? 0 : 1);
        }

        private static void AddJsonStrings(JToken token, string path, List<Candidate> findings)
        {
            if (token is JObject obj)
            {
                foreach (var property in obj.Properties()) AddJsonStrings(property.Value, path + "." + property.Name, findings);
            }
            else if (token is JArray array)
            {
                for (int i = 0; i < array.Count; i++) AddJsonStrings(array[i], path + "[" + i + "]", findings);
            }
            else if (token.Type == JTokenType.String)
            {
                string value = token.Value<string>();
                if (ContainsHan(value)) findings.Add(new Candidate { source = "EnergyBoxes.json:" + path, value = value });
            }
        }

        private static void AddScriptLiterals(List<Candidate> findings)
        {
            const string root = "Assets/Scripts";
            var literal = new Regex("\"(?:\\\\.|[^\"\\\\])*\"");
            foreach (string path in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                if (path.EndsWith("OrbitalLoomLocalization.cs", StringComparison.OrdinalIgnoreCase)) continue;
                string source = File.ReadAllText(path, Encoding.UTF8);
                foreach (Match match in literal.Matches(source))
                {
                    string value;
                    try { value = Regex.Unescape(match.Value.Substring(1, match.Value.Length - 2)); }
                    catch (ArgumentException) { continue; }
                    if (!ContainsHan(value)) continue;
                    int line = 1;
                    for (int i = 0; i < match.Index; i++) if (source[i] == '\n') line++;
                    findings.Add(new Candidate { source = path + ":" + line, value = value });
                }
            }
        }

        private static void AddRealmArchiveCompositions(EnergyBoxLevel[] levels, List<Candidate> findings)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                string label = (i + 1).ToString("00") + "  " + levels[i].title;
                Add("realm archive button " + (i + 1) + " incomplete", label, findings);
                Add("realm archive button " + (i + 1) + " complete", label + " ✓", findings);
            }
        }

        private static void AddTutorialCompositions(EnergyBoxLevel[] levels, List<Candidate> findings)
        {
            foreach (var level in levels)
            {
                var guide = new BoxTutorial(true, true, false, level);
                var stage = typeof(BoxTutorial).GetField("<Stage>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var caption = typeof(BoxTutorial).GetField("installCaption", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                var routeName = typeof(BoxTutorial).GetField("routeName", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                for (int value = 0; value <= 14; value++)
                {
                    stage.SetValue(guide, value);
                    Add("tutorial:" + level.id + ":heading:" + value, guide.Heading, findings);
                    if (value != 14) Add("tutorial:" + level.id + ":instruction:" + value, guide.Instruction, findings);
                }
                foreach (string install in new[] { "装转向件", "装棱镜", "装等分件" })
                {
                    caption.SetValue(guide, install); stage.SetValue(guide, 13);
                    Add("tutorial:" + level.id + ":install:" + install, guide.Instruction, findings);
                }
                foreach (var choice in level.nodes.SelectMany(n => n.choices))
                {
                    routeName.SetValue(guide, choice.name); stage.SetValue(guide, 14);
                    Add("tutorial:" + level.id + ":route:" + choice.name, guide.Instruction, findings);
                }
            }
            foreach (bool split in new[] { false, true })
                foreach (bool runes in new[] { false, true })
                {
                    var guide = new BoxTutorial(true, split, runes);
                    var stage = typeof(BoxTutorial).GetField("<Stage>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    for (int value = 0; value <= 10; value++)
                    {
                        stage.SetValue(guide, value);
                        Add("tutorial:legacy:" + split + ":" + runes + ":heading:" + value, guide.Heading, findings);
                        Add("tutorial:legacy:" + split + ":" + runes + ":instruction:" + value, guide.Instruction, findings);
                    }
                }
        }

        private static void AddGameplayCompositions(EnergyBoxLevel[] levels, List<Candidate> findings)
        {
            foreach (var level in levels)
            {
                var session = new EnergyBoxSession(level);
                string prefix = "gameplay:" + level.id + ":";
                Add(prefix + "initial message", session.Message, findings);
                Add(prefix + "goal summary", session.GoalSummary, findings);
                Add(prefix + "learning question", session.LearningQuestion, findings);
                Add(prefix + "spatial report", session.SpatialReport, findings);
                AddNodeCaptions(level, session, prefix, findings);
                foreach (var goal in level.nodes.Where(n => n.kind == "goal"))
                    Add(prefix + "goal report " + goal.id, session.GoalReport(goal), findings);
                for (int i = 0; i < session.Sockets.Length; i++)
                    Add(prefix + "link description " + session.Sockets[i].id, session.LinkDescription(i), findings);
                foreach (var node in level.nodes)
                {
                    session.Examine(node.id);
                    Add(prefix + "inspect " + node.id, session.Message, findings);
                }
                for (int i = 0; i < 3; i++)
                {
                    session.Hint();
                    Add(prefix + "hint " + (i + 1), session.Message, findings);
                }
                session.Test();
                session.Tick(100f);
                Add(prefix + "test result", session.Message, findings);
                Add(prefix + "failure detail", session.FailureDetail, findings);
                if (session.Diagnosis != null)
                {
                    Add(prefix + "diagnosis category", session.Diagnosis.Category, findings);
                    Add(prefix + "diagnosis question", session.Diagnosis.Question, findings);
                    Add(prefix + "diagnosis evidence", session.Diagnosis.Evidence, findings);
                    Add(prefix + "beat stamp", session.Diagnosis.Stamp(true), findings);
                    Add(prefix + "second stamp", session.Diagnosis.Stamp(false), findings);
                }
                foreach (var node in level.nodes.Where(n => n.kind == "goal"))
                    Add(prefix + "finished goal report " + node.id, session.GoalReport(node), findings);

                var solved = new EnergyBoxSession(level);
                for (int i = 0; i < solved.Sockets.Length; i++)
                    if (level.reference[i] > 0) solved.Set(i, level.reference[i]);
                solved.Test();
                solved.Tick(100f);
                Add(prefix + "solved result", solved.Message, findings);
                foreach (var node in level.nodes.Where(n => n.kind == "goal"))
                    Add(prefix + "solved goal report " + node.id, solved.GoalReport(node), findings);

                if (level.relic != null)
                {
                    Add(prefix + "relic title", level.relic.title, findings);
                    Add(prefix + "relic instruction", level.relic.instruction, findings);
                    Add(prefix + "relic discovery", level.relic.discovery, findings);
                    var observation = new RelicObservation(level.relic);
                    Add(prefix + "relic status misaligned", observation.Status, findings);
                    observation.SetAngle(level.relic.angle);
                    Add(prefix + "relic status aligned", observation.Status, findings);
                    observation.Record(true);
                    Add(prefix + "relic status recorded", observation.Status, findings);
                    Add(prefix + "relic overlay step misaligned", "抓住遗迹下方金环并转动，寻找完整刻纹。", findings);
                    Add(prefix + "relic overlay step aligned", "刻纹已对齐。点发光的“记录刻印”。", findings);
                    Add(prefix + "relic overlay step recorded", "刻印已记录。点发光的“返回机关”。", findings);
                }

                if (level.spatial != null) AddSpatialCompositions(level, prefix, findings);
            }
        }

        private static void AddNodeCaptions(EnergyBoxLevel level, EnergyBoxSession session, string prefix, List<Candidate> findings)
        {
            foreach (var node in level.nodes)
            {
                int slot = Array.IndexOf(session.Sockets, node);
                if (slot >= 0)
                {
                    Add(prefix + "node caption empty " + node.id, node.id.ToUpperInvariant() + " · 空", findings);
                    Add(prefix + "node caption splitter " + node.id, node.id.ToUpperInvariant() + " · 分流", findings);
                    Add(prefix + "node caption turn " + node.id, node.id.ToUpperInvariant() + " · 转向", findings);
                    foreach (var choice in node.choices)
                    {
                        Add(prefix + "installed caption " + node.id + ":" + choice.name,
                            node.id.ToUpperInvariant() + " · " + (choice.kind == "split" ? "分流" : "转向"), findings);
                        Add(prefix + "selected socket " + node.id + ":" + choice.name,
                            node.title + " · " + choice.name, findings);
                        if (choice.delay > 0)
                            Add(prefix + "wait caption " + node.id + ":" + choice.name,
                                node.title + " · 等待 " + choice.delay.ToString("0.0") + "拍", findings);
                    }
                }
                if (node.operation == "reverse") Add(prefix + "node caption " + node.id, "倒序镜", findings);
                else if (node.operation == "erase") Add(prefix + "node caption " + node.id, "退印台", findings);
                else if (node.gate.Length > 0) Add(prefix + "node caption " + node.id, "门 / " + EnergyBoxSolver.RuneText(node.gate), findings);
                else if (node.swapFrom.Length > 0) Add(prefix + "node caption " + node.id, "换 " + node.swapFrom + "→" + node.swapTo, findings);
                else if (node.rune.Length > 0) Add(prefix + "node caption " + node.id, node.rune + "印", findings);
                else if (node.kind == "source") Add(prefix + "node caption " + node.id, node.title + " · " + node.units + "格", findings);
                else if (node.kind == "goal")
                {
                    Add(prefix + "node caption " + node.id, node.title + " · " + node.units + "格" +
                        (node.code.Length > 0 ? "\n锁 " + EnergyBoxSolver.RuneText(node.code) : ""), findings);
                    Add(prefix + "goal success caption " + node.id, node.title + " · " + node.units + "/" + node.units + " ✓" +
                        (node.code.Length > 0 ? "\n实收 " + EnergyBoxSolver.RuneText(node.code) : ""), findings);
                    Add(prefix + "goal error caption " + node.id, node.title + " · 首错", findings);
                    Add(prefix + "goal unreached caption " + node.id, node.title + " · 未抵达", findings);
                }
            }
        }

        private static void AddSpatialCompositions(EnergyBoxLevel level, string prefix, List<Candidate> findings)
        {
            var rig = level.spatial;
            Add(prefix + "spatial panel title", rig.kind == "bridge" ? "空间接合 · 双桥臂" :
                rig.kind == "mirror" ? "镜面寻路 · 反射水晶" : "三声回廊 · 折返光路", findings);
            Add(prefix + "spatial panel ready", "机关已就绪，返回继续布置光路。", findings);
            Add(prefix + "spatial panel instructions", "抓住机关轴心的金环，转动手腕或沿圆周拖动；松手吸附档位。", findings);
            Add(prefix + "spatial panel path instruction", "抓住一条光路起点的金环，向前拖动展开、向后拖动收回；松手确定段数。", findings);
            Add(prefix + "spatial reading bridge", "模型刻度：轴距48cm，臂长约34cm。两端重合还须避开前层暗石。", findings);
            Add(prefix + "spatial reading mirror", "光从左向右入射；镜面法线决定反射方向。让出射束穿过水晶中心。", findings);
            Add(prefix + "spatial reading path", "模型刻度：速度30cm/拍；折返增加30cm就多走1拍。月日段数合计4。", findings);

            var session = new EnergyBoxSession(level);
            var state = new int[session.Sockets.Length];
            void Visit(int control)
            {
                if (control == rig.controls.Length)
                {
                    string report = rig.Report(level, state);
                    Add(prefix + "spatial report state " + string.Join(",", state), report, findings);
                    rig.Passes(level, state, out string reason);
                    Add(prefix + "spatial status state " + string.Join(",", state), reason, findings);
                    return;
                }
                int index = Array.FindIndex(session.Sockets, n => n.id == rig.controls[control]);
                for (int choice = 0; choice <= session.Sockets[index].choices.Length; choice++)
                {
                    state[index] = choice;
                    Visit(control + 1);
                }
                state[index] = 0;
            }
            Visit(0);
        }

        private static void Add(string source, string value, List<Candidate> findings)
        {
            if (ContainsHan(value)) findings.Add(new Candidate { source = source, value = value });
        }

        private static bool ContainsHan(string value)
        {
            foreach (char character in value)
                if (character >= '\u3400' && character <= '\u9FFF') return true;
            return false;
        }
    }
}
