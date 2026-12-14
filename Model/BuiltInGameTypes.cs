using System.Text;
using System.Xml.Linq;

namespace TMFDS_DialogueTranslator.Model
{
    public enum DialogueType
    {
        advancement,
        struggleHint,
        entryNudge,
        dopplerBreak,
        miscListener,
        computerUpdate,
        returnFromBreak,
        dictionary,
        journalEntries,
        conversation
    }
    public enum Speaker
    {
        Alan,
        BScientist,
        Carrie,
        Doppler,
        AutoLog,
        Pilot,
        Qopilot
    }
    /// <summary>
    /// The entire dialogue from start to finish
    /// </summary>
    public class DialogueChunk
    {
        private string _raw = "";
        /// <summary>
        /// Will play again (without being logged), if called for again. 
        /// Useful for catching bugs with Doppler Breaks and other events 
        /// that depend on and expect Dialogue Chunks to play and complete. 
        /// These will still not be logged multiple times.
        /// </summary>
        public readonly bool replay;
        /// <summary>
        /// The name this dialogue given in Logs
        /// </summary>
        public string logName;

        public string logNameTranslated = "";
        /// <summary>
        /// Type of dialogue
        /// </summary>
        public readonly DialogueType dialogueType;
        /// <summary>
        /// Is this dialogue a hint
        /// </summary>
        public readonly bool isHint;
        /// <summary>
        /// Entire dialogue in one string
        /// </summary>
        public string raw 
        { 
            get
            {
                if (_raw != "") { return _raw; }
                string result = "\"";
                for (int i = 0; i < frames.Length; i++)
                {
                    result += frames[i].speaker switch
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
                    result += ": " + frames[i].GetMergedDialogueString() + "\\n\\n";
                }
                result += "\"";
                _raw = result;
                return _raw;
            } 
        }
        /// <summary>
        /// raw, but without all of the parser tokens.
        /// </summary>
        public string processedRaw => RemoveAnimCommands(raw);
        /// <summary>
        /// ID of dialogue. Do not touch
        /// </summary>
        public readonly int uniqueID;
        /// <summary>
        /// The actuall lines, separated by speaker
        /// </summary>
        public readonly DialogueFrame[] frames;
        public DialogueChunk (bool _replay, string _logName, DialogueType _dialogueType, bool _isHint, int _uniqueID, int dialogueFrameCount)
        {
            replay = _replay;
            logName = _logName.Trim().Trim('\"');
            dialogueType = _dialogueType;
            isHint = _isHint;
            uniqueID = _uniqueID;
            frames = new DialogueFrame[dialogueFrameCount];
        }
        public static string RemoveAnimCommands(string str)
        {
            for (int num = str.IndexOf("$anim"); num != -1; num = str.IndexOf("$anim", num))
            {
                int num2 = 6;
                while (num + num2 >= str.Length)
                {
                    num2--;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                str = str.Remove(num, num2);
            }
            if (str.Contains("$anim"))
            {
                Console.WriteLine("Processed string still contains a '$anim' token.");
            }
            return str;
        }
    }
    /// <summary>
    /// All of the lines one speaker says, without interuptions by other speakers
    /// </summary>
    public class DialogueFrame
    {
        /// <summary>
        /// Speaker
        /// </summary>
        public readonly Speaker speaker;
        /// <summary>
        /// Lines of dialogue
        /// </summary>
        public List<DialoguePart> dialogueParts;
        /// <summary>
        /// Delay of lines
        /// </summary>
        public readonly double msgDelay;
        private readonly List<string> animations = [];
        private readonly char[] punctuation = [',', '.', '!', '?', '-', ';', '—', ':'];
        public DialogueFrame(Speaker _speaker, double _msgDelay, List<DialoguePart> parts)
        {
            speaker = _speaker;
            msgDelay = _msgDelay;
            dialogueParts = parts;
        }
        public string GetMergedDialogueString()
        {
            StringBuilder stringBuilder = new ();
            for (int i = 0; i < dialogueParts.Count; i++)
            {
                stringBuilder.Append(dialogueParts[i].txt);
                if (dialogueParts[i].clearPrev)
                {
                    stringBuilder.Append("#");
                    continue;
                }
                bool endsWithPunctuation = true;
                // ^ is an Index from end operator,
                // [^1] is the last element
                // [^2] is the second-from-last element
                if (dialogueParts[i].txt.EndsWith(' '))
                    endsWithPunctuation = punctuation.Contains(dialogueParts[i].txt[^2]);
                else
                    endsWithPunctuation = punctuation.Contains(dialogueParts[i].txt[^1]);
                if (!endsWithPunctuation)
                    stringBuilder.Append("@");
            }
            string str = stringBuilder.ToString();
            for (int num = str.IndexOf("$anim"); num != -1; num = str.IndexOf("$anim", num))
            {
                int num2 = 6;
                while (num + num2 >= str.Length)
                {
                    num2--;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                animations.Add(str.Substring(num, num2));
                str = str.Replace(str.Substring(num, num2),"$$");
            }
            
            return str;
        }
    }
    /// <summary>
    /// One line of dialogue, that game shows in the dialogue box
    /// </summary>
    public class DialoguePart
    {
        /// <summary>
        /// Text of line
        /// </summary>
        public string txt;
        /// <summary>
        /// Speed with which game draws this line
        /// </summary>
        public double charDelay;
        /// <summary>
        /// Should game clear previous line before drawing this one
        /// </summary>
        public bool clearPrev;
        /// <summary>
        /// Time after this line before the next line
        /// </summary>
        public double msgDelay;
        public string txtTranslated = "";
        public DialoguePart(string _txt, double _charDelay, bool _clearPrev, double _msgDelay)
        {
            txt = _txt.Trim().Trim('\"');
            charDelay = _charDelay;
            clearPrev = _clearPrev;
            msgDelay = _msgDelay;
        }
        public DialoguePart(string _txt, double _charDelay, bool _clearPrev, double _msgDelay, string _txtTranslated)
        {
            txt = _txt.Trim().Trim('\"');
            charDelay = _charDelay;
            clearPrev = _clearPrev;
            msgDelay = _msgDelay;
            txtTranslated = _txtTranslated.Trim().Trim('\"');
        }
        public DialoguePart()
        {
            txt = "";
            charDelay = 0.0;
            clearPrev= false;
            msgDelay= 0.0;
        }
    }
}