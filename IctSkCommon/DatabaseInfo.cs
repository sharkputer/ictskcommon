using IctSkCommon.Utils;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IctSkCommon
{
    public class DatabaseInfo
    {
        public enum DB_Type
        {
            ORACLE,
            MS_SQL,
            TIBERO,
            MY_SQL, // 해당 데이터 베이스 사용 시 System.Runtime.CompilerServices.Unsafe 설치 필수 (Nuget)
            MARIA_DB, // 해당 데이터 베이스 사용 시 System.Runtime.CompilerServices.Unsafe 설치 필수
            POSTGRESQL,
            TiberoDataAccess
        };

        public String DBIP { set; get; }
        public String DBName { set; get; }
        public String DBUser { set; get; }
        public String DBPwd { set; get; }
        public String DBPort { set; get; }
        public DB_Type DBType { set; get; }

        public DatabaseInfo()
        {
            DBIP = "127.0.0.1";
            DBName = "dfs";
            DBUser = "root";
            DBPwd = "********";
            DBPort = "3306";
            DBType = DB_Type.MY_SQL;
        }

        public void LoadDBInfo()
        {
            DBIP = (AppConfiguration.GetAppConfig("DB_IP") == null ? DBIP : AppConfiguration.GetAppConfig("DB_IP"));
            DBName = (AppConfiguration.GetAppConfig("DB_Name") == null ? DBName : AppConfiguration.GetAppConfig("DB_Name"));
            DBUser = AppConfiguration.GetAppConfig("DB_User") == null ? DBUser : AppConfiguration.GetAppConfig("DB_User");

            // 2021-07-09, By Pointor - Encryption 적용            
            string strTmp = AppConfiguration.GetAppConfig("DB_Pwd") == null ? DBPwd : AppConfiguration.GetAppConfig("DB_Pwd");
            AESEncrypt Aes = new AESEncrypt();
            DBPwd = Aes.Dec(strTmp);

            DBPort = AppConfiguration.GetAppConfig("DB_Port") == null ? DBPort : AppConfiguration.GetAppConfig("DB_Port");
            String dbType = AppConfiguration.GetAppConfig("DB_Type");

            if (dbType != null)
                DBType = (DB_Type)Enum.Parse(typeof(DB_Type), dbType);
        }

        public void LoadDBInfo(string key)
        {
            DBIP = (AppConfiguration.GetAppConfig(key+"_IP") == null ? DBIP : AppConfiguration.GetAppConfig(key + "_IP"));
            DBName = (AppConfiguration.GetAppConfig(key + "_Name") == null ? DBName : AppConfiguration.GetAppConfig(key + "_Name"));
            DBUser = AppConfiguration.GetAppConfig(key + "_User") == null ? DBUser : AppConfiguration.GetAppConfig(key + "_User");
            //DBPwd = AppConfiguration.GetAppConfig(key + "_Pwd") == null ? DBPwd : AppConfiguration.GetAppConfig(key + "_Pwd");

            // 2021-07-09, By Pointor - Encryption 적용            
            string strTmp = AppConfiguration.GetAppConfig(key+"_Pwd") == null ? DBPwd : AppConfiguration.GetAppConfig(key+"_Pwd");
            AESEncrypt Aes = new AESEncrypt();
            DBPwd = Aes.Dec(strTmp);

            DBPort = AppConfiguration.GetAppConfig(key + "_Port") == null ? DBPort : AppConfiguration.GetAppConfig(key + "_Port");
            String dbType = AppConfiguration.GetAppConfig(key + "_Type");

            if (dbType != null)
                DBType = (DB_Type)Enum.Parse(typeof(DB_Type), dbType);
        }

        public void SaveDBInfo()
        {
            AppConfiguration.SetAppConfig("DB_IP", DBIP);
            AppConfiguration.SetAppConfig("DB_Name", DBName);
            AppConfiguration.SetAppConfig("DB_User", DBUser);
            //AppConfiguration.SetAppConfig("DB_Pwd", DBPwd);

            // 2021-07-09, By Pointor - Password Encryption 적용
            AESEncrypt Aes = new AESEncrypt();
            string strTmp = Aes.Enc(DBPwd);
            AppConfiguration.SetAppConfig("DB_Pwd", strTmp);

            AppConfiguration.SetAppConfig("DB_Port", DBPort);
            AppConfiguration.SetAppConfig("DB_Type", DBType.ToString());
        }

        public String GetConnectString()
        {
            String ret = String.Empty;

            switch (DBType)
            {
                case DB_Type.TIBERO:
                    {
                        ret = $"Provider=tbprov.Tbprov; Location={DBIP},{DBPort};";
                        ret += $" Data Source={DBName};UserID={DBUser};Password={DBPwd}";
                    }
                    break;
                case DB_Type.MS_SQL:
                    {
                        ret = $"server={DBIP};";
                        ret += $"database={DBName};uid={DBUser};pwd={DBPwd}";
                    }
                    break;
                case DB_Type.ORACLE:
                    {
                        ret = $"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=";
                        ret += $"(PROTOCOL=TCP)(HOST={DBIP})(PORT={DBPort})))";
                        ret += $"(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME={DBName})));";
                        ret += $"UserID={DBUser};Password={DBPwd};Connection Timeout=30;";
                    }
                    break;
                case DB_Type.POSTGRESQL:
                    {
                        ret = $"Server={DBIP};Port={DBPort};UserId={DBUser};Password={DBPwd};Database={DBName};";
                    }
                    break;
                case DB_Type.MY_SQL:
                case DB_Type.MARIA_DB:
                    {
                        ret = $"Server={DBIP};Port={DBPort};UserID={DBUser};Password={DBPwd};Database={DBName};persistsecurityinfo=True;SslMode=none;CharSet=utf8";
                    }
                    break;
                case DB_Type.TiberoDataAccess:
                    {
                        ret = $"User Id={DBUser}; Password={DBPwd};Data Source = (INSTANCE =(HOST={DBIP})(PORT={DBPort})(DB_NAME={DBName})";
                    }
                    break;
            }
            return ret;
        }

        public bool ExcuteNonQuery(string QueryStr)
        {
            bool Ret = false;

            switch(DBType)
            {
                case DB_Type.MY_SQL:
                case DB_Type.MARIA_DB:
                    {
                        Ret = Run.MySql.ExcuteNonQuery(GetConnectString(), QueryStr);
                        break;
                    }
            }

            return Ret;
        }

        public SqlData ExcuteQuery(string QueryStr)
        {
            SqlData sqldata = new SqlData();

            switch(DBType)
            {
                case DB_Type.MY_SQL:
                case DB_Type.MARIA_DB:
                    {
                        sqldata = Run.MySql.ExcuteQuery(GetConnectString(), QueryStr);
                        break;
                    }
            }

            return sqldata;
        }

        public class SqlData
        {
            public Dictionary<string, List<string>> Data = null;

            public int ColumnCount
            {
                get { return Data == null ? 0 : Data.Count; }
            }

            public int RowCount
            {
                get { return Data == null ? 0 : Data.Last().Value.Count; }
            }
        }

        static class Run
        {
            public static class MySql
            {
                public static bool ExcuteNonQuery(string ConnStr, string QueryStr)
                {
                    bool IsSuccess = false;

                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(ConnStr))
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(@QueryStr, conn);
                            int ret = cmd.ExecuteNonQuery();

                            if (ret >= 0)
                                IsSuccess = true;

                            LogFile.WriteLog($"NonQuery Result => \nQuery : {QueryStr},\nResult : {IsSuccess}");
                        }
                    }
                    catch (Exception ex)
                    {
                        IsSuccess = false;
                        LogFile.WriteLog($"NonQuery Failed => \nQuery : {QueryStr},\nError : {ex.Message} ");
                    }

                    return IsSuccess;
                }

                public static SqlData ExcuteQuery(string ConnStr, string QueryStr)
                {
                    SqlData sqldata = new SqlData();

                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(ConnStr))
                        {
                            conn.Open();
                            MySqlCommand cmd = new MySqlCommand(@QueryStr, conn);
                            MySqlDataReader reader = cmd.ExecuteReader();

                            sqldata.Data = new Dictionary<string, List<string>>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                sqldata.Data.Add(reader.GetName(i), new List<string>());
                            }

                            string LastKey = "";
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    foreach (KeyValuePair<string, List<string>> readone in sqldata.Data)
                                    {
                                        readone.Value.Add(reader[readone.Key].ToString());
                                        LastKey = readone.Key;
                                    }
                                }
                            }

                            LogFile.WriteLog($"Query Result => \nQuery : {QueryStr},\nResult Row Count : {sqldata.RowCount}");
                        }
                    }
                    catch (Exception ex)
                    {
                        sqldata.Data = null;
                        LogFile.WriteLog($"NonQuery Failed => \nQuery : {QueryStr},\nError : {ex.Message} ");
                    }

                    return sqldata;
                }
            }
        }
    }
}
