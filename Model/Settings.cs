using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TMFDS_DialogueTranslator.Model
{
    public class Settings
    {
        private static readonly string settingsFileName = "Settings.JSON";
        private static Settings? instanse = null;
        public static Settings Instance
        {
            get
            {
                if (instanse != null) 
                    return instanse;
                if (!File.Exists(settingsFileName))
                    instanse = new Settings();
                else
                {
                    StreamReader reader = new(settingsFileName);
                    string line = reader.ReadLine();
                    if (line.IsWhiteSpace() || line == null) { throw new ArgumentNullException(); }
                    reader.Close();
                    instanse = JsonSerializer.Deserialize<Settings>(line);
                }
                return instanse!;
            }
        }
        public string AcronimA { get; set; } = "A";
        public string AcronimB { get; set; } = "B";
        public string AcronimC { get; set; } = "C";
        public string AcronimD { get; set; } = "D";
        public string AcronimL { get; set; } = "L";
        public string AcronimP { get; set; } = "P";
        public string AcronimQ { get; set; } = "Q";
        private Settings() { }
        
    }
}
