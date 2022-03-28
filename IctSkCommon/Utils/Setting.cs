using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Windows;
using IniFileParser.Model;
using System.IO;

namespace IctSkCommon.Utils
{
    public static class Setting
    {
        public static class AppConfiguration
        {
            public static string GetValue(string key, string OthreConfigPath = "")
            {
                string result = "";

                if (OthreConfigPath.Length > 0)
                {
                    Configuration config = OPenConfiguration(OthreConfigPath);
                    result = config.AppSettings.Settings[key].Value;
                }
                else
                {
                    result = ConfigurationManager.AppSettings[key];
                }


                if (result == null)
                    throw new ConfigurationErrorsException("해당 설정 값이 존재하지 않습니다.");

                return result;
            }

            public static void SetValue(string key, string value)
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                KeyValueConfigurationCollection cfgCollection = config.AppSettings.Settings;

                try { cfgCollection.Remove(key); }
                catch { }

                cfgCollection.Add(key, value);

                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name);
            }

            public static void Add(string key, string value)
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                KeyValueConfigurationCollection cfgCollection = config.AppSettings.Settings;

                cfgCollection.Add(key, value);

                config.Save(ConfigurationSaveMode.Modified);
                ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name);
            }

            public static void Remove(string key)
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                KeyValueConfigurationCollection cfgCollection = config.AppSettings.Settings;

                try
                {
                    cfgCollection.Remove(key);

                    config.Save(ConfigurationSaveMode.Modified);
                    ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name);
                }
                catch { }
            }

            static Configuration OPenConfiguration(string configFile)
            {

                ExeConfigurationFileMap filemap = new ExeConfigurationFileMap();
                filemap.ExeConfigFilename = configFile;

                return ConfigurationManager.OpenMappedExeConfiguration(filemap, ConfigurationUserLevel.None);

            }
        }

        public static class INI
        {
            static string _Path;
            public static string Path
            {
                get { return _Path; }
                set
                {
                    _Path = value;
                    CheckINI(_Path);
                }
            }

            public static string GetValue(string section, string key, string OtherFilePath = "")
            {
                var parser = new IniFileParser.IniFileParser();
                IniData data = parser.ReadFile(OtherFilePath.Length > 0 ? OtherFilePath : Path);
                string return_INI = data[section][key];

                if (return_INI == null || return_INI == "")
                    return_INI = "";
                //    throw new Exception("해당 설정 값이 존재하지 않습니다.");

                return return_INI;
            }

            public static void SetValue(string section, string key, string value, string OtherFilePath = "")
            {
                var parser = new IniFileParser.IniFileParser();

                IniData data;

                try { data = parser.ReadFile(OtherFilePath.Length > 0 ? OtherFilePath : Path); }
                catch (Exception e) { data = new IniData(); }

                data[section][key] = value;
                parser.WriteFile(OtherFilePath.Length > 0 ? OtherFilePath : Path, data, Encoding.Default);
            }

            static void CheckINI(string path)
            {
                FileInfo fi = new FileInfo($"{AppDomain.CurrentDomain.BaseDirectory}{path}");

                if (!Directory.Exists(fi.DirectoryName))
                    Directory.CreateDirectory(fi.DirectoryName);

                if (!fi.Exists)
                {
                    IniFileParser.IniFileParser parser = new IniFileParser.IniFileParser();
                    IniData data = new IniData();
                    parser.WriteFile(path, data, Encoding.Default);
                }
            }
        }

        public static class AppResource
        {
            public static object GetValue(string key)
            {
                return Application.Current.Resources[key];
            }
        }
    }
}
