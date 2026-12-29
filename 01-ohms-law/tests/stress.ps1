# Stress test for 01-ohms-law (OhmsLaw.ConsoleApp).
# Build first (Build -> Rebuild Solution), then from the cSHARPER folder run:
#   powershell -ExecutionPolicy Bypass -File .\01-ohms-law\tests\stress.ps1
#
# Each case pipes typed answers into the real OhmsLaw.ConsoleApp.exe and checks what it prints.
# The cases describe CORRECT behavior, so any FAIL or HANG is a bug.
# Exit code = number of failing cases (0 = all green).

$exe = Join-Path $PSScriptRoot "..\OhmsLaw.ConsoleApp\bin\Debug\net11.0\OhmsLaw.ConsoleApp.exe"
if (-not (Test-Path $exe)) {
    Write-Host "Can't find $exe" -ForegroundColor Yellow
    Write-Host "Build the solution in Visual Studio first." -ForegroundColor Yellow
    exit 1
}
$exe = (Resolve-Path $exe).Path
Write-Host "Testing: $exe"

$script:passed = 0
$script:failed = 0

function Test-Case {
    param(
        [string]$Name,
        [string[]]$Lines,
        [string]$Expect,          # output must match this regex
        [string]$ExpectNot = ""   # output must NOT match this regex
    )
    $text = ($Lines -join "`r`n") + "`r`n"
    $job = Start-Job -ScriptBlock {
        param($exePath, $inputText)
        # cap the output so a runaway loop can't fill memory
        $inputText | & $exePath 2>&1 | Select-Object -First 300 | Out-String
    } -ArgumentList $exe, $text

    if (-not (Wait-Job $job -Timeout 5)) {
        Stop-Job $job; Remove-Job $job -Force
        Get-Process OhmsLaw.ConsoleApp -ErrorAction SilentlyContinue | Stop-Process -Force
        Write-Host ("HANG  {0}" -f $Name) -ForegroundColor Red
        $script:failed++
        return
    }
    $out = Receive-Job $job; Remove-Job $job
    Get-Process OhmsLaw.ConsoleApp -ErrorAction SilentlyContinue | Stop-Process -Force

    $ok = $out -match $Expect
    if ($ExpectNot -ne "" -and $out -match $ExpectNot) { $ok = $false }

    if ($ok) { Write-Host ("PASS  {0}" -f $Name) -ForegroundColor Green; $script:passed++ }
    else     { Write-Host ("FAIL  {0}" -f $Name) -ForegroundColor Red;   $script:failed++ }
}

Write-Host "`n--- Core behavior ---"
Test-Case "V = I * R"                      @("V","2","3","n")                  "Volts is 6 V"
Test-Case "Lowercase unit"                 @("v","2","3","n")                  "Volts is 6 V"
Test-Case "Divide by zero is skipped"      @("I","12","0","n")                 "Skipping this calculation"
Test-Case "Bad y/n answer re-asked"        @("V","2","3","maybe","n")          "Please answer y or n"
Test-Case "Sheet after 2 calcs"            @("V","2","3","y","R","10","4","n") "Calc 2: R = V / I"
Test-Case "No sheet after 1 calc"          @("V","2","3","n")                  "Volts is 6 V"  "Calculation sheet"
Test-Case "Text instead of a number"       @("V","abc","2","3","n")            "Not a number"

Write-Host "`n--- Issue #6 fixes (CS-004) ---"
Test-Case "Unit '1' is rejected"           @("1","V","2","3","n")              "Invalid choice[\s\S]*Volts is 6 V"
Test-Case "Unit 'V,I' is rejected"         @("V,I","V","2","3","n")            "Invalid choice[\s\S]*Volts is 6 V"
Test-Case "'NaN' is not a number"          @("V","NaN","2","3","n")            "Not a number[\s\S]*Volts is 6 V"
Test-Case "'Infinity' is not a number"     @("V","Infinity","2","3","n")       "Not a number[\s\S]*Volts is 6 V"
Test-Case "Huge result is rejected"        @("I","1","1e-320","n")             "too large"
Test-Case "Input ending early exits"       @("V","2")                          "Input ended"  "(Not a number, try again\.[\s\S]*){3}"
Test-Case "Input ending keeps the sheet"   @("V","2","3","y","V","4","5","y","V") "Input ended[\s\S]*Calc 2: V = I \* R"

Write-Host "`n--- Negative values (CS-004 C5) ---"
Test-Case "Negative R is re-asked"         @("I","12","-4","4","n")            "can't be negative[\s\S]*ampers is :3 A"
Test-Case "Negative V is allowed"          @("I","-12","4","n")                "ampers is :-3 A"
Test-Case "Negative R result is rejected"  @("R","-10","2","n")                "came out negative"

Write-Host ""
$color = if ($script:failed -eq 0) { "Green" } else { "Red" }
Write-Host ("{0} passed, {1} failed" -f $script:passed, $script:failed) -ForegroundColor $color
exit $script:failed
