param(
	[Parameter(Mandatory = $true)]
	[string]$MigrationName
)

Write-Host "Creating EF Migration: $MigrationName" -ForegroundColor Cyan

dotnet ef migrations add $MigrationName

if ($LASTEXITCODE -ne 0) {
	Write-Host "Migration creation failed." -ForegroundColor Red
	exit 1
}

Write-Host "Migration created successfully." -ForegroundColor Green

Write-Host "Genarating SQL changes...." -ForegroundColor Cyan

$sql = dotnet ef migrations script

if ($LASTEXITCODE -ne 0) {
	Write-Host "Unable to generate SQL script"
	exit 1
}

Write-Host "SQL changes:" -ForegroundColor Yellow
$sql | ForEach-Object { Write-Host $_ }

$apply = Read-Host "Apply Migration (Y/N)"

if ($apply -eq "Y") {
	dotnet ef database update
	
	if ($LASTEXITCODE -ne 0) {
		Write-Host "Database Update failed" -ForegroundColor Red
		exit 1
	}
	
	Write-Host "Database Updated successfully" -ForegroundColor Green
}
