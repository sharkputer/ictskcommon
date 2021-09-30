using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;

namespace IctSkCommon.Sys
{
    public static class Process
    {
        public static void Kill(string ProgramName)
        {
            foreach (System.Diagnostics.Process process in System.Diagnostics.Process.GetProcesses())
            {
                if (process.ProcessName == ProgramName)
                {
                    process.Kill();
                }
            }
        }

        public static void Run(string ProgramPath, string ProgramName)
        {
            System.Diagnostics.Process process = new System.Diagnostics.Process();
            process.StartInfo.WorkingDirectory = new FileInfo(ProgramPath).Directory.FullName;
            process.StartInfo.FileName = ProgramName;
            process.StartInfo.UseShellExecute = true;
            process.StartInfo.Verb = "runas";
            process.Start();
        }
    }
}
