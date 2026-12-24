# Baseline

日期：2026-12-24
项目：AINpcDemo
目标框架：net8.0
当前形态：Console

## 已具备

- API Key 从环境变量读取，没有硬编码
- system prompt 角色设定
- `List<object>` 保存对话历史，支持 `reset`
- `async/await` 调用 DeepSeek API
- 可正常运行并打印角色回复

## 主要缺口

- 所有代码在 `Program.cs`，没有拆类
- `List<object>` + 匿名对象，后续存库/摘要/工具调用不方便
- 没有请求超时、HTTP 错误处理、JSON 解析失败处理
- 没有日志
- 没有对外 HTTP API，只有调用 DeepSeek
- 没有 SQLite、NPC 状态、对话持久化
- 没有对话摘要，历史会无限增长
- 没有 README 测试记录

## Week 1 验收目标

- 代码库无 API Key
- 10 条消息对话不崩
- 状态修改后重启 API 能恢复
- 5 个早期事实至少答对 4 个
- API 超时/报错时返回安全回复并记录日志
