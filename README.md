# AI NPC Demo

用 C# / .NET 8 调用 DeepSeek API 的角色对话 Demo，目标是升级为可接入 Unity 的 AI NPC 服务。

## 当前状态（D3）

- `AiNpc`：控制台测试客户端
- `AiNpc.Api`：ASP.NET Core Web API
- 已拆分 `LlmClient`、`NpcService`、`NpcState`、`ChatMessage`
- `ChatMessage` 使用强类型模型，`[JsonPropertyName]` 对齐 DeepSeek JSON 字段
- `LlmClient` 处理超时、HTTP/解析异常，并在失败时返回兜底回复
- API 已提供：
  - `GET /api/health`
  - `POST /api/npc/chat`
  - `GET /api/npc/state`
- `/api/npc/chat` 通过共享的 `NpcService` 保存会话历史，当前记忆仅在 API 进程内有效
- 尚未接入 SQLite 和对话摘要

## 运行

API 项目需要单独配置环境变量 `DEEPSEEK_API_KEY`；控制台的运行配置不会自动共享。

控制台：

```bash
export DEEPSEEK_API_KEY="你的 Key"
~/.dotnet/dotnet run --project src/AiNpc
```

API：

```bash
~/.dotnet/dotnet run --project src/AiNpc.Api
```

默认使用 `launchSettings.json`：

- Health: `http://localhost:5248/api/health`
- Chat: `POST http://localhost:5248/api/npc/chat`
- State: `GET http://localhost:5248/api/npc/state`
- Swagger: `http://localhost:5248/swagger`

如果 Rider 使用 `.NET Project` 运行配置，默认可能运行在 `http://localhost:5000` 且环境为 Production；可通过环境变量对齐：

```text
ASPNETCORE_URLS=http://localhost:5248
ASPNETCORE_ENVIRONMENT=Development
```

## 请求示例

```json
POST /api/npc/chat
{
  "message": "你好，麻衣"
}
```

返回：

```json
{
  "reply": "...",
  "state": {
    "mood": "元气",
    "trust": 0,
    "goal": "和玩家聊天"
  }
}
```

## Week 1 目标

- D2 已完成：拆类 + Web API 骨架 + `/api/health`
- D3 已完成：`POST /api/npc/chat`、`GET /api/npc/state`、同一进程内会话记忆
- D4：SQLite 保存 NPC 状态、对话记录
- D5：最近 10 条消息 + 对话摘要
