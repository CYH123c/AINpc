# AI NPC Demo

用 C# / .NET 8 调用 DeepSeek API 的角色对话 Demo，目标是升级为可接入 Unity 的 AI NPC 服务。

## 当前状态（D2）

- `AiNpc`：控制台测试客户端
- `AiNpc.Api`：ASP.NET Core Web API 骨架
- 已拆分 `LlmClient`、`NpcService`、`NpcState`、`ChatMessage`
- `ChatMessage` 使用强类型模型，`[JsonPropertyName]` 对齐 DeepSeek JSON 字段
- `LlmClient` 处理超时、HTTP/解析异常，并在失败时返回兜底回复
- 当前 API 仅提供 `GET /api/health` 和 Swagger 页面
- 尚未接入 `/api/npc/chat`、`/api/npc/state`、SQLite 和对话摘要

## 运行

控制台：

```bash
export DEEPSEEK_API_KEY="你的 Key"
~/.dotnet/dotnet run --project src/AiNpc
```

API：

```bash
~/.dotnet/dotnet run --project src/AiNpc.Api
```

- Health: `http://localhost:5248/api/health`
- Swagger: `http://localhost:5248/swagger`

## Week 1 目标

- D2 已完成：拆类 + Web API 骨架 + `/api/health`
- D3：提供 `POST /api/npc/chat`、`GET /api/npc/state`
- D4：SQLite 保存 NPC 状态、对话记录
- D5：最近 10 条消息 + 对话摘要
