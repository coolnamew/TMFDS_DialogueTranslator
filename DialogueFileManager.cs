using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Text;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Text.Json;

namespace TMFDS_DialogueTranslator
{
    public static class DialogueFileManager
    {
        public static string CurrentFileName = "Dialogue Example.txt";

        private static UnityFileHeader? CurrentHeader = null;
        private readonly static Dictionary<string, string> FieldTypePairs = [];
        private static bool StringToBool(string str)
        {
            return str switch
            {
                "0" => false,
                "1" => true,
                _ => false,
            };
        }

        public static DialogueChunk ReadDialogueFile()
        {
            ReadingStage currentStage = ReadingStage.GameObject;
            Dictionary<string, string> values = [];
            DialogueChunk chunk;
            using (StreamReader reader = new(CurrentFileName))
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
                DialoguePart[]? parts = null;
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
                        parts = new DialoguePart[Convert.ToInt32(value)];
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
                        parts![partsAdded] = new DialoguePart(
                            values["txt"],
                            Convert.ToDouble(values["charDelay"]),
                            StringToBool(values["clearPrev"]),
                            Convert.ToDouble(value)
                        );
                        partsAdded++;
                        values.Clear();
                        continue;
                    }
                    currentStage = ReadingStage.Frames;
                    chunk.frames[framesAdded] = new DialogueFrame(
                        speaker, 
                        Convert.ToDouble(value), 
                        (DialoguePart[]) parts!.Clone()
                    );
                    framesAdded++;
                    values.Clear();
                }
            }
            JsonSerializerOptions o = new();
            o.IncludeFields = true;
            MessageBox.Show(JsonSerializer.Serialize(chunk,o));
            return chunk;
        }
        private static (string,string) ProcessLineWithVar(string line)
        {
            string[] split = line.Trim().Split('=');
            string[] leftPart = split[0].Split(' ');
            if (!FieldTypePairs.ContainsKey(leftPart[2]))
                FieldTypePairs.Add(leftPart[2], leftPart[1]);
            return (leftPart[2], split[1]);
        }
    }

    enum ReadingStage { GameObject, Script, Chunk, Frames, Parts }
    public class UnityFileHeader
    {
        public readonly int m_GameObject_FileID;
        public readonly int m_GameObject_PathID;
        public readonly bool m_GameObject_Enabled;
        public readonly int m_Script_FileID;
        public readonly int m_Script_PathID;
        public readonly string m_Script_Name;
        public UnityFileHeader(int _gmFile, int _gmPath, bool _gnEnabled, int _sFile, int _sPath, string _sName)
        {
            m_GameObject_FileID = _gmFile;
            m_GameObject_PathID = _gmPath;
            m_GameObject_Enabled = _gnEnabled;
            m_Script_FileID = _sFile;
            m_Script_PathID = _sPath;
            m_Script_Name = _sName;
        }
    }
}

