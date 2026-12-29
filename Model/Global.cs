using System.Text;

namespace TMFDS_DialogueTranslator.Model
{
    public static class Global
    {
        public readonly static char[] Punctuation = [',', '.', '!', '?', '-', ';', '—', ':'];

        public static string MergeDialogueStrings(DialogueFrame frame)
        {
            (string str, List<string> anims) = MergeDialogueStringsInsideWrapper(frame.dialogueParts);
            frame.animations.AddRange(anims);
            return str;
        }

        public static string MergeDialogueStrings(List<DialoguePart> parts)
        {
            (string str, _) = MergeDialogueStringsInsideWrapper(parts);
            return str;
        }

        private static (string, List<string>) MergeDialogueStringsInsideWrapper(List<DialoguePart> parts)
        {
            List<string> anims = [];
            if (parts.Count == 1 && parts[0].txt == "") { return ("", anims); }
            StringBuilder stringBuilder = new();
            for (int i = 0; i < parts.Count; i++)
            {
                stringBuilder.Append(parts[i].txt);
                if (parts[i].clearPrev)
                {
                    stringBuilder.Append('#');
                    continue;
                }
                bool endsWithPunctuation = true;
                // ^ is an Index from end operator,
                // [^1] is the last element
                // [^2] is the second-from-last element
                if (parts[i].txt.EndsWith(' '))
                    endsWithPunctuation = Punctuation.Contains(parts[i].txt[^2]);
                else
                    endsWithPunctuation = Punctuation.Contains(parts[i].txt[^1]);
                if (!endsWithPunctuation)
                    stringBuilder.Append('@');
            }
            string str = stringBuilder.ToString();

            for (int num = str.IndexOf("$anim"); num != -1; num = str.IndexOf("$anim", num))
            {
                int num2 = 6;
                while (num + num2 >= str.Length)                
                    num2--;                
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))               
                    num2++;
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))                
                    num2++;                
                anims.Add(str.Substring(num, num2));
                str = str.Replace(str.Substring(num, num2), "$$");
            }
            if (str == null) { return ("", anims); }
            return (str, anims);
        }
        public static string SpeakerEnumToSettingsValue(Speaker value)
        {
            return value switch
            {
                Speaker.Alan => Settings.Instance.AcronimA,
                Speaker.BScientist => Settings.Instance.AcronimB,
                Speaker.Carrie => Settings.Instance.AcronimC,
                Speaker.Doppler => Settings.Instance.AcronimD,
                Speaker.AutoLog => Settings.Instance.AcronimL,
                Speaker.Pilot => Settings.Instance.AcronimP,
                Speaker.Qopilot => Settings.Instance.AcronimQ,
                _ => "error",
            };
        }
    }
}
