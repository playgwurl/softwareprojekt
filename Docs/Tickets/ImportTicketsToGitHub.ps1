param(
    [switch]$Apply,
    [switch]$Update
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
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
        Id      = $ticketId
        File    = $ticket.FullName
        Title   = "$ticketId - $($heading.Groups[1].Value.Trim())"
        Content = $content
    }
}

if (-not $Apply -and -not $Update) {
    Write-Output "Preview: $($planned.Count) issues for $repository"
    $planned | ForEach-Object { Write-Output $_.Title }
    Write-Output 'No GitHub issues were created. Run this script with -Apply after gh auth login.'
    return
}

$existingJson = & gh issue list --repo $repository --state all --limit 1000 --json number,title,body,url
if ($LASTEXITCODE -ne 0) {
    throw 'Could not read existing GitHub issues. Check gh auth status and repository access.'
}

$existingIssues = ConvertFrom-Json -InputObject ($existingJson -join "`n")

if ($Update) {
    $issuesByTicketId = @{}
    foreach ($issue in $existingIssues) {
        $match = [regex]::Match($issue.title, '^(Ticket\d{2})\s+-\s+')
        if (-not $match.Success) { continue }
        $id = $match.Groups[1].Value
        if ($issuesByTicketId.ContainsKey($id)) {
            throw "Multiple GitHub issues match $id. Resolve the duplicate before updating."
        }
        $issuesByTicketId[$id] = $issue
    }

    foreach ($item in $planned) {
        if (-not $issuesByTicketId.ContainsKey($item.Id)) {
            Write-Output "MISSING: $($item.Id) has no existing GitHub issue; update mode does not create issues"
            continue
        }

        $issue = $issuesByTicketId[$item.Id]
        $localBody = ($item.Content -replace "`r`n", "`n").TrimEnd()
        $remoteBody = ([string]$issue.body -replace "`r`n", "`n").TrimEnd()
        $titleChanged = $issue.title -cne $item.Title
        $bodyChanged = $remoteBody -cne $localBody
        if (-not $titleChanged -and -not $bodyChanged) {
            Write-Output "SKIP: $($item.Id) is already up to date"
            continue
        }

        if (-not $Apply) {
            $changedParts = @()
            if ($titleChanged) { $changedParts += 'title' }
            if ($bodyChanged) { $changedParts += 'body' }
            Write-Output "WOULD UPDATE: $($item.Id) ($($issue.url)) - $($changedParts -join ', ') differs"
            continue
        }

        & gh issue edit $issue.number --repo $repository --title $item.Title --body-file $item.File | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw "Issue update failed for $($item.Id) ($($issue.url))."
        }
        Write-Output "UPDATED: $($item.Id) ($($issue.url))"
    }

    if (-not $Apply) {
        Write-Output 'Preview only. Run with -Update -Apply to update existing GitHub issues.'
    }
    return
}

$existingTitles = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($issue in $existingIssues) {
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
