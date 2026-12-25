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
        //private string _raw = "";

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
                //if (_raw != "") { return _raw; }
                //string result = "\"";
                //for (int i = 0; i < frames.Length; i++)
                //{
                //    result += frames[i].speaker switch
                //    {
                //        Speaker.Alan => Settings.Instance.AcronimA,
                //        Speaker.BScientist => Settings.Instance.AcronimB,
                //        Speaker.Carrie => Settings.Instance.AcronimC,
                //        Speaker.Doppler => Settings.Instance.AcronimD,
                //        Speaker.AutoLog => Settings.Instance.AcronimL,
                //        Speaker.Pilot => Settings.Instance.AcronimP,
                //        Speaker.Qopilot => Settings.Instance.AcronimQ,
                //        _ => "error",
                //    };
                //    result += ": " + Global.MergeDialogueStrings(frames[i]) + "\\n\\n";
                //}
                //result += "\"";
                //_raw = result;
                //return _raw;
                return "\"i dont think this field is actually used in game\"";
            } 
        }
        /// <summary>
        /// Entire dialogue in one string, but without all of the parser tokens.
        /// </summary>
        public string processedRaw
        {
            get
            {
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
                    result += ": ";
                    if (frames[i].translatedText != "")
                        result += frames[i].translatedText;
                    else
                        result += "Not translated yet";
                    result += "\\n\\n";
                }
                result += "\"";
                result = result.Replace("$$", "").Replace("#", "").Replace("@", "");
                return result;
            }
        }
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
        public string translatedText = "";
        public readonly List<string> animations = [];
        
        public DialogueFrame(Speaker _speaker, double _msgDelay, List<DialoguePart> parts)
        {
            speaker = _speaker;
            msgDelay = _msgDelay;
            dialogueParts = parts;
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
        public DialoguePart(string _txt, double _charDelay, bool _clearPrev, double _msgDelay)
        {
            txt = _txt.Trim().Trim('\"').Replace("#","").Replace("@", "");
            charDelay = _charDelay;
            clearPrev = _clearPrev;
            msgDelay = _msgDelay;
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