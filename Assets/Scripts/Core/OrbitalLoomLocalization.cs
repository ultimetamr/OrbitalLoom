using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using OrbitalLoom.Gameplay;

namespace OrbitalLoom.Core
{
    /// <summary>Runtime Chinese/English strings for every player-facing text path.</summary>
    public static class OrbitalLoomLocalization
    {
        private static readonly Dictionary<string,string> EnglishText = BuildStaticText();
        private static bool levelTextRegistered;
#if UNITY_EDITOR
        private static bool editorAuditMode;
#endif
        public static bool English =>
#if UNITY_EDITOR
            editorAuditMode ||
#endif
            GameManager.Instance?.Settings?.language == "en";

        public static string T(string value)
        {
            if (!English || string.IsNullOrEmpty(value)) return value;
            string translated = TranslateEnglish(value);
            if (ContainsHan(translated) || translated.Contains("[TRANSLATION MISSING]"))
                return "[TRANSLATION MISSING]";
            return translated;
        }

        private static string TranslateEnglish(string value)
        {
            RegisterLevelText();
            if (EnglishText.TryGetValue(value, out var translated)) return translated;
            var match = Regex.Match(value, @"^(\d{2})  (.+?)( ✓)?$");
            if (match.Success)
            {
                string title = T(match.Groups[2].Value);
                if (!ContainsHan(title))
                    return match.Groups[1].Value + "  " + title + (match.Groups[3].Success ? " ✓" : string.Empty);
            }
            match = Regex.Match(value, @"^需要：(.+)。$");
            if (match.Success) return "Install: " + T(match.Groups[1].Value) + ".";
            match = Regex.Match(value, @"^抓住发光机关，转动手腕或沿圆周拖动；松手吸附到“(.+)”。$");
            if (match.Success) return "Grip the highlighted mechanism, rotate your wrist or drag around it, then release to snap to “" + T(match.Groups[1].Value) + "”.";
            match = Regex.Match(value, @"^已解开 (\d+) / 24$");
            if (match.Success) return "Solved " + match.Groups[1].Value + " / 24";
            match = Regex.Match(value, @"^推理提示 · (\d+) / 3$");
            if (match.Success) return "Reasoning Hint · " + match.Groups[1].Value + " / 3";
            match = Regex.Match(value, @"^第 (\d+(?:\.\d+)?) 拍$");
            if (match.Success) return "Beat " + match.Groups[1].Value;
            match = Regex.Match(value, @"^第 (\d+(?:\.\d+)?) 秒$");
            if (match.Success) return "Second " + match.Groups[1].Value;
            match = Regex.Match(value, @"^捏住下方发光晶体，拖到已选插槽；吸附环出现后松手。需要：(.+)。$");
            if (match.Success) return "Drag the highlighted crystal into the selected socket and release when it snaps into place. Install: " + T(match.Groups[1].Value) + ".";
            match = Regex.Match(value, @"^需要 (\d+) 格(?:\s*/\s*(.+))?$");
            if (match.Success) return "Requires " + UnitCount(match.Groups[1].Value) + (match.Groups[2].Success ? " / " + T(match.Groups[2].Value) : string.Empty);
            match = Regex.Match(value, @"^需要 (\d+) 格，收到 (\d+) 格$");
            if (match.Success) return "Requires " + UnitCount(match.Groups[1].Value) + "; received " + UnitCount(match.Groups[2].Value) + ".";
            match = Regex.Match(value, @"^尚未供能，需要 (\d+) 格$");
            if (match.Success) return "Not powered yet; needs " + UnitCount(match.Groups[1].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：需要 (\d+) 格，收到 (\d+) 格$");
            if (match.Success) return T(match.Groups[1].Value) + ": needs " + UnitCount(match.Groups[2].Value) + "; received " + UnitCount(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：需要 (\d+) 格(?:\s*/\s*(.+))?$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires " + UnitCount(match.Groups[2].Value) + (match.Groups[3].Success ? " / " + T(match.Groups[3].Value) : string.Empty);
            match = Regex.Match(value, @"^(.+?)：尚未供能，需要 (\d+) 格$");
            if (match.Success) return T(match.Groups[1].Value) + ": not powered yet; needs " + UnitCount(match.Groups[2].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：条件需 (.+)，实收 (.+)$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires rune sequence " + T(match.Groups[2].Value) + "; received " + T(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：末印需 (.+)，实收 (.+)$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires last rune " + T(match.Groups[2].Value) + "; received " + T(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：锁印需 (.+)，实收 (.+)$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires lock sequence " + T(match.Groups[2].Value) + "; received " + T(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：要求末印 (.+?)；实际 (.+)$");
            if (match.Success) return T(match.Groups[1].Value) + ": expected last rune " + T(match.Groups[2].Value) + "; actual " + T(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：要求 (.+?)；实际 (.+)$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires " + T(match.Groups[2].Value) + "; actual " + T(match.Groups[3].Value) + ".";
            match = Regex.Match(value, @"^(.+?)：需要 (\d+) 格(?:\s*/\s*(.+?))?；实际：未抵达$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires " + UnitCount(match.Groups[2].Value) + (match.Groups[3].Success ? " / " + T(match.Groups[3].Value) : string.Empty) + "; not reached.";
            match = Regex.Match(value, @"^(.+?)：需要 (\d+) 格(?:\s*/\s*(.+?))?；实际 (\d+) 格 / (.+?)(?:\s*/\s*第 (\d+(?:\.\d+)?) 拍)?\s*([×✓])?$");
            if (match.Success) return T(match.Groups[1].Value) + ": requires " + UnitCount(match.Groups[2].Value) + (match.Groups[3].Success ? " / " + T(match.Groups[3].Value) : string.Empty) + "; actual " + UnitCount(match.Groups[4].Value) + " / " + T(match.Groups[5].Value) + (match.Groups[6].Success ? " / Beat " + match.Groups[6].Value : string.Empty) + (match.Groups[7].Success ? " " + (match.Groups[7].Value == "×" ? "×" : "✓") : string.Empty);
            match = Regex.Match(value, @"^实际 (\d+) 格(?:\s*/\s*(.+))?$");
            if (match.Success)
            {
                string detail = match.Groups[2].Value;
                var beat = Regex.Match(detail, @"^(.*?)\s*/\s*第 (\d+(?:\.\d+)?) 拍(.*)$");
                if (beat.Success) detail = beat.Groups[1].Value + " / Beat " + beat.Groups[2].Value + beat.Groups[3].Value;
                return "Received " + UnitCount(match.Groups[1].Value) + (string.IsNullOrWhiteSpace(detail) ? string.Empty : " / " + T(detail));
            }
            match = Regex.Match(value, @"^\s*(.+?)\s+(\d+)\s*格(?:\s*/\s*(.+))?$");
            if (match.Success) return T(match.Groups[1].Value).Trim() + " · " + UnitCount(match.Groups[2].Value) + (match.Groups[3].Success ? " / " + T(match.Groups[3].Value) : string.Empty);
            match = Regex.Match(value, @"^提示 ([1-3]) / (观察|关系|规则|位置|下一步)：(.*)$", RegexOptions.Singleline);
            if (match.Success)
            {
                string category = match.Groups[2].Value == "观察" ? "Observation" : match.Groups[2].Value == "关系" ? "Relationship" :
                    match.Groups[2].Value == "规则" ? "Rule" : match.Groups[2].Value == "位置" ? "Location" : "Next Step";
                string detail = match.Groups[3].Value;
                if (match.Groups[2].Value == "位置")
                {
                    var location = Regex.Match(detail, @"^留意发光的 (.+?)。(.*)$", RegexOptions.Singleline);
                    if (location.Success) detail = "Notice the highlighted " + T(location.Groups[1].Value) + "." + T(location.Groups[2].Value);
                }
                return "Hint " + match.Groups[1].Value + " / " + category + ": " + T(detail);
            }
            match = Regex.Match(value, @"^(.+?)选择“(.+?)”(，另一处会一起改变)?。$");
            if (match.Success) return "Set " + T(match.Groups[1].Value) + " to “" + T(match.Groups[2].Value) + "”" +
                (match.Groups[3].Success ? "; the linked socket changes too." : ".");
            match = Regex.Match(value, @"^([A-Za-z]|[月星日])\s*未装$");
            if (match.Success) return T(match.Groups[1].Value) + " · Not installed";
            match = Regex.Match(value, @"^联动 (.+?) / (.+?) · 两阀等待相加固定 (\d+) 拍；完整映射见目标→联动表$");
            if (match.Success) return "Linked " + T(match.Groups[1].Value) + " / " + T(match.Groups[2].Value) +
                " · The two valve waits total " + match.Groups[3].Value + " beats; see Goals → Link Map.";
            match = Regex.Match(value, @"^联动月日两路 · 展开段数相加固定 (\d+)；每段增加1拍，完整映射见目标→联动表$");
            if (match.Success) return "Linked Moon and Sun routes · Their fold counts total " + match.Groups[1].Value + "; each fold adds 1 beat. See Goals → Link Map.";
            match = Regex.Match(value, @"^联动 (.+?) · 装件、转向、取回一起变化$");
            if (match.Success) return "Linked " + T(match.Groups[1].Value) + " · Installing, turning, or removing a piece updates both sockets.";
            if (value.StartsWith("联动 ", StringComparison.Ordinal)) return "Linked " + T(value.Substring("联动 ".Length));
            if (value.StartsWith("遗迹线索：", StringComparison.Ordinal)) return "Relic clue: " + T(value.Substring("遗迹线索：".Length));
            if (ContainsHan(value))
            {
                string composed = TranslateComposed(value);
                if (!ContainsHan(composed)) return composed;
            }
            if (value.IndexOf('\n') >= 0)
            {
                var lines = value.Split('\n');
                for (int i = 0; i < lines.Length; i++) lines[i] = T(lines[i]);
                return string.Join("\n", lines);
            }
            foreach (var separator in new[] { " · ", " ↔ ", " / " })
                if (value.Contains(separator))
                {
                    var parts = value.Split(new[] { separator }, StringSplitOptions.None);
                    for (int i = 0; i < parts.Length; i++) parts[i] = T(parts[i]);
                    return string.Join(separator, parts);
                }
            int fullColon=value.IndexOf('：');
            if(fullColon>0&&EnglishText.TryGetValue(value.Substring(0,fullColon),out var translatedPrefix))
                return translatedPrefix+": "+T(value.Substring(fullColon+1).TrimStart());
            return TranslateComposed(value);
        }

#if UNITY_EDITOR
        public static string AuditEnglish(string value, EnergyBoxLevel[] levels)
        {
            editorAuditMode = true;
            RegisterLevelText(levels);
            try { return T(value); }
            finally { editorAuditMode = false; }
        }
#endif

        private static string UnitCount(string count) => count + (count == "1" ? " unit" : " units");

        private static bool ContainsHan(string value)
        {
            foreach (char character in value)
                if (character >= '\u3400' && character <= '\u9FFF') return true;
            return false;
        }

        private static void RegisterLevelText(EnergyBoxLevel[] suppliedLevels = null)
        {
            if (levelTextRegistered) return;
            var levels = suppliedLevels ?? GameManager.Instance?.BoxCampaign?.levels;
            if (levels == null || levels.Length != LevelTitles.Length) return;
            for (int i = 0; i < levels.Length; i++)
            {
                Add(levels[i].title, LevelTitles[i]);
                Add(levels[i].curriculum, Curriculum(levels[i].curriculum));
                Add(levels[i].lesson, Lessons[i]);
                Add(levels[i].objective, Objectives[i]);
                Add(levels[i].question, Questions[i]);
                for (int h = 0; h < levels[i].hints.Length && h < 3; h++)
                    Add(levels[i].hints[h], Hints[i * 3 + h]);
            }
            levelTextRegistered = true;
        }

        private static string Curriculum(string value)
        {
            switch (value)
            {
                case "入门实验": return "First Steps";
                case "规则学习": return "Learn the Rules";
                case "动手教学": return "Guided Practice";
                case "迁移挑战": return "Transfer Challenge";
                case "空间辨认": return "Spatial Awareness";
                case "综合检验": return "Integrated Challenge";
                case "加工推理": return "Processing Logic";
                case "空间挑战": return "Spatial Challenge";
                case "终章检验": return "Final Trial";
                default: return value;
            }
        }

        private static string TranslateComposed(string value)
        {
            string[,] specific = {
                {"：能量进入循环", ": energy entered a loop"}, {"：两路争用，不能合流", ": routes conflict; they cannot merge"},
                {"：条件需 ", ": requires rune sequence "}, {"，实收 ", ", received "}, {"；实收 ", "; received "},
                {"：末印需 ", ": last rune must be "}, {"：空白印记不能再退印", ": cannot erase a blank sequence"},
                {"：需要 ", ": needs "}, {" 格，收到 ", " units, received "}, {"：锁印需 ", ": lock requires "},
                {"：封闭断口，能量泄漏", ": dead end; energy leaked"}, {"：空插槽，先安装元件", ": empty socket; install a piece first"},
                {"：没有出口", ": no exit"}, {"：当前能量不能均分", ": energy cannot be split evenly"},
                {"：棱镜比例与输入格数不匹配", ": prism ratio does not match input energy"},
                {"：出口返回已走过的接点，形成循环", ": exit returns to a visited junction and creates a loop"},
                {"：导轨已被另一路占用", ": rail is already used by another route"}, {"：尚未供能，需要 ", ": not powered yet; needs "},
                {" · 联动两处需要同时占用两件", " · both linked sockets need a piece"}, {" · 先从其他插槽取回", " · remove a piece from another socket first"},
                {" · 联动另一处已同步", " · linked socket updated"}, {"：固定通道，不在这里分流", ": fixed route; do not split here"},
                {"：完整印记必须是 ", ": full rune sequence must be "}, {"；多印、少印都不放行", "; extra or missing runes are blocked"},
                {"：只把末尾的 ", ": replace only the last rune, "}, {" 换为 ", " with "}, {"，前面的印记保留；末印不符会阻断", "; earlier runes stay; a mismatch is blocked"},
                {"：经过后在光上追加“", ": adds “"}, {"”印记", "” to the light"},
                {"打开右侧空间机关，调整真实方向或光路长度。", "Open the spatial mechanism on the right to adjust its real orientation or route length."},
                {"整串符文倒序，月→星变为星→月；能量不变", "Reverse the full rune sequence, Moon→Star becomes Star→Moon; energy is unchanged"},
                {"移除最后一个符文，空白印记会阻断；能量不变", "Remove the last rune. A blank sequence is blocked; energy is unchanged"},
                {"棱镜按出口标记分配能量，3＋1与2＋2不同；输出总数必须等于输入", "A prism splits by exit markings: 3+1 differs from 2+2; total output must equal input"},
                {"每段导轨耗时1拍，可在出口等待0—4拍，让全部终点同拍到达", "Each rail takes 1 beat. Wait 0–4 beats at an exit so all goals arrive together"},
                {"完整印记必须是 ", "Full rune sequence must be "}, {"多印、少印都不放行", "Extra or missing runes are blocked"},
                {"只把末尾的 ", "Replace only the last rune, "}, {"前面的印记保留；末印不符会阻断", "Earlier runes remain; a mismatch is blocked"},
                {"锁印顺序 ", "Lock order "}, {"没有符文锁", "No rune lock"}, {"经过后在光上追加“", "Passing through adds “"},
                {"”印记", "” to the light"}, {"固定通道，不在这里分流", "Fixed route; do not split here"},
                {"只替换最后一个符文", "Replace only the last rune"}, {"交换", "Swap"},
                {"提示 1 / 观察：", "Hint 1 / Observation: "}, {"提示 2 / 关系：", "Hint 2 / Relationship: "},
                {"提示 1 / 规则：", "Hint 1 / Rule: "}, {"提示 2 / 位置：留意发光的 ", "Hint 2 / Location: Notice the highlighted "},
                {"提示 3 / 下一步：", "Hint 3 / Next Step: "}, {"，另一处会一起改变", "; the linked socket changes too"},
                {"：打开右侧空间机关，调整真实方向或光路长度。", ": open the spatial mechanism on the right to adjust its real orientation or route length."},
                {"能源输出 ", "Source output "}, {" 格；亮线是已选路线，暗色虚线是候选", " units; bright rails are active and dim dashed rails are options"},
                {" · 选择元件，再调整出口", " · choose a piece, then adjust its exit"}, {" · 装件、转向、取回一起变化", " · installation, turning, and removal change both sockets"},
                {"当前能量不能均分", "Energy cannot be split evenly"}, {"无锁印要求", "No rune lock required"},
                {"已停止，请重新点“开始”", "Stopped. Select “Start” to try again."}, {"空白印记", "blank rune"},
                {"换 ", "Swap "}, {"朝向", "Toward "}, {"上方", "Upper "}, {"下方", "Lower "}, {"前方", "Front "}, {"后方", "Rear "},
                {"中层", "Middle "}, {"上路", "Upper Route"}, {"下路", "Lower Route"}, {"长路", "Long Route"},
                {"一格终点近路", "1-unit goal shortcut"}, {"终点近路", "goal shortcut"}, {"上下各一格", "1 unit each, upper and lower"},
                {"前方上层", "Front upper "}, {"上方短路口", "Upper shortcut junction"}, {"后方共享", "Rear shared "},
                {"后层逆序", "Rear reversed "}, {"前层串联", "Front serial "}, {"后层串联", "Rear serial "},
                {"前层双印入口", "Front double-rune entry"}, {"印记路", "Rune route"}, {"印记桥", "Rune bridge"},
                {"月印换星", "Swap Moon to Star"}, {"日换星", "Swap Sun to Star"}, {"日换月", "Swap Sun to Moon"},
                {"月换日", "Swap Moon to Sun"}, {"星换日", "Swap Star to Sun"}, {"换星", "Swap to Star"},
                {"分两路", "Split into two routes"}, {"分向", "Split toward "}, {"分给", "Split between "},
                {"全部走", "Route all through "}, {"全部给", "Send all to "}, {"全部送", "Send all to "},
                {"只送上方", "Upper only"}, {"只送下方", "Lower only"}, {"占用上路", "Use the upper route"},
                {"占用二格通道", "Use the two-unit route"}, {"均分", "Split evenly"}, {"先倒序再加日", "Reverse, then add Sun"},
                {"先加日再倒序", "Add Sun, then reverse"}, {"先替换日印", "Swap Sun first"}, {"先追加星印", "Add Star first"},
                {"先借镜", "Borrow mirror first"}, {"先退印", "Erase first"}, {"先倒序", "Reverse first"},
                {"等0拍", "Wait 0 beats"}, {"等1拍", "Wait 1 beat"}, {"等2拍", "Wait 2 beats"},
                {"月路折返", "Moon route foldback"}, {"星路折返", "Star route foldback"}, {"日路折返", "Sun route foldback"},
                {"完整锁等", "Full lock wait "}, {"退印路等", "Erase route wait "}, {"倒序路等", "Reverse route wait "},
                {"长路", "Long route"}, {"中段倒序", "Middle reversal"}, {"末段倒序", "Final reversal"},
                {"步骤", "Step "}, {"节拍阀", "Beat Valve"}, {"· 首错", " · First Fault"}, {"· 未抵达", " · Not Reached"}
            };
            for(int i=0;i<specific.GetLength(0);i++)value=value.Replace(specific[i,0],specific[i,1]);
            string[,] replacements = {
                {"首错定格", "First Fault · Frozen"}, {"首错复盘", "Review First Fault"},
                {"首错", "First Fault"}, {"未抵达", "Not Reached"}, {"实收", "Received"},
                {"未装", " · Not installed"},
                {"已记录", "Recorded"}, {"可随时重读", "Available to Review"}, {"刻纹成形", "Engraving Aligned"},
                {"可以记录", "Ready to Record"}, {"转动遗迹", "Rotate the relic"}, {"寻找刻纹完整的一面", "to find the complete engraving"},
                {"空间机关配置无效", "Invalid spatial mechanism configuration"}, {"空间机关控制插槽无效", "Invalid spatial mechanism control socket"},
                {"先安装空间机关的全部转向件", "Install all spatial mechanism pieces first"},
                {"桥口相距 ", "Bridge tips are "}, {" cm；两端须在空间中重合", " cm apart; the tips must meet in 3D space"},
                {"桥口已对齐，但前层暗石阻断；转到另一侧绕行", "Bridge tips align, but a front obstacle blocks the path; rotate to route around it"},
                {"双桥臂已接通 · 光路绕开暗石", "Both bridge arms connect · the beam clears the obstacle"},
                {"反射光已命中水晶", "Reflected light hits the crystal"},
                {"反射光偏离接收器 ", "Reflected light misses the receiver by "}, {" cm；调整镜面方向", " cm; adjust the mirror"},
                {"折返光路已展开；同拍结果由全路线长度共同决定", "Folded paths are set; arrival beats depend on the total route lengths"},
                {"等待 ", "Wait "}, {"提前 ", "Arrived "}, {" 拍到达", " beats early"},
                {"，调整延时使终点同拍", ", adjust the delay so all goals arrive on the same beat"},
                {"秒", " sec"}, {"需要 ", "Need "}, {"实际 ", "Actual "}, {"收到 ", "received "},
                {"条件需 ", "requires the full rune sequence "}, {"末印需 ", "requires last rune "},
                {"锁印需 ", "requires lock sequence "}, {"，实收 ", "; received "}, {"；实收 ", "; received "},
                {"：要求 ", ": required "}, {"；实际 ", "; actual "}, {"：需要 ", ": needs "}, {"：实际 ", ": actual "},
                {"锁 ", "Lock: "},
                {"：锁印", ": lock"}, {"：末印", ": last rune"}, {"：条件", ": condition"}, {"：", ": "},
                {"等待放入晶体", "Waiting for a crystal"}, {"空白印记", "blank rune"}, {"空白", "Blank"},
                {"没有出口", "No exit"}, {"能量泄漏", "Energy leaked"}, {"两路争用，不能合流", "Routes conflict; they cannot merge"},
                {"能量进入循环", "Energy entered a loop"}, {"空插槽，先安装元件", "Empty socket; install a piece first"},
                {"当前能量不能均分", "This energy cannot be split evenly"}, {"棱镜比例与输入格数不匹配", "Prism ratio does not match the input energy"},
                {"封闭断口", "Blocked Gap"}, {"插槽 ", "Socket "}, {"终点 ", "Goal "}, {"终点", "Goal"},
                {"能源", "Source"}, {"双桥臂", "Twin Bridge Arms"}, {"桥臂", "Bridge Arm"}, {"桥口", "Bridge Tip"},
                {"前层", "Front "}, {"后层", "Rear "}, {"上层", "Upper "}, {"下层", "Lower "},
                {"月路", "Moon Route"}, {"星路", "Star Route"}, {"日路", "Sun Route"},
                {"月星", "Moon-Star"}, {"日月", "Sun-Moon"}, {"星月", "Star-Moon"}, {"日星", "Sun-Star"},
                {"倒序镜", "Reversal Mirror"}, {"退印台", "Rune Eraser"}, {"换印器", "Rune Swapper"},
                {"等分台", "Equal Splitter"}, {"分流台", "Splitter"}, {"节拍阀", "Beat Valve"},
                {"反射镜", "Reflector"}, {"棱镜", "Prism"}, {"印记台", "Rune Station"}, {"印记", "Rune"},
                {"共用", "Shared "}, {"共享", "Shared "}, {"共道", "Shared Route"}, {"通道", "Route"},
                {"短路口", "Shortcut Junction"}, {"接点", "Junction"}, {"入口", "Entry"}, {"出口", "Exit"},
                {"前段", "First Stage"}, {"中段", "Middle Stage"}, {"末段", "Final Stage"},
                {"第一", "First"}, {"第二", "Second"}, {"单印", "Single Rune"}, {"双印", "Double Rune"},
                {"一格", "1 unit"}, {"二格", "2 units"}, {"各", " each"}, {"全部", "All "},
                {"只送", "Send only to "}, {"送入", "Send to "}, {"分给", "Split between "}, {"分为", "Split into "},
                {"经过", "Via "}, {"经", "Via "}, {"直接", "Direct "}, {"先", "First "}, {"再", " then "},
                {"保留", "Keep "}, {"等待", "Wait "}, {"法线", "Normal "}, {"度", "°"}, {"段", " folds"},
                {"月", "Moon"}, {"星", "Star"}, {"日", "Sun"}, {"拍", " beats"}, {"格", " units"},
                {"门", "Gate"}, {"印", "Rune"}, {"路", "Route"}, {"桥", "Bridge"}, {"步", "Step"},
                {"上", "Upper"}, {"下", "Lower"}, {"等分", "Split evenly"}, {"分流", "Split"}, {"转向", "Turn"},
                {"空", "Empty"}
            };
            string result = value;
            for (int i = 0; i < replacements.GetLength(0); i++)
                result = result.Replace(replacements[i, 0], replacements[i, 1]);
            return Regex.Replace(result, @"(Moon|Star|Sun)(?=\d)", "$1 ");
        }

        private static void Add(string source, string translated)
        { if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(translated)) EnglishText[source] = translated; }

        private static void AddLines(Dictionary<string,string> dictionary,string lines)
        {
            foreach(var line in lines.Split('\n'))
            {
                int split=line.IndexOf('|');
                if(split>0&&split<line.Length-1)dictionary[line.Substring(0,split)]=line.Substring(split+1).TrimEnd('\r');
            }
        }

        private static Dictionary<string,string> BuildStaticText()
        {
            var d = new Dictionary<string,string>();
            void P(string a,string b) { d[a] = b; }
            P("星轨织机","Orbital Loom"); P("星仪正在苏醒","The observatory is waking up");
            P("唤醒遗迹，让水晶重述星光","Awaken the ruins and let crystals retell the starlight");
            P("24 道手作谜题   /   4 个星域","24 handcrafted puzzles   /   4 realms");
            P("开始旅程","Start Journey"); P("继续旅程","Continue Journey"); P("星域选关","Select a Realm");
            P("教学档案","Lessons"); P("设置","Settings"); P("观测设置","Settings"); P("声音与舒适度","Audio & Comfort");
            P("总音量","Master Volume"); P("操作音效","Interaction Effects"); P("环境声","Ambience"); P("节拍音乐","Rhythm Music");
            P("舒适锚定","Comfort Anchoring"); P("装饰演出","Visual Effects"); P("重新居中","Recenter");
            P("显示与关于 ›","Display & About ›"); P("星仪大小","World Scale"); P("轻量","Low"); P("平衡","Balanced"); P("精细","High");
            P("0.9.8   /   独立 MR 空间\n24 道遗迹谜题 · 一步一引导\n无账号 · 无内购 · 进度保存在本机","0.9.8   /   Standalone MR\n24 relic puzzles · Guided step by step\nNo account · No purchases · Progress saved locally");
            P("‹ 声音与舒适度","‹ Audio & Comfort"); P("每段教学都需要你实际观察、装件和验证","Each lesson asks you to observe, install, and verify");
            P("机关方向与实际长度参与解题；支持坐姿观察","Mechanism orientation and physical length affect the solution; seated play is supported");
            P("双桥接合 · 第15关","Twin Bridge · Level 15"); P("镜面寻路 · 第18关","Mirror Route · Level 18"); P("折返共鸣 · 第23关","Foldback Resonance · Level 23");
            P("基本操作","Basics"); P("能量等分","Energy Splitting"); P("符文顺序","Rune Order"); P("条件门","Condition Gates");
            P("末印替换","Last-Rune Swap"); P("联动插槽","Linked Sockets"); P("比例棱镜","Ratio Prism");
            P("倒序镜","Reversal Mirror"); P("退印台","Rune Eraser"); P("同拍抵达","Synchronized Arrival");
            P("新机关教学 ›","New Mechanisms ›"); P("‹ 基础教学","‹ Basic Lessons"); P("空间观察教学 ›","Spatial Lessons ›");
            P("‹ 新机关教学","‹ New Mechanisms"); P("‹ 返回","‹ Back"); P("‹ 基础规则","‹ Basic Rules"); P("‹ 前一页","‹ Previous Page");
            P("新机关 ›","New Mechanisms ›"); P("进阶机关 ›","Advanced Mechanisms ›");
            P("观察星光 · 可暂停并逐段检查","Watch the light · Pause and inspect each step");
            P("遗迹已苏醒 · 所有目标均满足","The relic is awake · All goals met");
            P("捏住晶体拖入插槽 · 抓住机关转动 · 松手吸附档位","Grip a crystal and drag it to a socket · Rotate mechanisms by hand · Release to snap into place");
            P("开始教学","Start Lesson"); P("跳过教学","Skip Lesson"); P("继续","Resume"); P("暂停","Pause");
            P("下一段","Next Step"); P("停止","Stop"); P("下一关","Next Level"); P("撤销","Undo"); P("开始","Start");
            P("目标","Goals"); P("更多","More"); P("青晶 / 转向      紫晶 / 分流","Cyan / Turn      Violet / Split");
            P("等待放入晶体","Waiting for a crystal"); P("转向晶体","Turn Crystal"); P("分流晶体","Splitter Crystal");
            P("遗迹线索","Relic Clue"); P("辅助操作","Assist Controls"); P("手部疲劳时可使用这些等效操作","Use these equivalent controls if your hands get tired");
            P("先回到机关选中一个插槽","Return to the mechanism and select a socket first");
            P("装转向件","Install Turn Piece"); P("装等分件","Install Splitter"); P("出口 ‹","Exit ‹"); P("出口 ›","Exit ›"); P("取回","Remove");
            P("回到机关","Back to Mechanism"); P("先试着解释原因，再主动展开下一层","Try to explain why, then reveal the next hint");
            P("查看遗迹","View Relic"); P("继续推理","Continue Reasoning"); P("再给一层提示","Show Next Hint");
            P("联动表 · 规则线索","Link Map · Rule Clues"); P("同一行一起变化 · 表中列出所有规则，不标答案","Each row changes together · All mappings are shown, never the answer");
            P("星域档案","Realm Archive"); P("‹ 上一星域","‹ Previous Realm"); P("下一星域 ›","Next Realm ›"); P("想一想","Think It Through"); P("进入谜题","Enter Puzzle");
            P("目标与诊断","Goals & Diagnosis"); P("首错复盘","Review First Fault"); P("星光传递中 · 完整播放后再看诊断","Light in motion · Finish playback to see the diagnosis");
            P("所有目标均满足 · 已通关","All goals met · Solved"); P("联动表","Link Map"); P("定位错误","Locate Error");
            P("重新开始","Restart"); P("正面视角","Front View"); P("主菜单","Main Menu"); P("机关规则","Mechanism Rules");
            P("跳过本段教学","Skip This Lesson"); P("重学教学","Replay Lesson"); P("先规划，再通电","Plan Before Powering Up");
            P("07   比例棱镜与倒序镜","07   Ratio Prism & Reversal Mirror");
            P("棱镜按出口标记分配，3＋1不同于2＋2。\n倒序镜反转整串：月→星→日变为日→星→月。","A prism splits by exit markings: 3+1 is not 2+2.\nA reversal mirror flips the full rune sequence: Moon→Star→Sun becomes Sun→Star→Moon.");
            P("08   退印台与同拍抵达","08   Rune Eraser & Synchronized Arrival");
            P("退印只删末印，空白会阻断。\n每段1拍；听水晶合奏，也可静音看拍数。联动表在目标页。","Erasing removes only the last rune; a blank sequence is blocked.\nEach rail takes 1 beat. Listen for harmony or mute audio and watch the beat count. See Goals for the link map.");
            P("04   条件门","04   Condition Gates");
            P("检查到达时的完整印记；必须与门标记完全一致。\n多印、少印或顺序不同都会阻断，能量不变。","A gate checks the full rune sequence on arrival; it must match exactly.\nExtra, missing, or out-of-order runes block the beam without changing energy.");
            P("05   换印器","05   Rune Swapper");
            P("只替换最后一个符文，前面的印记全部保留。\n例如 月→日 经过 日换星 后成为 月→星。","Only the last rune is replaced; earlier runes stay.\nFor example, Moon→Sun becomes Moon→Star after a Sun-to-Star swap.");
            P("06   联动组","06   Linked Sockets");
            P("相同编号的两处成对变化，装件、转向、取回同步。\n一次撤销恢复两处；需同时满足两条路线。","Matching sockets change as a pair. Installing, turning, and removing are synchronized.\nOne undo restores both; both routes must work.");
            P("01   分配能量","01   Route the Energy");
            P("每个蓝色终点都要恰好收满。转向不改变能量。\n等分只能 4 → 2 + 2 或 2 → 1 + 1。","Each blue goal must receive exactly its required energy. Turning does not change energy.\nEven splits are 4→2+2 or 2→1+1.");
            P("02   读懂导轨","02   Read the Rails");
            P("实线是当前出口，虚线是候选；只有接点相通。\n交叉不相连，不可合流、循环或丢弃能量。","Solid rails show the active exit; dashed rails are options. Only joined endpoints connect.\nCrossings do not connect. Routes cannot merge, loop, or discard energy.");
            P("03   解开符文锁","03   Unlock the Rune Sequence");
            P("点击终点读锁印。锁“月 → 星”要求依次过月、星。\n不能多印；等分复制已有印记。能量对，顺序错也失败。","Select a goal to read its lock. Moon→Star requires Moon, then Star.\nExtra runes are not allowed; splitting copies the existing sequence. Correct energy with the wrong order still fails.");
            P("清空当前布局？","Clear this layout?"); P("元件会退回库存，已通关记录保留。","Pieces return to inventory; completed levels stay recorded.");
            P("继续思考","Keep Thinking"); P("清空布局","Clear Layout");
            P("刻印已记录。点发光的“返回机关”。","Engraving recorded. Select the highlighted “Back to Mechanism.”");
            P("刻纹已对齐。点发光的“记录刻印”。","Engraving aligned. Select the highlighted “Record Engraving.”");
            P("抓住遗迹下方金环并转动，寻找完整刻纹。","Grip the gold ring below the relic and rotate it to find the complete engraving.");
            P("记录刻印","Record Engraving"); P("返回机关","Back to Mechanism"); P("文字线索","Text Clue");
            P("空间接合 · 双桥臂","Spatial Join · Twin Bridge Arms"); P("镜面寻路 · 反射水晶","Mirror Route · Reflect the Crystal"); P("三声回廊 · 折返光路","Three-Beam Gallery · Folded Routes");
            P("机关已就绪，返回继续布置光路。","Mechanism ready. Return to continue routing the light.");
            P("抓住一条光路起点的金环，向前拖动展开、向后拖动收回；松手确定段数。","Grip a gold ring at a route's start. Drag forward to add folds and backward to remove them; release to set the count.");
            P("抓住机关轴心的金环，转动手腕或沿圆周拖动；松手吸附档位。","Grip the gold ring at the mechanism's pivot. Rotate your wrist or drag around the circle; release to snap to a setting.");
            P("模型刻度：轴距48cm，臂长约34cm。两端重合还须避开前层暗石。","Scale: 48 cm between pivots, arms about 34 cm long. The tips must meet while clearing the front obstacle.");
            P("光从左向右入射；镜面法线决定反射方向。让出射束穿过水晶中心。","Light enters from the left. The mirror normal sets its reflection; aim the outgoing beam through the crystal center.");
            P("模型刻度：速度30cm/拍；折返增加30cm就多走1拍。月日段数合计4。","Scale: 30 cm per beat. Each 30 cm fold adds 1 beat. Moon and Sun routes share 4 folds.");
            P("规则与读数","Rules & Readings"); P("空间观察教学 ›","Spatial Observation Lesson ›");
            P("星仪大小","World Scale"); P("关卡资源缺失","Puzzle data is missing");
            P("可以先读终点条件，再用提示寻找下一步；开始后可暂停并逐段观察。","Read the goal conditions and use hints to find the next step. You can pause and inspect each step after starting.");
            P("本次进度暂未写入，请检查存储空间。","Progress was not saved. Check available storage.");
            P("空间导轨池容量不足","Spatial rail pool capacity exceeded"); P("遗迹观察线索无效","Invalid relic observation clue");
            P("空间机关配置无效","Invalid spatial mechanism configuration"); P("空间机关控制插槽无效","Invalid spatial mechanism control socket");
            P("路径未抵达","Route Not Reached"); P("抵达不同拍","Different Arrival Beats"); P("通道争用","Route Conflict");
            P("路径循环","Route Loop"); P("空间机关未接通","Spatial Mechanism Not Connected"); P("符文条件不符","Rune Condition Mismatch");
            P("能量分配不符","Energy Allocation Mismatch"); P("路线中断","Route Interrupted");
            P("哪一路最早？比较实际路长和等待，先推算差几拍。","Which route arrives first? Compare route length and wait time to find the beat difference.");
            P("哪条支路没有替代通道？先为它留路。","Which branch has no alternate route? Reserve its path first.");
            P("换个角度检查真实接合、阻挡或反射方向。","Change your view and check the physical join, obstacle, or reflection direction.");
            P("从这个位置往回读：哪一步改变了顺序或删掉了末印？","Trace backward from here: which step changed the order or erased the last rune?");
            P("先比较输入总量与各目标需求，再决定在哪里分流。","Compare total input with each goal's needs, then decide where to split.");
            P("沿最后一段亮线回看，出口是否真正通向下一接点？","Trace the last lit rail back. Does the exit really reach the next junction?");
            P("已记录 · 可随时重读","Recorded · Available to review"); P("刻纹成形 · 可以记录","Engraving aligned · Ready to record");
            P("转动遗迹，寻找刻纹完整的一面","Rotate the relic to find its complete engraving");
            P("开始旅程","Start Journey"); P("正面视角","Front View");
            P("先将双桥臂向中央合拢，再为只能去星锁的 C 保留共道。","Bring both bridge arms together at the center, then reserve the shared route for C, the only path to the Star lock.");
            P("全程","Throughout"); P("中文","Chinese");
            AddLines(d,@"能源|Source
插槽 A|Socket A
终点 Ⅰ|Goal I
封闭断口|Dead End
终点 Ⅱ|Goal II
插槽 B|Socket B
终点 Ⅲ|Goal III
前方印记台|Front Rune Station
后方印记台|Rear Rune Station
共享短路口|Shared Shortcut Junction
插槽 C|Socket C
前层印记一|Front Rune 1
前层印记二|Front Rune 2
后层印记一|Rear Rune 1
后层印记二|Rear Rune 2
上层桥|Upper Bridge
后方接点|Rear Junction
前层第二印|Front Rune 2
后层第一印|Rear Rune 1
后层第二印|Rear Rune 2
插槽 D|Socket D
插槽 E|Socket E
共享通道|Shared Route
二格第二印|Two-Unit Rune 2
前层单印|Front Single Rune
前层双印入口|Front Double-Rune Entry
下方印记|Lower Rune
星印|Star Rune
月印|Moon Rune
月门|Moon Gate
星门|Star Gate
换印器|Rune Swapper
日印|Sun Rune
日换月|Sun-to-Moon Swapper
日换星|Sun-to-Star Swapper
月换星|Moon-to-Star Swapper
日门|Sun Gate
棱镜 A|Prism A
棱镜 B|Prism B
共道星印|Shared-Route Star Rune
桥臂 H|Bridge Arm H
桥臂 I|Bridge Arm I
倒序镜|Reversal Mirror
插槽 P|Socket P
共用倒序镜|Shared Reversal Mirror
等分台 A|Equal Splitter A
月换日|Moon-to-Sun Swapper
星换日|Star-to-Sun Swapper
反射镜 H|Reflector H
退印台|Rune Eraser
步骤 A|Step A
前段退印|First Erasure
前段倒序|First Reversal
月星刻门|Engraved Moon-Star Gate
步骤 B|Step B
中段退印|Middle Erasure
中段倒序|Middle Reversal
步骤 C|Step C
末段退印|Final Erasure
末段倒序|Final Reversal
终点|Goal
节拍阀 B|Beat Valve B
长路Ⅰ|Long Route I
长路Ⅱ|Long Route II
分流台 A|Splitter A
月路折返 B|Moon Route Foldback B
分流台 C|Splitter C
星路折返 D|Star Route Foldback D
日路折返 E|Sun Route Foldback E
分流台 B|Splitter B
节拍阀 C|Beat Valve C
节拍阀 D|Beat Valve D
节拍阀 E|Beat Valve E
月星门|Moon-Star Gate
向下 · 断口|Down · Dead End
向右上 · 终点|Upper Right · Goal
上下各一格|One Unit Each · Upper and Lower
只送上方|Upper Only
只送下方|Lower Only
上路保留 · 下路再分|Keep Upper Route · Split Lower Route
先送一格目标|Send 1 Unit to Goal First
全部送入 B|Send All to B
经前方印记台|Via Front Rune Station
经后方印记台|Via Rear Rune Station
全部送二格目标|Send All to Two-Unit Goal
上方短路口 ＋ B|Upper Shortcut + B
上方短路口 ＋ C|Upper Shortcut + C
B ＋ C|B + C
走上方近路|Take Upper Shortcut
前层串联通道|Front Serial Route
短路口 ＋ C|Shortcut Junction + C
后层串联通道|Rear Serial Route
送下方终点|Send to Lower Goal
送右方终点|Send to Right Goal
分向 B 与 C|Split toward B and C
全部走 B|Route All Through B
后方共享通道|Rear Shared Route
前方上层桥|Front Upper Bridge
后层印记桥|Rear Rune Bridge
封闭断口|Dead End
B ＋ D|B + D
全部走 C|Route All Through C
二格专用通道|Two-Unit Route
一格终点近路|1-Unit Goal Shortcut
后层逆序通道|Rear Reversed Route
占用二格通道|Occupy Two-Unit Route
D ＋ E|D + E
共享通道 ＋ E|Shared Route + E
前层单印路|Front Single-Rune Route
共享通道|Shared Route
前层双印路|Front Double-Rune Route
下方印记路|Lower Rune Route
经过星印|Via Star Rune
经过月印|Via Moon Rune
分给 B 与 C|Split between B and C
全部给 B|Send All to B
上路星印|Upper-Route Star Rune
上路月印|Upper-Route Moon Rune
下路星印|Lower-Route Star Rune
下路月印|Lower-Route Moon Rune
直接送终点|Direct to Goal
经过换印器|Via Rune Swapper
全部送 B|Send All to B
先追加星印|Add Star First
先替换日印|Swap Sun First
直接送星锁|Direct to Star Lock
替换末印|Replace Last Rune
B：星印|B: Star Rune
B：月印|B: Moon Rune
B：日印|B: Sun Rune
C：星印|C: Star Rune
C：日印|C: Sun Rune
C：月印|C: Moon Rune
保留上路二格|Keep 2 Units on Upper Route
提前送一格路|Send 1-Unit Route First
全部送下路|Send All to Lower Route
星印近路|Star-Rune Shortcut
月印换星|Swap Moon to Star
分给 D 与 E|Split between D and E
占用上路|Occupy Upper Route
D：月印|D: Moon Rune
D：日印|D: Sun Rune
E：月印|E: Moon Rune
E：日印|E: Sun Rune
上2 / 下2|Upper 2 / Lower 2
上3 / 下1|Upper 3 / Lower 1
上1 / 下3|Upper 1 / Lower 3
均分|Split Evenly
月印路|Moon-Rune Route
星印路|Star-Rune Route
B2 / C2|B 2 / C 2
B3 / C1|B 3 / C 1
B1 / C3|B 1 / C 3
均分 D / E|Split Evenly · D / E
D1 / E2|D 1 / E 2
D2 / E1|D 2 / E 1
后层共道|Rear Shared Route
前层月印|Front Moon Rune
中层日印|Middle Sun Rune
H -135°|H −135°
H -45°|H −45°
H 45°|H 45°
H 135°|H 135°
I -45°|I −45°
I 45°|I 45°
I 135°|I 135°
I -135°|I −135°
直接送锁|Direct to Lock
经过倒序镜|Via Reversal Mirror
先加日再倒序|Add Sun, Then Reverse
先倒序再加日|Reverse, Then Add Sun
先分流|Split First
先借镜|Borrow Mirror First
送往分流台|Send to Splitter
直接送上锁|Direct to Upper Lock
分给 B / C|Split between B / C
返回共用镜|Return to Shared Mirror
直送上锁|Send Directly to Upper Lock
月换日|Swap Moon to Sun
星换日|Swap Star to Sun
法线 0°|Normal 0°
法线 -45°|Normal −45°
法线 45°|Normal 45°
法线 90°|Normal 90°
经过退印台|Via Rune Eraser
先退印|Erase First
先倒序|Reverse First
中段退印|Middle Erasure
中段倒序|Middle Reversal
末段退印|Final Erasure
末段倒序|Final Reversal
上1下3|Upper 1 · Lower 3
上3下1|Upper 3 · Lower 1
退印后换月|Erase, Then Swap to Moon
直送|Send Directly
直接退印|Erase Directly
分两路|Split into Two Routes
等0拍|Wait 0 Beats
等1拍|Wait 1 Beat
等2拍|Wait 2 Beats
B / C 各2格|2 Units Each · B / C
月路折返0段|Moon Route · 0 Folds
月路折返1段|Moon Route · 1 Fold
月路折返2段|Moon Route · 2 Folds
月路折返3段|Moon Route · 3 Folds
月路折返4段|Moon Route · 4 Folds
全部送 D|Send All to D
D / E 各1格|1 Unit Each · D / E
全部送 E|Send All to E
星路折返0段|Star Route · 0 Folds
星路折返1段|Star Route · 1 Fold
星路折返2段|Star Route · 2 Folds
星路折返3段|Star Route · 3 Folds
星路折返4段|Star Route · 4 Folds
日路折返0段|Sun Route · 0 Folds
日路折返1段|Sun Route · 1 Fold
日路折返2段|Sun Route · 2 Folds
日路折返3段|Sun Route · 3 Folds
日路折返4段|Sun Route · 4 Folds
完整锁等0拍|Full Lock · Wait 0 Beats
完整锁等1拍|Full Lock · Wait 1 Beat
完整锁等2拍|Full Lock · Wait 2 Beats
完整锁等3拍|Full Lock · Wait 3 Beats
完整锁等4拍|Full Lock · Wait 4 Beats
退印路等0拍|Erase Route · Wait 0 Beats
退印路等1拍|Erase Route · Wait 1 Beat
退印路等2拍|Erase Route · Wait 2 Beats
倒序路等0拍|Reverse Route · Wait 0 Beats
倒序路等1拍|Reverse Route · Wait 1 Beat
倒序路等2拍|Reverse Route · Wait 2 Beats");
            AddSupplementalText(d);
            return d;
        }

        private static void AddSupplementalText(Dictionary<string,string> d)
        {
            void P(string a,string b) { d[a]=b; }
            P("初光 · 能量与印记","First Light · Energy & Runes"); P("密语 · 条件与联动","Secret Words · Gates & Links");
            P("棱镜 · 分配与倒序","Prisms · Splits & Reversal"); P("回响 · 退印与节拍","Echoes · Erasing & Timing");
            P("操作教学","Mechanism Basics"); P("同步节拍","Synchronized Timing");
            P("符文教学 · 读终点锁印","Rune Lesson · Read the Goal Lock"); P("符文教学 · 检查路径印记","Rune Lesson · Inspect Route Runes");
            P("先看目标","Read the Goals First"); P("观察机关","Inspect the Mechanism"); P("选择路线","Choose a Route");
            P("安装元件","Install a Piece"); P("选中插槽","Select a Socket"); P("调整出口","Adjust the Exit");
            P("验证你的路线","Test Your Route"); P("观察光的去向","Watch Where the Light Goes"); P("读懂失败，再调整","Understand the Failure, Then Adjust");
            P("棱镜按出口标记分配格数，可以是3＋1，不能凭方向猜。","A prism assigns units by exit markings. It can split 3+1; do not guess from direction alone.");
            P("倒序镜反转整串印记；月→星变成星→月。","A reversal mirror flips the full rune sequence: Moon→Star becomes Star→Moon.");
            P("退印台只移除最后一枚印记；空白会被阻断。","The eraser removes only the last rune; a blank sequence is blocked.");
            P("每段1拍；阀可等待。计拍低音与水晶音帮助听出同拍，静音看拍数也能解。","Each rail takes 1 beat; valves can wait. The low beat and crystal tones reveal synchronized arrivals, but you can also solve with audio muted.");
            P("点开始教学，先读发光机关。","Select Start Lesson and inspect the highlighted mechanism first.");
            P("条件门会检查完整符文顺序，不满足就阻断。","A condition gate checks the full rune sequence and blocks any mismatch.");
            P("点“开始教学”，先读门的条件。","Select “Start Lesson” and read the gate's condition first.");
            P("换印器只替换末尾符文，前面的印记保留。","A rune swapper replaces only the last rune; earlier runes remain.");
            P("点“开始教学”，先了解替换规则。","Select “Start Lesson” to learn the swap rule first.");
            P("带相同联动标记的两处会一起改变。","Sockets with matching link marks change together.");
            P("装件、转向和取回均同步；先读联动关系。","Installation, turning, and removal are synchronized; inspect the link first.");
            P("点击发光的联动插槽，查看与谁联动。","Select the highlighted linked socket to see its partner.");
            P("射线点击发光的新机关，读清条件与作用。","Point at the highlighted mechanism and select it to read its rules and purpose.");
            P("点发光的“开始”，让星光沿你接好的路线前进。","Select the highlighted “Start” button to send starlight along your route.");
            P("选中发光插槽。结合上方目标，决定从哪条路线送光。","Select the highlighted socket. Use the goals above to choose where to route the light.");
            P("用手指点选发光插槽 A；或用手柄射线扣一下扳机。","Tap the highlighted socket A, or point at it with the controller and press the trigger.");
            P("捏住下方紫色分流晶体，拖进插槽 A；吸附环出现后松手。","Grip the violet splitter crystal below and drag it into socket A; release when the snap ring appears.");
            P("捏住下方青色转向晶体，拖进插槽 A；吸附环出现后松手。","Grip the cyan turn crystal below and drag it into socket A; release when the snap ring appears.");
            P("抓住发光插槽，旋转手腕或沿圆周拖动一档，松手；让出口朝向蓝色终点。","Grip the highlighted socket, rotate your wrist or drag one step around its ring, then release with the exit facing the blue goal.");
            P("这一刻只观察光点沿亮线前进，等待本次结果。","For now, watch the light follow the bright rail and wait for the result.");
            P("点发光的“目标”，查看本次运行最先出错的原因。","Select the highlighted “Goals” button to see the first fault in this run.");
            P("射线点击发光的终点，查看它要求的符文。","Point at the highlighted goal and select it to read its required runes.");
            P("点击发光的“星印”，查看经过它会留下什么印记。","Select the highlighted “Star Rune” to see which rune it leaves on the light.");
            P("终点开始带有符文锁。光经过紫色检查点会留下印记。","Goals now have rune locks. Light passing through a violet checkpoint picks up its rune.");
            P("能量和符文顺序都要吻合；先学会读线索。","Both energy and rune order must match; first learn to read the clues.");
            P("双桥臂已接通 · 光路绕开暗石","The twin bridge arms are connected · the light path clears the obstacle.");
            P("金色能源有 2 格；两个蓝色终点各要 1 格。","The gold source holds 2 units; each blue goal needs 1.");
            P("等分件把 2 格拆成 1＋1。准备好后点“开始教学”。","The splitter divides 2 units into 1+1. Select “Start Lesson” when ready.");
            P("金色是能源，蓝色是目标，红色是封闭断口。","Gold marks the source, blue marks goals, and red marks a dead end.");
            P("把 1 格光送到蓝色终点。准备好后点“开始教学”。","Route 1 unit of light to the blue goal. Select “Start Lesson” when ready.");
            P("装棱镜","Install Prism"); P("转向件","Turn Piece"); P("等分件","Splitter"); P("中文","Chinese");
            P("双桥接合 · 空间中的缺口","Twin Bridge · A Gap in Space");
            P("两轴相距48cm，桥臂各长约34cm。前后两侧都可能合拢，但前层暗石会阻光；转到侧面找可行接合。","The pivots are 48 cm apart and each arm is about 34 cm long. The tips may meet from either side, but the front stone blocks the beam; rotate to find a clear join.");
            P("桥臂 H 与 I 的真实末端必须对接并避开前层暗石；接通后，仍须满足三格分光与共道争用。","The real tips of arms H and I must meet while clearing the front stone. After joining them, still satisfy the 3-unit split and shared-route constraint.");
            P("镜面寻路 · 真实反射","Mirror Route · Real Reflection");
            P("光从左向右入射。转动镜面，让反射束穿过后方水晶；然后推理借镜与分流的先后顺序。","Light enters from the left. Rotate the mirror so the reflected beam passes through the rear crystal, then reason about whether to borrow the mirror before or after splitting.");
            P("镜面方向决定反射命中，倒序镜则改变整串符文；两路都需要以星开头，因此先处理再分流。","The mirror angle determines whether the beam hits. A reversal mirror changes the full rune sequence. Both routes need Star first, so process the light before splitting.");
            P("折返共鸣 · 长度就是时间","Foldback Resonance · Length Is Time");
            P("基础路程月4拍、星5拍、日6拍；每展开30cm折返就多走1拍。月、日两路的折返段数反向联动，合计4。","Base travel is 4 beats for Moon, 5 for Star, and 6 for Sun. Each 30 cm fold adds 1 beat. Moon and Sun fold counts move in opposite directions and total 4.");
            P("月、星、日基础为4、5、6。月路要比日路多展开两段，且两者段数合计4，再补齐星路。","Base travel is 4, 5, and 6 beats for Moon, Star, and Sun. Moon needs two more folds than Sun, and their fold counts total 4; then synchronize Star.");
            P("路径过长，请检查循环","Route is too long; check for a loop");
            P("未装","Not installed");
            P("提前","Early"); P("争用","Contention"); P("占用","Occupied"); P("循环","Loop");
            P("条件需","Condition requires"); P("比例","Ratio"); P("第 ","Beat "); P("装","Install");
            P("推理提示 · ","Reasoning Hint · "); P("已解开 ","Solved "); P("选择“","Choose “");
            P(" · 两阀等待相加固定 "," · the two valve waits total ");
            P(" 拍；完整映射见目标→联动表"," beats; see Goals → Link Map"); P(" / 第 "," / Beat ");
            P("：要求末印 ",": expected last rune "); P("\n锁 ","\nLock ");
            P("捏住下方发光晶体，拖到已选插槽；吸附环出现后松手。需要：","Drag the highlighted crystal into the selected socket and release when it snaps into place. Install: ");
            P("抓住发光机关，转动手腕或沿圆周拖动；松手吸附到“","Grip the highlighted mechanism, rotate your wrist or drag around it, then release to snap to “");
            P("向下 · 断口","Down · Dead End"); P("向右上 · 终点","Upper Right · Goal");
            P("上路保留 · 下路再分","Keep the upper route · Split the lower route");
            P("向下","Down"); P("断口","Dead End"); P("向右上","Upper Right");
            P("上路保留","Keep the upper route"); P("下路再分","Split the lower route next");
            P("再调整出口","then adjust the exit");
            P("联动月日两路 · 展开段数相加固定 4；每段增加1拍，完整映射见目标→联动表","Linked Moon and Sun routes · Their fold counts always total 4; each fold adds 1 beat. See Goals → Link Map for all settings.");
            P("关卡资源缺失","Puzzle data is missing"); P("遗迹观察线索无效","Invalid relic observation clue");
            P("机关节点格式无效","Invalid mechanism node format"); P("机关能源、目标或库存无效","Invalid source, goal, or inventory");
            P("关卡提示或参考解无效","Invalid hints or reference solution"); P("机关节点类型或坐标无效","Invalid node type or position");
            P("能量档位无效","Invalid energy value"); P("符文检查点格式无效","Invalid rune checkpoint format");
            P("条件门或换印器格式无效","Invalid gate or rune swapper"); P("符文加工机关无效","Invalid rune processor");
            P("插槽缺少方向","Socket has no exits"); P("固定导轨出口数量无效","Invalid fixed-rail exit count");
            P("固定导轨无效","Invalid fixed rail"); P("元件方向无效","Invalid piece exit");
            P("源与目标能量不守恒","Source and goal energy do not balance"); P("参考方向越界","Reference exit is out of range");
            P("联动组无效","Invalid linked-socket group"); P("联动必须为两个独立插槽之间的可逆同类型映射","Linked sockets must use a reversible mapping between two independent sockets of the same type");
            P("参考解违反联动","Reference solution violates linked-socket mapping"); P("同步窗口无效","Invalid synchronization window");
            P("教学目标无效","Invalid lesson target"); P("机关盒关卡损坏","Puzzle data is damaged");
            P("机关盒关卡数量或版本无效","Invalid puzzle count or data version"); P("机关关卡 ID 重复","Duplicate puzzle ID");
            P("插槽状态数量无效","Invalid number of socket states"); P("插槽方向越界","Socket exit is out of range");
            P("联动状态不一致，请重新调整联动插槽","Linked sockets are out of sync; adjust them again");
            P("元件超过库存","Piece count exceeds inventory"); P("空白印记不能再退印","A blank sequence cannot be erased again");
            P("全部接收器精确供能 · 机关已解开","Every receiver has the exact energy needed · Mechanism solved");
            P("机关状态空间超出验证上限","Mechanism state space exceeds the verification limit");
            P("无锁印要求","No rune lock required"); P("尚未开始","Not started");
            P("星光仍在传递","Light is still moving"); P("已停止，请重新点“开始”","Stopped. Select “Start” to try again.");
            P("实际：未抵达","Actual: Not reached"); P("星光完整运行后显示首个阻断与实际结果","The first blockage and actual result appear after the light finishes its run");
            P("库存不足","Not enough pieces"); P("联动两处需要同时占用两件","Both linked sockets need a piece at the same time");
            P("先从其他插槽取回","Remove a piece from another socket first"); P("元件已取回库存","Piece returned to inventory");
            P("联动另一处已同步","Linked socket updated"); P("这个插槽没有该元件的合法出口","This piece has no valid exit from this socket");
            P("已撤销 · 布局恢复","Undone · Layout restored"); P("观察能量流向 · 可暂停并逐段查看","Watch the energy flow · Pause and inspect each step");
            P("已停止 · 可以继续调整，或重新开始","Stopped · Adjust the layout or start again");
            P("当前关卡缺少可行解，请返回选关","No valid solution exists for this level. Return to level select.");
            P("布局满足条件 · 点“开始”验证完整路线","Layout meets the conditions · Select “Start” to test the full route");
            P("取回元件","Remove Piece"); P("空白","Blank"); P("遗迹线索：","Relic clue: ");
            P("提示 1 / 观察：","Hint 1 / Observation: "); P("提示 2 / 关系：","Hint 2 / Relationship: ");
            P("提示 1 / 规则：","Hint 1 / Rule: "); P("提示 2 / 位置：留意发光的 ","Hint 2 / Location: Notice the highlighted ");
            P("提示 3 / 下一步：","Hint 3 / Next Step: "); P("，另一处会一起改变","; the linked socket changes too");
        }

        private static readonly string[] LevelTitles = {
            "The First Turn","Split in Two","The Moon Gate","A Reversed Lock","The Hidden Back","Twin-Lock Casket",
            "Moonlight at the Gate","A Forked Pass","Borrow Moon, Become Star","The Rune That Remains","One Move, Two Changes",
            "Three-Key Casket","The Polarizing Balance","A Brighter Pass","Prism by Position","The Reflected Secret",
            "Before and After the Mirror","Borrowed Reflection","The Fading Echo","Keep the Middle Star","Rewrite the Last Word",
            "A Promise in Time","The Three-Beam Gallery","Finale · Three-Key Resonance" };
        private static readonly string[] Lessons = {
            "Select socket A → install a turn piece → choose the exit to the goal → start.",
            "One equal splitter must light both one-unit goals.",
            "Select a blue goal to read its lock, then find the violet checkpoints. Light records runes in order.",
            "The same two runes can fail in a different order. Read the goal backward, then follow the rails.",
            "Read rune order across front and rear layers; keep the only route open for the branch that needs it.",
            "Meet energy, rune order, and exclusive routes at once. Start with the goal that has the fewest options.",
            "Read the condition gate first; the full rune sequence must match.",
            "Each gate accepts a different rune. Split first, then choose what each route passes through.",
            "The energy already carries Moon, but the goal needs Star. Find the rune swapper.",
            "A swap changes only the last rune, so operation order matters.",
            "Sockets B and C are linked; changing one also changes the other.",
            "The full two-unit route must pass through a swap; linked branches unlock the other goals.",
            "The prism follows its exit markings and may split unevenly. Work backward from the required units.",
            "Meet both the ratio and rune requirements; three units and one unit cannot trade places.",
            "Reserve the shared route for the Star lock, then join the 3D bridge arms. A 2D crossing is not a connection.",
            "A reversal mirror flips the full rune sequence; it does not replace one rune.",
            "Reversing before or after adding a rune produces a different sequence.",
            "Placing a mirror before or after the split changes what both branches inherit. A junction cannot be reused.",
            "The eraser removes the last rune. A blank sequence cannot be erased again.",
            "Work backward from the lock to see what each step must leave; you cannot erase the first or middle rune directly.",
            "The prism, reversal mirror, and eraser together determine both branch energy and rune sequences.",
            "Each rail segment takes one beat. Make the shorter route wait so both goals receive light together.",
            "Folds change the real route length rather than adding a wait. Geometry and linked settings determine the three-beam timing.",
            "Conserve energy, choose where each key comes from, then synchronize all three routes. Links change routing and waiting." };
        private static readonly string[] Objectives = {
            "Relate one exit change to where the light actually travels.","Use one split to satisfy both goals and confirm energy is conserved.",
            "Read the rune lock, then choose a route carrying the correct sequence.","Use both rune order and energy as constraints; reason backward from the lock.",
            "Distinguish front and rear layers and shared junctions; keep the necessary branch open.","Plan inventory, split locations, and rune order together.",
            "Learn that a condition gate checks the full sequence, then test it with light.","Prepare a different access rune for each branch.",
            "Observe the actual sequence before and after replacing its last rune.","Compare results when processing happens at different points in the route.",
            "Operate linked sockets and observe both routes change together.","Use one linked adjustment to satisfy two routes at once.",
            "Distinguish a ratio prism from an even split and route the required energy.","Meet energy and access-rune requirements on both branches.",
            "Join the real bridge arms around the obstacle, then split energy on the shared route.","Verify that a reversal mirror flips the complete rune sequence.",
            "Compare the order of adding a rune and reversing the sequence.","Hit the receiver with a real reflection, then choose where to place the shared mirror.",
            "Verify that the eraser removes only the last rune and cannot erase a blank sequence.","Use three processing steps to keep the middle Star and pass the intermediate gate.",
            "Combine processing order so each lock receives a different result.","Pause and inspect each beat; compare travel time with waiting.",
            "Calculate real foldback length together with linked Moon and Sun routes.","Combine energy, rune processing, linked sockets, and three-way timing." };
        private static readonly string[] Questions = {
            "Does this exit really reach the goal, or is it a dead end?","How many units does each goal need, and how much energy is there before the split?",
            "If the energy is enough, why might a goal still stay locked?","What changes when the same two runes pass in a different order?",
            "At a crossing in the projection, is there really one shared junction?","Which goal has the fewest alternate routes?",
            "Does the gate check the last rune or the whole sequence?","After the split, which part changes each branch's runes?",
            "After a swap, do the earlier runes remain?","Is adding then swapping the same as swapping then adding?",
            "What cost does one route impose when you adjust the other?","How can you secure the branch with the least flexibility first?",
            "Can an even 2-and-2 split satisfy a three-unit goal?","Once the ratio is right, what else must you check?",
            "Do joined bridge tips always let the light through?","Does reversal change energy or rune order?",
            "Does adding the same Sun rune before or after the mirror create the same first rune?",
            "If both routes need a new first rune, should you process before or after splitting?",
            "Which rune must be last if you want to keep a particular rune?","If you cannot erase the first rune directly, how can you move it to the end?",
            "What sequence should each branch have before its final processing step?","How many beats must the earlier route wait to meet the other one?",
            "With the Moon and Sun fold total fixed, how many more folds should the shorter route take?",
            "After securing the energy and processing order, how do you make up the missing beats?" };
        private static readonly string[] Hints = {
            "Check the goal's incoming rail; it connects only to socket A.","The bright arrow on a turn piece marks its active exit; dim rails are options.","Install a turn piece at A, then choose “Upper Right · Goal.”",
            "Both goals need 1 unit, for 2 units of energy total.","Turning changes direction, not energy; this level needs a split.","Install a splitter at A and route its exits to the upper and lower goals.",
            "Select each locked goal and compare its rune sequence with the two violet checkpoints.","Correct energy is not enough. Keep 2 units for one goal; split the other 2, with one branch passing Moon first.","Keep 2 units at A and send them to B; route B through the front Moon station and the lower goal.",
            "Both rune routes carry the same energy, but the goal accepts only one order.","The goal requires Moon→Star. Rotate the view and follow the arrows to see which rune each serial route reaches first.","A splits toward the short upper junction and B; B chooses the front serial route and C; C feeds the lower goal.",
            "Select both goals to read their locks; the upper route has two bridges carrying equal energy.","The lower goal needs Sun and can only use the rear junction; the upper goal needs Moon before Star.","Split at A; send B over the upper front bridge (Moon→Star) and C through the rear Sun junction.",
            "Check the two-unit lock and the Sun lock: they need Moon→Star and exactly one Sun, respectively.","Keep the full two units on B; split C's two units between D and E. B's rear path reverses the order, while D's double-rune path adds an extra Moon.","Split A into B and C; send B through the two-unit Moon→Star route; split C into D and E; D takes the front single-rune path, E the lower Star path.",
            "A gate checks the complete rune sequence. Read its requirement first.","The Moon gate needs Moon; Star is blocked even when the energy is right.","Choose the Moon-rune route.",
            "The two gates need different runes; do not stamp both branches before splitting.","Split A into two routes; B keeps Moon and C keeps Star.","Work backward from the Moon and Star gates separately.",
            "Adding Star creates Moon→Star, which is not the same as Star alone.","A swapper replaces the last rune instead of adding another.","Choose the exit that passes through the rune swapper.",
            "Swapping before or after adding a rune leaves a different full sequence.","The upper route must swap Sun to Moon before the Moon gate, then add Star; the lower route only needs Star.","Check the swap exits at B and C separately.",
            "You cannot tune the two routes independently; B and C change as a pair.","Work backward from the Moon gate to set B, then check whether linked C reaches the Star rune.","Set B to Moon; linked C should then route through Star.",
            "The two-unit goal cannot pass through two splits; the swapper accepts only a final Moon.","B's short Star path is rejected by the swapper; linked D and E must satisfy the Sun and Moon locks together.","Keep both units on B and swap Moon to Star; split C, then set D to Sun and E to Moon.",
            "The goals need different amounts, so an even split will not work.","Read the unit count on each prism exit, not just its direction.","Use 3 units above and 1 below.",
            "Allocate the units first, then satisfy each gate.","Send 3 units to the upper Moon lock and 1 to the lower Star lock.","Route A: 3 to B and 1 to C; set B to Moon and C to Star.",
            "Bring both bridge arms toward the center first, then reserve the shared route for C, the only path to the Star lock.","The tips may appear joined from the front but hit the front obstacle; join them behind it. Prism B must split 3 units into 2 and 1.","Set bridge H to 45° and I to −45°; A sends 3 to B and 1 to C, B sends 2 to D and 1 to E, C keeps the shared route, D takes Moon.",
            "Compare the runes carried by the source with the goal's required order.","The source has Moon→Star, but the goal wants Star→Moon. Reverse the full sequence.","Choose the reversal mirror.",
            "The goal's first Sun must be added last on the original route.","Reversing Moon-Star-Sun produces Sun-Star-Moon.","Add Sun first, then reverse.",
            "First aim the reflected beam at the crystal. Both locks need Star first, so borrow the mirror before splitting.","The mirror normal bisects the incoming and reflected directions; reversing after the split fixes only one branch.","Set mirror H's normal to −45°; P borrows the mirror, D feeds the splitter, A splits evenly, B goes straight to the upper lock, and C swaps Moon to Sun last.",
            "The energy is correct; the lock has one extra Star at the end.","The eraser removes only the last rune.","Choose the route through the eraser.",
            "The goal keeps only the middle Star; the Moon-Star gate also requires Moon→Star after the first step.","Use the engraved gate to infer step A, then work backward from the Star-only goal to find the sequence before the last erasure.","A erases the last rune to leave Moon-Star; B reverses it to Star-Moon; C erases again to leave Star.",
            "Split into 3 and 1 first; both branches inherit Moon-Star.","The upper route erases Star, then swaps Moon to Sun; the lower route reverses, then erases Moon.","Split A into 3 above and 1 below; B erases then swaps to Sun, while C reverses then erases.",
            "The short route is one segment shorter than the long route.","Each segment takes 1 beat, so the short route needs to wait 1 beat.","Set B to wait 1 beat.",
            "Base routes take Moon 4 beats, Star 5, and Sun 6; Moon and Sun share 4 folds.","The Moon route is 2 beats shorter than the Sun route, so give it 2 more folds; then synchronize Star with both.","Split evenly at A and C; set Moon to 3 folds, linked Sun to 1, and Star to 2. All three arrive on beat 7.",
            "Keep 2 units for the full Moon-Star lock; the remaining units must become Sun and Star. D and E are linked, so they cannot be tuned separately.","Both processed routes take 8 beats; the full lock takes 6. Choose different branches with equal waits, then make the full lock wait 2 beats longer.","Split evenly at A and B; set the erase branch at D and linked reverse branch at E to wait 1 beat each. Set C to wait 3; all three locks resonate on beat 9." };
    }
}
