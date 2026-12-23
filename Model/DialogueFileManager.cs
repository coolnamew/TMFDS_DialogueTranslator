using System.Text;
using System.Text.RegularExpressions;

namespace TMFDS_DialogueTranslator.Model
{
    public static class DialogueFileManager
    {
        private static string CurrentFileName = "Dialogue Example.txt";
        private readonly static char[] punctuation = [',', '.', '!', '?', '-', ';', '—', ':'];
        private static readonly Random random = new();
        private static UnityFileHeader? CurrentHeader = null;
        private static bool StringToBool(string str)
        {
            str = str.Trim();
            return str switch
            {
                "0" => false,
                "1" => true,
                _ => throw new ArgumentOutOfRangeException(str),
            };
        }

        public static DialogueChunk ReadDialogueFile(string path)
        {
            CurrentFileName = path.Split('\\').Last();
            ReadingStage currentStage = ReadingStage.GameObject;
            Dictionary<string, string> values = [];
            DialogueChunk chunk;
            using (StreamReader reader = new(Settings.Instance.InputFolder + "\\" + CurrentFileName))
            {
                string? line;
                string key;
                string value;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains('=')) { continue; }
                    (key, value) = ProcessLineWithVar(line);
                    if (key == "raw" || key == "processedRaw") { continue; }
                    switch (currentStage)
                    {
                        case ReadingStage.GameObject:
                            key = "m_GameObject_" + key;
                            break;
                        case ReadingStage.Script:
                            key = "m_Script_" + key;
                            break;
                        default: break;
                    }
                    values.Add(key, value);
                    if (key == "m_GameObject_m_Enabled") { currentStage = ReadingStage.Script; }
                    if (key == "m_Script_m_Name") { currentStage = ReadingStage.Chunk; }
                    if (key == "size") { currentStage = ReadingStage.Frames; break; }
                }

                CurrentHeader = new(
                    Convert.ToInt32(values["m_GameObject_m_FileID"]),
                    Convert.ToInt32(values["m_GameObject_m_PathID"]),
                    StringToBool(values["m_GameObject_m_Enabled"]),
                    Convert.ToInt32(values["m_Script_m_FileID"]),
                    Convert.ToInt32(values["m_Script_m_PathID"]),
                    values["m_Script_m_Name"]
                );
                chunk = new(
                    StringToBool(values["replay"]),
                    values["logName"],
                    (DialogueType) Convert.ToInt32(values["dialogueType"]),
                    StringToBool(values["isHint"]),
                    Convert.ToInt32(values["uniqueID"]),
                    Convert.ToInt32(values["size"])
                );
                values.Clear();
                Speaker speaker = Speaker.Qopilot;
                List<DialoguePart>? parts = null;
                int partsAdded = 0;
                int framesAdded = 0;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains('=')) { continue; }
                    (key, value) = ProcessLineWithVar(line);
                    if (key == "size" && currentStage == ReadingStage.Frames)
                    {
                        currentStage = ReadingStage.Parts;
                        speaker = (Speaker) Convert.ToInt32(values["speaker"]);
                        parts = new(Convert.ToInt32(value));
                        partsAdded = 0;
                        values.Clear();
                        continue;
                    }
                    if (key != "msgDelay")
                    {
                        values.Add(key, value);
                        continue;
                    }
                    if (values.Count > 0)
                    {
                        parts!.Add( new DialoguePart(
                            values["txt"],
                            Convert.ToDouble(values["charDelay"]),
                            StringToBool(values["clearPrev"]),
                            Convert.ToDouble(value)
                        ));
                        partsAdded++;
                        values.Clear();
                        continue;
                    }
                    currentStage = ReadingStage.Frames;
                    chunk.frames[framesAdded] = new DialogueFrame(
                        speaker, 
                        Convert.ToDouble(value), 
                        parts!
                    );
                    framesAdded++;
                    values.Clear();
                }
            }

            if (!File.Exists(Settings.Instance.OutputFolder + "\\" + CurrentFileName))
                return chunk;
            using (StreamReader reader = new(Settings.Instance.OutputFolder + "\\" + CurrentFileName))
            {
                string? line;
                string key;
                string value;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains('=')) { continue; }
                    (key, value) = ProcessLineWithVar(line);
                    if (key == "logName") { chunk.logNameTranslated = value; break; }
                    if (key == "size") { currentStage = ReadingStage.Frames; break; }
                }
                int partsProcessed = 0;
                int framesProcessed = 0;
                List<DialoguePart> parts = [];
                //string translatedText = "";
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains('=')) { continue; }
                    (key, value) = ProcessLineWithVar(line);
                    if (key == "size" && currentStage == ReadingStage.Frames)
                    {
                        currentStage = ReadingStage.Parts;
                        partsProcessed = 0;
                        values.Clear();
                        continue;
                    }
                    if (key != "msgDelay")
                    {
                        values.Add(key, value);
                        continue;
                    }
                    if (values.Count > 0)
                    {
                        parts.Add( new DialoguePart(
                            values["txt"],
                            Convert.ToDouble(values["charDelay"]),
                            StringToBool(values["clearPrev"]),
                            Convert.ToDouble(value)
                        ));
                        partsProcessed++;
                        values.Clear();
                        continue;
                    }
                    currentStage = ReadingStage.Frames;
                    chunk.frames[framesProcessed].translatedText = MergeDialogueStrings(null,parts);
                    parts.Clear();
                    framesProcessed++;
                    values.Clear();
                }
            }

            return chunk;
        }
        public static void WriteDialogueFile(DialogueChunk chunk)
        {
            string filePath = Path.Combine(Settings.Instance.OutputFolder, 
                CurrentFileName.Split('\\').Last());
            
            using (StreamWriter stream = new(filePath))
            {
                stream.WriteLine("0 MonoBehaviour Base");
                stream.WriteLine(" 0 PPtr<GameObject> m_GameObject");
                stream.WriteLine("  0 int m_FileID = " + CurrentHeader!.GameObject_FileID);
                stream.WriteLine("  0 SInt64 m_PathID = " + CurrentHeader!.GameObject_PathID);
                stream.WriteLine(" 1 UInt8 m_Enabled = " + Convert.ToInt32(CurrentHeader!.GameObject_Enabled));
                stream.WriteLine(" 0 PPtr<MonoScript> m_Script");
                stream.WriteLine("  0 int m_FileID = " + CurrentHeader!.Script_FileID);
                stream.WriteLine("  0 SInt64 m_PathID = " + CurrentHeader!.Script_PathID);
                stream.WriteLine($" 1 string m_Name = \"{CurrentHeader!.Script_Name}\"");

                stream.WriteLine(" 1 UInt8 replay = " + Convert.ToInt32(chunk.replay));
                stream.WriteLine($" 1 string logName = \"{chunk.logName}\"");
                stream.WriteLine(" 0 int dialogueType = " + (int)chunk.dialogueType);
                stream.WriteLine(" 1 UInt8 isHint = " + Convert.ToInt32(chunk.isHint));
                stream.WriteLine(" 1 string raw = " + chunk.raw);
                stream.WriteLine(" 1 string processedRaw = " + chunk.processedRaw);
                stream.WriteLine(" 0 int uniqueID = " + chunk.uniqueID);

                stream.WriteLine(" 0 DialogueFrame frames");
                stream.WriteLine($"  1 Array Array ({chunk.frames.Length} items)");
                stream.WriteLine("   0 int size = " + chunk.frames.Length);
                for (int i = 0; i < chunk.frames.Length; i++)
                {

                    stream.WriteLine($"   [{i}]");
                    stream.WriteLine("    0 DialogueFrame data");
                    stream.WriteLine("     0 int speaker = " + (int)chunk.frames[i].speaker);
                    stream.WriteLine("     0 DialoguePart dialogueParts");

                    List<DialoguePart> parts = [];
                    int startIndex = 0;
                    string str = chunk.frames[i].translatedText;
                    
                    foreach (string anim in chunk.frames[i].animations)
                    {
                        str = ReplaceFirst(str, "$$", anim);
                    }
                    int j = 0;
                    while(j < str.Length)
                    {
                        switch (str[j])
                        {
                            case '#':
                                string text = str.Substring(startIndex, j - startIndex).Replace("#", "");
                                double delay = random.NextDouble() * (2.3 - 1.5) + 1.5;
                                parts.Add(new DialoguePart(text,0,true,delay));
                                startIndex = j;
                                j += 2;
                                break;
                            case '@':
                                string text2 = str.Substring(startIndex, j - startIndex).Replace("@", "");
                                double delay2 = random.NextDouble() * (2.3 - 1.5) + 1.5;
                                parts.Add(new DialoguePart(text2, 0, false, delay2));
                                startIndex = j;
                                j += 2;
                                break;
                            case ',':
                                string text3 = str.Substring(startIndex, j - startIndex);
                                double delay3 = random.NextDouble() * (1.7 - 1.2) + 1.2;
                                parts.Add(new DialoguePart(text3, 0, false, delay3));
                                startIndex = j;
                                j += 2;
                                break;
                            case '.':
                            case '!':
                            case '?':
                                string text4 = str.Substring(startIndex, j - startIndex);
                                double delay4 = random.NextDouble() * (2.3 - 1.5) + 1.5;
                                parts.Add(new DialoguePart(text4, 0, false, delay4));
                                startIndex = j;
                                j += 2;
                                break;
                        }
                        j++;
                    }
                    if (startIndex <  str.Length)
                    {
                        string text = str.Substring(startIndex, str.Length - startIndex);
                        double delay = random.NextDouble() * (2.3 - 1.5) + 1.5;
                        parts.Add(new DialoguePart(text, 0, false, delay));
                    }
                    if (str.Length == 0)
                        parts = [new DialoguePart("",0,false,0)];
                    stream.WriteLine($"      1 Array Array ({parts.Count} items)");
                    stream.WriteLine("       0 int size = " + parts.Count);
                    for (int k = 0; k < parts.Count; k++)
                    {
                        DialoguePart part = parts[k];
                        stream.WriteLine($"       [{k}]");
                        stream.WriteLine("        0 DialoguePart data");
                        stream.WriteLine($"        1 string txt = \"{part.txt}\"");
                        stream.WriteLine("         0 float charDelay = " + part.charDelay);
                        stream.WriteLine("         1 UInt8 clearPrev = " + Convert.ToInt32(part.clearPrev));
                        stream.WriteLine("         0 float msgDelay = " + part.msgDelay);
                    }
                    stream.WriteLine("     0 float msgDelay = " + chunk.frames[i].msgDelay);
                }
            }
        }
        private static (string,string) ProcessLineWithVar(string line)
        {
            string[] split = line.Trim().Split('=');
            string[] leftPart = split[0].Split(' ');
            return (leftPart[2], split[1]);
        }
        private static string ReplaceFirst(string text, string search, string replace)
        {
            int pos = text.IndexOf(search);
            if (pos < 0)
            {
                return text;
            }
            return string.Concat(text.AsSpan(0, pos), replace, text.AsSpan(pos + search.Length));
        }
        public static string MergeDialogueStrings(DialogueFrame? frame, List<DialoguePart>? parts)
        {
            parts ??= frame!.dialogueParts;
            if (parts.Count == 1 && parts[0].txt == "") { return ""; }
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
                    endsWithPunctuation = punctuation.Contains(parts[i].txt[^2]);
                else
                    endsWithPunctuation = punctuation.Contains(parts[i].txt[^1]);
                if (!endsWithPunctuation)
                    stringBuilder.Append("@");
            }
            string str = stringBuilder.ToString();
            if (string.IsNullOrEmpty(str)) { return ""; }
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
                frame?.animations.Add(str.Substring(num, num2));
                str = str.Replace(str.Substring(num, num2), "$$");
            }

            return str;
        }
    }

    enum ReadingStage { GameObject, Script, Chunk, Frames, Parts }
    public class UnityFileHeader
    {
        public readonly int GameObject_FileID;
        public readonly int GameObject_PathID;
        public readonly bool GameObject_Enabled;
        public readonly int Script_FileID;
        public readonly int Script_PathID;
        public readonly string Script_Name;
        public UnityFileHeader(int _gmFile, int _gmPath, bool _gnEnabled, int _sFile, int _sPath, string _sName)
        {
            GameObject_FileID = _gmFile;
            GameObject_PathID = _gmPath;
            GameObject_Enabled = _gnEnabled;
            Script_FileID = _sFile;
            Script_PathID = _sPath;
            Script_Name = _sName.Trim().Trim('\"');
        }
    }
}

