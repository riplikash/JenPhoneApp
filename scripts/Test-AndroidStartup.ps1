# Test an already installed build. Starts the app from a stopped state.
param(
    [Parameter(Mandatory)][string] $Serial,
    [string] $Adb = "adb"
)
$ErrorActionPreference = "Stop"
$package = "com.riplikash.jenphoneapp"
function Invoke-DeviceShell {
    $output = & $Adb -s $Serial shell @args
    if ($LASTEXITCODE -ne 0) { throw "ADB command failed on $Serial" }
    return $output
}

function Wait-ForVisibleText([string[]] $Labels) {
    $deadline = (Get-Date).AddSeconds(25)
    $path = "/data/local/tmp/jen-smoke-$PID.xml"
    do {
        try {
            $result = Invoke-DeviceShell uiautomator dump $path
            # The accessibility root can disappear briefly during a screen transition.
            if ("$result" -notmatch "dumped to:") {
                Start-Sleep -Milliseconds 500
                continue
            }
            [xml] $tree = (Invoke-DeviceShell cat $path) -join ""
        }
        finally {
            Invoke-DeviceShell rm -f $path | Out-Null
        }
        $nodes = $tree.SelectNodes("//node[@package='$package']")
        if (!($Labels | Where-Object { !($nodes.text -match ("^(?:✦\s*)?" + [regex]::Escape($_) + "(?:\s|$)")) })) {
            return $nodes
        }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $deadline)
    throw "Missing visible app content on $Serial. Expected $($Labels -join ', ')."
}

$activity = Invoke-DeviceShell cmd package resolve-activity --brief $package | Select-Object -Last 1
if ($activity -notlike "$package/*") { throw "Launcher not found on $Serial" }
Invoke-DeviceShell am start -W -S -n $activity | Out-Null
$hall = Wait-ForVisibleText @("Entry Hall", "The Changing Room", "The Study", "Magical Workshop")
Write-Output "Entry Hall rendered."
$door = $hall | Where-Object text -match "^Magical Workshop(?:\s|$)" | Select-Object -First 1
if ($door.bounds -notmatch '^\[(\d+),(\d+)\]\[(\d+),(\d+)\]$') { throw "No Workshop button bounds" }
$x = [int](([int]$Matches[1] + [int]$Matches[3]) / 2)
$y = [int](([int]$Matches[2] + [int]$Matches[4]) / 2)
Invoke-DeviceShell input tap $x $y | Out-Null
Start-Sleep -Seconds 3
Wait-ForVisibleText @("Magical Workshop", "Workshop tools", "Tarot") | Out-Null
Write-Output "Workshop dashboard rendered."
