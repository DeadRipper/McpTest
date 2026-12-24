# McpTest — MCP server in C#

[![CI](https://github.com/DeadRipper/McpTest/actions/workflows/ci.yml/badge.svg)](https://github.com/DeadRipper/McpTest/actions/workflows/ci.yml)

A small [Model Context Protocol](https://modelcontextprotocol.io/) server built with the official
[MCP C# SDK](https://csharp.sdk.modelcontextprotocol.io/). It is my C# version of the document-server
exercise from the Anthropic Academy course "Introduction to Model Context Protocol".

## Tools
| Tool | What it does |
|---|---|
| `get_all_documents` | Returns all in-memory documents |
| `read_document` | Returns the content of one document by name |
| `edit_document` | Replaces the content of a document |
| `get_random_number` | Random number in `[min, max)` |
| `get_random_text` | Sample text tool |

Transport: **stdio** (logs go to stderr, stdout is reserved for protocol messages).

## Run
```bash
dotnet run --project .
```

Inspect the tools:

```bash
npx @modelcontextprotocol/inspector dotnet run --project .
```

## Use from VS Code / Visual Studio
```json
{
  "servers": {
    "McpTest": {
      "type": "stdio",
      "command": "dotnet",
      "args": ["run", "--project", "<path>"]
    }
  }
}
```

## Stack
.NET 11, ModelContextProtocol SDK, Microsoft.Extensions.Hosting (DI, logging)

## License
MIT — see [LICENSE](LICENSE).
