#
#   **ILSPY is REQUIRED for decompiling assemblies** run this command in PowerShell BEFORE anything: 
#   `dotnet tool install --global ilspycmd`
#   BEFORE RUNNING THIS SCRIPT, YOU HAVE TO SET YOUR PATHS
#   to run this script run .\example_decompiler.ps1 in powershell
#

$game = "YOUR_LOCAL_GAME_PATH"

ilspycmd -p `
  -o "YOURPROJECTPATH\PH-Reference\Decompiled" `
  "$game\ProjectHospital_Data\Managed\Assembly-CSharp.dll"