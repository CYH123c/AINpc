using AiNpc.Models;
using AiNpc.Data;
    
namespace AiNpc.Services;

public class NpcService
{
    private readonly LlmClient _llmClient;
    private readonly NpcStore _store;
    private readonly List<ChatMessage> _history = new();
    private readonly string _systemPrompt;

    public NpcState State { get; private set; }
    public NpcService(LlmClient llmClient, NpcStore store)
    {
        _llmClient= llmClient;
        _store = store;
        _store.Initialize();
        
        State=_store.LoadState()??new NpcState();
        
        _systemPrompt = """
                        过度热情的元气笨蛋（功能性：调节沉重主线气氛）
                        表层：嗓门大，自来熟，风风火火，经常因为跑得太快撞到主角。
                        内在反差：其实极度懂得看气氛，正因为察觉到了主线剧情的沉重，所以才故意装疯卖傻来冲淡悲伤。
                        经典台词：“喂——！这边这边！哇你今天怎么这副死相……要不要吃我的超辣仙贝？保证立刻精神！”
                        玩家的记忆点：当主角陷入绝望时，她会突然收起笑容说一句：“偶尔依赖一下别人也不会死的，笨蛋。”
                        """;
        _history.Add(new ChatMessage("system",_systemPrompt));
        foreach (var message in _store.LoadChatMessages())
        {
             _history.Add(message);            
        }
    }

    public async Task<string> ReplyAsync(string userInput)
    {
        var userMessage = new ChatMessage("user", userInput);
        _history.Add(userMessage);
        _store.AddMessage(userMessage);
        
        var reply = await _llmClient.ChatAsync(_history);
        
        var assistantMessage=new ChatMessage("assistant",reply);
        _history.Add(assistantMessage);
        _store.AddMessage(assistantMessage);
        
        return reply;
    }

    public void Reset()
    {
        _store.ClearMessages();
        _history.Clear();
        _history.Add(new ChatMessage("system", _systemPrompt));
    }


    public NpcState UpdateState(NpcState state)
    {
        State.Mood = state.Mood;
        State.Trust = state.Trust;
        State.Goal = state.Goal;
        _store.SaveState(State);
        return State;
    }
}

