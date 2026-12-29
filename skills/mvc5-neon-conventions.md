# Skill: MVC 5 and Neon Conventions

## When to Use
Use this skill when designing models, database access, migrations, or MCP queries for *TravelMemory*.

## Rules
- Target *ASP.NET Framework 4.8 MVC 5* (do not migrate to .NET Core).
- Keep all UI labels, buttons, headers, and validation messages in *English*.
- Keep a *light/white background theme*.
- Store metadata in *Neon (PostgreSQL)*; store media files outside the database (filesystem or object storage) and save references in Neon.
- Verify package APIs with *Context7* before coding.
- Inspect/apply schema changes via *Neon MCP* and keep secrets/connection strings out of Git.