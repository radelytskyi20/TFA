---
name: commit-message
description: Draft a short English Git commit message from the changes currently staged in the repository. Use when the user asks for a commit message or subject line.
---

# Draft a commit message

1. Inspect the staged files with `git diff --cached --name-status` and read the actual changes with `git diff --cached`. Use the staged diff as the source of truth. Ignore unstaged and untracked changes. If nothing is staged, say so and stop.
2. Choose the prefix that matches the main purpose of the staged changes:
   - `feat:` for new functionality.
   - `refactor:` for changes to internal structure that preserve behavior.
   - `fix:` for corrections to existing behavior.
   Classify by what the patch does. A new file can be part of a refactor or a fix.
3. Return only the commit message as one plain-text line. Use a single short sentence in English with a lowercase first letter after the prefix and space. Describe the main change in concrete terms.

Examples:

- `feat: add a session status indicator.`
- `refactor: extract authentication into a dedicated hook.`
- `fix: prevent sign-in actions from appearing during loading.`

Draft the message without staging files or creating a commit.
