$ErrorActionPreference = "Continue"
dotnet build TeamTaskManager.API -v n --nologo > build_full.log 2>&1
$errors = Get-Content build_full.log | Select-String "error CS"
foreach ($err in $errors) {
    if ($err -match "(.+)\((\d+),(\d+)\): error (CS\d+): (.+)") {
        Write-Output "File: $($Matches[1]) | Error: $($Matches[4]) | Message: $($Matches[5])"
    } else {
        Write-Output "Raw: $err"
    }
}
