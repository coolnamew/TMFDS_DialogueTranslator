using System.Text;

namespace TMFDS_DialogueTranslator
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
        public readonly string logName;
        /// <summary>
        /// Type of dialogue
        /// </summary>
        public readonly DialogueType dialogueType;
        /// <summary>
        /// Is this dialogue a hint
        /// </summary>
        public readonly bool isHint;
        /// <summary>
        /// All dialogue in one string
        /// </summary>
        public string raw = "";
        /// <summary>
        /// raw, but without all of the parser tokens.
        /// </summary>
        public string processedRaw = "";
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
            logName = _logName;
            dialogueType = _dialogueType;
            isHint = _isHint;
            uniqueID = _uniqueID;
            frames = new DialogueFrame[dialogueFrameCount];
            frames[0] = new DialogueFrame(Speaker.Alan, 0, 2);
            frames[1] = new DialogueFrame(Speaker.BScientist, 0, 2);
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
    public struct DialogueFrame
    {
        /// <summary>
        /// Speaker
        /// </summary>
        public readonly Speaker speaker;
        /// <summary>
        /// Lines of dialogue
        /// </summary>
        public readonly DialoguePart[] dialogueParts;
        /// <summary>
        /// Delay of lines
        /// </summary>
        public readonly float msgDelay;
        public DialogueFrame(Speaker _speaker, float _msgDelay, int dialoguePartsCount)
        {
            speaker = _speaker;
            msgDelay = _msgDelay;
            dialogueParts = new DialoguePart[dialoguePartsCount];
            dialogueParts[0] = new DialoguePart("blah blah blah", 0, true, 0);
            dialogueParts[1] = new DialoguePart("blah but again!", 0, true, 0);
        }
        public string GetMergedDialogueString()
        {
            StringBuilder stringBuilder = new ();
            for (int i = 0; i < dialogueParts.Length; i++)
            {
                if (i != 0 && dialogueParts[i].clearPrev && dialogueParts[i - 1].txt[0] != ' ')
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append(dialogueParts[i].txt);
            }
            return stringBuilder.ToString();
        }
    }
    /// <summary>
    /// One line of dialogue, that game shows in the dialogue box
    /// </summary>
    public struct DialoguePart
    {
        /// <summary>
        /// Text of line
        /// </summary>
        public string txt;
        /// <summary>
        /// Speed with which game draws this line
        /// </summary>
        public readonly float charDelay;
        /// <summary>
        /// Should game clear previous line before drawing this one
        /// </summary>
        public readonly bool clearPrev;
        /// <summary>
        /// Time after this line before the next line
        /// </summary>
        public readonly float msgDelay;
        public DialoguePart(string _txt, float _charDelay, bool _clearPrev, float _msgDelay)
        {
            txt = _txt;
            charDelay = _charDelay;
            clearPrev = _clearPrev;
            msgDelay = _msgDelay;
        }
    }
}