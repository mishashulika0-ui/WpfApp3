using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace WpfApp3
{
    public class MonitoringService
    {
        private bool isRunning = true;
        private string logFile;
        private bool trackKeyboard;
        private bool trackProcesses;
        private bool moderWords;
        private bool moderApps;
        private string[] badWords;
        private string[] badApps;
        private string currentWord = "";
        private bool[] previousKeyState = new bool[256];

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        public MonitoringService(bool keyboard, bool processes, string path, bool mWords, bool mApps, string[] words, string[] apps)
        {
            trackKeyboard = keyboard;
            trackProcesses = processes;
            logFile = path;
            moderWords = mWords;
            moderApps = mApps;
            badWords = words;
            badApps = apps;
        }

        public void Start()
        {
            if (trackKeyboard)
            {
                new Thread(KeyboardMonitor).Start();
            }
            if (trackProcesses)
            {
                new Thread(ProcessMonitor).Start();
            }
        }

        public void Stop()
        {
            isRunning = false;
        }

        private void KeyboardMonitor()
        {
            while (isRunning)
            {
                for (int i = 65; i <= 90; i++)
                {
                    bool isPressed = GetAsyncKeyState(i) != 0;
                    bool wasPressed = previousKeyState[i];

                    if (isPressed && !wasPressed)
                    {
                        char c = (char)i;

                        try
                        {
                            File.AppendAllText(logFile, $"{DateTime.Now}: {c}\r\n");
                        }
                        catch { }

                        if (moderWords)
                        {
                            currentWord += c;

                            foreach (string word in badWords)
                            {
                                if (!string.IsNullOrEmpty(word) && currentWord.ToLower().Contains(word.ToLower()))
                                {
                                    try
                                    {
                                        File.AppendAllText("bad_words_report.txt", $"{DateTime.Now}: Слово '{word}'\r\n");
                                    }
                                    catch { }
                                    currentWord = "";
                                    break;
                                }
                            }

                            if (currentWord.Length > 20)
                            {
                                currentWord = currentWord.Substring(5);
                            }
                        }
                    }

                    previousKeyState[i] = isPressed;
                }
                Thread.Sleep(10);
            }
        }

        private void ProcessMonitor()
        {
            string[] lastProcesses = new string[0];

            while (isRunning)
            {
                try
                {
                    Process[] processes = Process.GetProcesses();

                    foreach (Process p in processes)
                    {
                        bool found = false;
                        foreach (string old in lastProcesses)
                        {
                            if (old == p.ProcessName)
                            {
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            try
                            {
                                File.AppendAllText(logFile, $"{DateTime.Now}: ЗАПУЩЕНО {p.ProcessName}.exe\r\n");
                            }
                            catch { }

                            if (moderApps)
                            {
                                foreach (string bad in badApps)
                                {
                                    if (!string.IsNullOrEmpty(bad) && p.ProcessName.ToLower() == bad.ToLower())
                                    {
                                        try
                                        {
                                            File.AppendAllText("bad_apps_report.txt", $"{DateTime.Now}: Закрито {p.ProcessName}.exe\r\n");
                                        }
                                        catch { }

                                        try
                                        {
                                            p.Kill();
                                        }
                                        catch { }
                                    }
                                }
                            }
                        }
                    }

                    lastProcesses = new string[processes.Length];
                    for (int i = 0; i < processes.Length; i++)
                    {
                        lastProcesses[i] = processes[i].ProcessName;
                    }
                }
                catch { }

                Thread.Sleep(2000);
            }
        }
    }
}