## Agent skills

### Issue tracker

Issues live in GitHub Issues on bennedettto/LighthouseKeeper (via `gh`). See `docs/agents/issue-tracker.md`.

### Triage labels

Default vocabulary: needs-triage, needs-info, ready-for-agent, ready-for-human, wontfix. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` + `docs/adr/` at the repo root. See `docs/agents/domain.md`.

## Source code

There are primary locations for source code:
- /Assets/bennedetto/utils - this is my library of scripts, that is used by other projects as well. Read the README.md in that folder before altering it. 
- /Assets/Scripts - local scripts for this project. 
- /Assets/Plugins/... - Unity plugins
- /Assets/... - If assets are strictly belonging to, say shaders, they are in /Assets/Graphics/Shaders, and so on.

## Request User Sounds

When done with the user's request, if your work took more than 60 seconds, play `.claude/done-fanfare.mp3`. 
On Windows: `Add-Type -AssemblyName PresentationCore; $p = New-Object System.Windows.Media.MediaPlayer; $p.Open([uri]'<absolute path>'); Start-Sleep -Milliseconds 100; $p.Play(); Start-Sleep 3; $p.Close()`. 