using System;
using System.IO;

namespace Clarity
{
    internal sealed class Preferences
    {
        internal bool Developer;
        internal bool Badge;
        internal bool Verbose;

        internal static Preferences Load(string path)
        {
            var settings = new Preferences();
            if (!File.Exists(path)) return settings;
            foreach (string line in File.ReadAllLines(path))
            {
                int split = line.IndexOf('=');
                if (split < 0) continue;
                bool.TryParse(line.Substring(split + 1).Trim(), out bool value);
                switch (line.Substring(0, split).Trim())
                {
                    case "Developer": settings.Developer = value; break;
                    case "Badge": settings.Badge = value; break;
                    case "Verbose": settings.Verbose = value; break;
                }
            }
            return settings;
        }

        internal void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            try
            {
                File.WriteAllLines(temp, new[] { "Developer=" + Developer, "Badge=" + Badge, "Verbose=" + Verbose });
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }
    }

    // Saved intent survives failures. Only a deliberate retry clears the session fault.
    internal sealed class Module
    {
        private readonly string name;
        private readonly Action cleanup;
        private readonly Action<string> log;
        internal bool Failed { get; private set; }

        internal Module(string name, Action cleanup, Action<string> log)
        {
            this.name = name;
            this.cleanup = cleanup;
            this.log = log;
        }

        internal void Run(Action action)
        {
            if (Failed) return;
            try { action(); }
            catch (Exception error)
            {
                Failed = true;
                string message = "[Clarity] " + name + " paused: " + error;
                try { cleanup(); }
                catch (Exception secondary) { message += " Cleanup failed: " + secondary; }
                log(message);
            }
        }

        internal void Retry(Action action)
        {
            Failed = false;
            Run(() => { cleanup(); action(); });
        }
    }
}
