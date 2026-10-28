param(
    [switch]$Apply
)

$ErrorActionPreference = 'Stop'
$repository = 'playgwurl/softwareprojekt'
$ticketDirectory = Split-Path -Parent $MyInvocation.MyCommand.Path
$tickets = @(Get-ChildItem -LiteralPath $ticketDirectory -File |
    Where-Object Name -Match '^Ticket\d{2}_.+\.md$' |
    Sort-Object Name)

if ($tickets.Count -eq 0) {
    throw 'No ticket Markdown files were found.'
}

$planned = foreach ($ticket in $tickets) {
    $content = Get-Content -LiteralPath $ticket.FullName -Raw -Encoding UTF8
    $heading = [regex]::Match($content, '(?m)^# Titel\s*\r?\n([^\r\n]+)')
    if (-not $heading.Success) {
        throw "Missing title in $($ticket.Name)"
    }

    $ticketId = [regex]::Match($ticket.Name, '^Ticket\d{2}').Value
    [pscustomobject]@{
        File  = $ticket.FullName
        Title = "$ticketId - $($heading.Groups[1].Value.Trim())"
    }
}

if (-not $Apply) {
    Write-Output "Preview: $($planned.Count) issues for $repository"
    $planned | ForEach-Object { Write-Output $_.Title }
    Write-Output 'No GitHub issues were created. Run this script with -Apply after gh auth login.'
    return
}

$existingJson = & gh issue list --repo $repository --state all --limit 1000 --json title,url
if ($LASTEXITCODE -ne 0) {
    throw 'Could not read existing GitHub issues. Check gh auth status and repository access.'
}

$existingTitles = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($issue in ($existingJson | ConvertFrom-Json)) {
    [void]$existingTitles.Add($issue.title)
}

foreach ($item in $planned) {
    if ($existingTitles.Contains($item.Title)) {
        Write-Output "SKIP: $($item.Title) already exists"
        continue
    }

    # Pass the Markdown file as a CLI argument to preserve its formatting.
    $url = & gh issue create --repo $repository --title $item.Title --body-file $item.File
    if ($LASTEXITCODE -ne 0) {
        throw "Issue creation failed for $($item.Title). Check GitHub before rerunning."
    }
    [void]$existingTitles.Add($item.Title)
    Write-Output "CREATED: $url"
}
