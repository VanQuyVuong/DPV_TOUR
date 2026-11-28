# AI Task Prompt

You are acting as: [role].  
Task ID: [ID].  
Goal: [outcome].

Before editing:
1. Read root `AGENTS.md` and `PROJECT_STATUS.md`.
2. Read this task and the required documents listed below.
3. Summarize understanding, dependencies, risks and missing requirements.

Required documents: [exact paths]  
Allowed paths: [exact paths]  
Prohibited paths/actions: [exact paths/actions]  
Business rules/permissions/states: [approved references]  
Acceptance criteria: [measurable list]  
Tests/evidence: [commands and expected evidence]

Do not invent missing rules or mark unrun tests as passed. If a conflict or unsafe action appears, stop and ask for human decision. Finish with the required report format in `AGENTS.md`.
