# AI NPC Demo

用 C# / .NET 8 调用 DeepSeek API 的角色对话 Demo，目标是升级为可接入 Unity 的 AI NPC 服务。

## 当前状态（D4）

- `AiNpc`：控制台测试客户端
- `AiNpc.Api`：ASP.NET Core Web API
- 已拆分 `LlmClient`、`NpcService`、`NpcState`、`ChatMessage`
- `ChatMessage` 使用强类型模型，`[JsonPropertyName]` 对齐 DeepSeek JSON 字段
- `LlmClient` 处理超时、HTTP/解析异常，并在失败时返回兜底回复
- API 提供：
  - `GET /api/health`
  - `POST /api/npc/chat`
  - `GET /api/npc/state`
  - `PUT /api/npc/state`（测试用状态更新）
- SQLite 持久化 NPC 状态和对话历史，API 重启后可以恢复
- 当前仍是单 NPC、单会话、完整历史；尚未做摘要和多用户隔离
- `NpcState` 目前还没有注入提示词，状态变化暂不影响回复风格

## 数据库

API 启动时会在运行工作目录自动创建 `npc.db`（已通过 `.gitignore` 排除）。

- `npc_state`：保存唯一的 NPC 状态
- `chat_messages`：保存 user/assistant 消息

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

macOS 的 AirPlay 可能占用 5000，建议使用 5248。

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

更新状态（D4 测试用）：

```json
PUT /api/npc/state
{
  "mood": "警惕",
  "trust": 3,
  "goal": "巡夜"
}
```

## Week 1 目标

- D2 已完成：拆类 + Web API 骨架 + `/api/health`
- D3 已完成：`POST /api/npc/chat`、`GET /api/npc/state`、同一进程内会话记忆
- D4 已完成：SQLite 保存 NPC 状态、对话记录，重启后恢复
- D5：最近 10 条消息 + 对话摘要
