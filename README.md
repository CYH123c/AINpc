# AI NPC Demo

用 C# / .NET 8 调用 DeepSeek API 的角色对话 Demo，目标是升级为可接入 Unity 的 AI NPC 服务。

## 当前状态

- Console 程序，system prompt 固定角色（当前角色：麻衣，可替换）
- API Key 通过环境变量 `DEEPSEEK_API_KEY` 读取
- `List<object>` 保存短期历史，支持 `reset`
- `async/await` 调用 DeepSeek `chat/completions`
- 尚未拆类、无 Web API、无 SQLite、无 NPC 状态和对话摘要

## Week 1 目标

- 拆出 `LlmClient`、`NpcService`、`NpcState`、`ChatMessage`
- 提供 `POST /api/npc/chat`、`GET /api/npc/state`
- SQLite 保存 NPC 状态、对话记录和摘要
- 只带最近 10 条消息；消息超过 20 条后生成 3–5 条事实摘要
- 加超时、错误处理、日志，并完成 README + 测试记录

## 运行

在 Rider 里直接运行 `AiNpc` 项目。命令行如果找不到 `dotnet`，可用：

```bash
export DEEPSEEK_API_KEY="你的 Key"
~/.dotnet/dotnet run --project src/AiNpc
```
