# Run in a fresh PowerShell 7 session. No game installation or save is used.
$ErrorActionPreference = 'Stop'
$source = Get-Content (Join-Path $PSScriptRoot Foundation.cs) -Raw
Add-Type -TypeDefinition ($source + @"
public static class FoundationChecks
{
    static void Check(bool result, string name)
    {
        if (!result) throw new Exception(name);
        Console.WriteLine("PASS " + name);
    }

    public static void Run(string path)
    {
        var p = Clarity.Preferences.Load(path);
        Check(!p.Developer && !p.Badge && !p.Verbose, "missing settings");
        p.Developer = p.Badge = p.Verbose = true;
        p.Save(path);
        p = Clarity.Preferences.Load(path);
        Check(p.Developer && p.Badge && p.Verbose, "first save and restart");
        p.Developer = false;
        p.Save(path);
        p = Clarity.Preferences.Load(path);
        Check(!p.Developer && p.Badge && p.Verbose, "developer mode stays off across restart");
        File.WriteAllText(path, "Developer=invalid\nBadge=True\nVerbose=?\nother");
        p = Clarity.Preferences.Load(path);
        Check(!p.Developer && p.Badge && !p.Verbose, "malformed settings");
        p.Verbose = true;
        p.Save(path);
        p = Clarity.Preferences.Load(path);
        Check(!p.Developer && p.Badge && p.Verbose, "disabled diagnostics remembered");
        Directory.CreateDirectory(path + ".tmp");
        bool failed = false;
        try { p.Developer = true; p.Save(path); }
        catch (UnauthorizedAccessException) { failed = true; }
        Check(failed && !Clarity.Preferences.Load(path).Developer, "failed write preserves file");
        Directory.Delete(path + ".tmp");
        p.Save(path);
        Check(Clarity.Preferences.Load(path).Developer, "next save succeeds");

        int runs = 0, errors = 0, cleanups = 0;
        var module = new Clarity.Module("badge", () => cleanups++, e => {
            Check(e.Contains("boom") && e.Contains("badge"), "error includes module and cause");
            errors++;
        });
        Action fault = () => { runs++; throw new Exception("boom"); };
        for (int i = 0; i < 1000; i++) module.Run(fault);
        Check(module.Failed && runs == 1 && errors == 1 && cleanups == 1, "pause after first failure");
        var other = new Clarity.Module("other", () => {}, e => { throw new Exception(e); });
        bool available = false;
        other.Run(() => available = true);
        Check(available && !other.Failed && module.Failed, "unaffected module stays available");
        module.Retry(fault);
        Check(module.Failed && errors == 2 && runs == 2, "one error per retry");
        module.Retry(() => runs++);
        Check(!module.Failed && runs == 3, "manual recovery");
        module.Run(fault);
        var restarted = new Clarity.Module("badge", () => {}, e => { throw new Exception(e); });
        restarted.Run(() => runs++);
        Check(module.Failed && !restarted.Failed && runs == 5, "fault is scoped to one session");
    }
}
"@)
$directory = New-Item -ItemType Directory -Path (Join-Path $PSScriptRoot "obj/check-$([Guid]::NewGuid())") -Force
try { [FoundationChecks]::Run((Join-Path $directory.FullName 'settings.ini')) }
finally { Remove-Item -LiteralPath $directory.FullName -Recurse -Force }
