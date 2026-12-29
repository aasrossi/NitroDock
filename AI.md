## AI & Development Process Disclaimer

**NitroDock itself contains no AI.** It is a standalone Windows desktop launcher built in C# (.NET 10 and SkiaSharp) with no AI models, cloud services, or telemetry.

AI coding tools were used during development strictly as supervised implementation assistants — **not** as an autonomous code generator. Every part of NitroDock was architected, directed, and reviewed by the project author under a strict engineering workflow:

- **Human-led architecture and scope:** All design decisions, feature specs, UI layouts, and technical boundaries were defined by the author and broken into small, focused work chunks.

- **Agent Rules & Rules Gate MCP:** Development was governed by a custom rules-enforcement MCP server (`vseAgentRules`). Before touching any file, the assistant was required to load the active ruleset, present a written plan and readback, and stop until the author granted explicit approval for that specific chunk.

- **Verification before acceptance:** Every change required clean Debug and Release builds (0 warnings, 0 errors), readbacks of edited files, automated test verification (322 passing tests in `NitroDock.Tests`), and hands-on testing by the author before moving forward.
