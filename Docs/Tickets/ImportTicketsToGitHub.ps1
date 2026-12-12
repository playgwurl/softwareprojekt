param(
    [switch]$Apply,
    [switch]$Update,
    [string]$ProjectUrl
)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
$repository = 'playgwurl/softwareprojekt'
$project = $null
if ($ProjectUrl) {
    $project = [regex]::Match($ProjectUrl, '^https://github\.com/(?:users|orgs)/(?<owner>[a-zA-Z0-9-]+)/projects/(?<number>[1-9]\d*)(?:[/?#].*)?$')
    if (-not $project.Success) {
        throw 'Pass a GitHub Projects board URL with -ProjectUrl.'
    }
}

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

$duplicateTickets = @($planned | Group-Object Id | Where-Object Count -GT 1)
if ($duplicateTickets.Count -gt 0) {
    throw "Multiple Markdown files match ticket IDs: $($duplicateTickets.Name -join ', ')."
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

$issuesByTicketId = @{}
foreach ($issue in $existingIssues) {
    $match = [regex]::Match($issue.title, '^(Ticket\d{2})\s+-\s+')
    if (-not $match.Success) { continue }
    $id = $match.Groups[1].Value
    if ($issuesByTicketId.ContainsKey($id)) {
        throw "Multiple GitHub issues match $id. Resolve the duplicate before importing."
    }
    $issuesByTicketId[$id] = $issue
}

$projectArgs = @()
if ($project) {
    $projectArgs = @($project.Groups['number'].Value, '--owner', $project.Groups['owner'].Value)
    if ($Apply -and ($planned | Where-Object { -not $issuesByTicketId.ContainsKey($_.Id) })) {
        & gh project view @projectArgs | Out-Null
        if ($LASTEXITCODE -ne 0) {
            throw 'Cannot access the GitHub project. Check the URL and authorize project access with gh auth refresh -s project.'
        }
    }
}

foreach ($item in $planned) {
    if (-not $issuesByTicketId.ContainsKey($item.Id)) {
        if (-not $Apply) {
            if ($project) {
                Write-Output "WOULD CREATE: $($item.Title) and add it to $ProjectUrl"
            } else {
                Write-Output "WOULD CREATE: $($item.Title)"
            }
            continue
        }

        $url = & gh issue create --repo $repository --title $item.Title --body-file $item.File
        if ($LASTEXITCODE -ne 0) {
            throw "Issue creation failed for $($item.Title). Check GitHub before rerunning."
        }
        Write-Output "CREATED: $url"

        if ($project) {
            & gh project item-add @projectArgs --url $url | Out-Null
            if ($LASTEXITCODE -ne 0) {
                throw "Issue $url was created, but could not be added to $ProjectUrl. To retry the board assignment, run: gh project item-add $($projectArgs -join ' ') --url $url"
            }
            Write-Output "ADDED TO PROJECT: $url"
        }
        continue
    }

    if (-not $Update) {
        Write-Output "SKIP: $($item.Id) already has an issue"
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
    Write-Output 'Preview only. Repeat with -Apply to update existing issues and create missing ones.'
}
