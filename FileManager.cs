using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace TMFDS_DialogueTranslator
{
    public static class FileManager
    {
        public static string CurrentFileName = "Dialogue Example.txt";
        public static UnityFIleHeader? CurrentHeader = null;
        public static bool StringToBool(string str)
        {
            return str switch
            {
                "0" => false,
                "1" => true,
                _ => false,
            };
        }


        public static DialogueChunk ReadDialogueChunk()
        {
            ReadingStage currentStage = ReadingStage.GameObject;
            Dictionary<string, string> values = [];
            using (StreamReader reader = new(CurrentFileName))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains('=')) { continue; }

                    if (line.Contains('='))
                    {
                        string[] split = line.Split('=');
                        string rigthPart = split[1];
                        string[] leftPart = split[0].Split(' ');
                        string[] leftPartSanitized = new string[3];
                        int lpsIndex = 0;
                        foreach (var i in leftPart)
                            if (i.Length > 0)
                            {
                                leftPartSanitized[lpsIndex] = i;
                                lpsIndex++;
                            }
                        if (leftPartSanitized[2] == "raw" || leftPartSanitized[2] == "processedRaw") { continue; }
                        switch (currentStage)
                        {
                            case ReadingStage.GameObject:
                                leftPartSanitized[2] = "m_GameObject_" + leftPartSanitized[2];
                                break;
                            case ReadingStage.Script:
                                leftPartSanitized[2] = "m_Script_" + leftPartSanitized[2];
                                break;
                            default: break;
                        }
                        values.Add(leftPartSanitized[2], rigthPart);
                        if (leftPartSanitized[2] == "m_GameObject_m_Enabled") { currentStage = ReadingStage.Script; }
                        if (leftPartSanitized[2] == "m_Script_m_Name") { currentStage = ReadingStage.Chunk; }
                        if (leftPartSanitized[2] == "size") { currentStage = ReadingStage.Frames; break; }
                    }
                }
            }

            int gmFile = Convert.ToInt32(values["m_GameObject_m_FileID"]);
            int gmPath = Convert.ToInt32(values["m_GameObject_m_PathID"]);
            bool gmEnabled = StringToBool(values["m_GameObject_m_Enabled"]);
            int sFile = Convert.ToInt32(values["m_Script_m_FileID"]);
            int sPath = Convert.ToInt32(values["m_Script_m_PathID"]);
            string sName = values["m_Script_m_Name"];
            bool replay = StringToBool(values["replay"]);
            string logName = values["logName"];
            DialogueType dialogueType = (DialogueType)Convert.ToInt32(values["dialogueType"]);
            bool isHint = StringToBool(values["isHint"]);
            int uniqueID = Convert.ToInt32(values["uniqueID"]);
            int dialogueFrameCount = Convert.ToInt32(values["size"]);
            DialogueChunk chunk = new(replay, logName, dialogueType, isHint, uniqueID, dialogueFrameCount);
            CurrentHeader = new(gmFile, gmPath, gmEnabled, sFile, sPath, sName);
            MessageBox.Show(values.Count.ToString());
            foreach (var i in values)
            {
                MessageBox.Show(i.Key + " " + i.Value);
            }
            return chunk;
        }
    }
    enum ReadingStage { GameObject, Script, Chunk, Frames, Parts }
    public class UnityFIleHeader
    {
        public readonly int m_GameObject_FileID;
        public readonly int m_GameObject_PathID;
        public readonly bool m_GameObject_Enabled;
        public readonly int m_Script_FileID;
        public readonly int m_Script_PathID;
        public readonly string m_Script_Name;
        public UnityFIleHeader(int _gmFile, int _gmPath, bool _gnEnabled, int _sFile, int _sPath, string _sName)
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

