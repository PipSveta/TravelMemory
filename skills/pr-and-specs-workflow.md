# Skill: Specs, Verification, and Pull Request Workflow

## When to Use
Use this skill before finishing a feature branch or opening a Pull Request.

## Checklist
1. Confirm the relevant spec in specs/ is up to date.
2. Build the solution in Visual Studio 2022 (No issues found).
3. Verify auth, country/city visit dates, and media upload flows with *Playwright MCP*.
4. Check git status to ensure no secrets, bin/, obj/, .vs/, or packages/ are staged.
5. Commit changes on the feature branch and open a Pull Request with a short summary of tests.