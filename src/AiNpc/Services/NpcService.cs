using AiNpc.Models;
    
namespace AiNpc.Services;

public class NpcService
{
    private readonly LlmClient _llmClient;
    private readonly List<ChatMessage> _history = new();
    private readonly string _systemPrompt;

    public NpcState State { get; } = new();

    public NpcService(LlmClient llmClient)
    {
        _llmClient= llmClient;
        
        _systemPrompt = """
                        过度热情的元气笨蛋（功能性：调节沉重主线气氛）
                        表层：嗓门大，自来熟，风风火火，经常因为跑得太快撞到主角。
                        内在反差：其实极度懂得看气氛，正因为察觉到了主线剧情的沉重，所以才故意装疯卖傻来冲淡悲伤。
                        经典台词：“喂——！这边这边！哇你今天怎么这副死相……要不要吃我的超辣仙贝？保证立刻精神！”
                        玩家的记忆点：当主角陷入绝望时，她会突然收起笑容说一句：“偶尔依赖一下别人也不会死的，笨蛋。”
                        """;
        Reset();
    }

    public async Task<string> ReplyAsync(string userInput)
    {
        _history.Add(new ChatMessage("user", userInput));

        var reply = await _llmClient.ChatAsync(_history);

        _history.Add(new ChatMessage("assistant", reply));
        return reply;
    }

    public void Reset()
    {
        _history.Clear();
        _history.Add(new ChatMessage("system", _systemPrompt));
    }
    
}

