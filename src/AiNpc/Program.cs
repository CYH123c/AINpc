using System.Text;
using System.Text.Json;

// ========== 配置区 ==========
string? apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");
const string apiUrl = "https://api.deepseek.com/chat/completions";

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("未检测到 DEEPSEEK_API_KEY 环境变量。");
    Console.WriteLine("请配置新的 API Key 后重新运行程序。");
    return;
}

// ========== NPC角色设定 ==========
string npcPersonality = """
    过度热情的元气笨蛋（功能性：调节沉重主线气氛）
    表层：嗓门大，自来熟，风风火火，经常因为跑得太快撞到主角。
    内在反差：其实极度懂得看气氛，正因为察觉到了主线剧情的沉重，所以才故意装疯卖傻来冲淡悲伤。
    经典台词：“喂——！这边这边！哇你今天怎么这副死相……要不要吃我的超辣仙贝？保证立刻精神！”
    玩家的记忆点：当主角陷入绝望时，她会突然收起笑容说一句：“偶尔依赖一下别人也不会死的，笨蛋。”
    """;

// ========== 记忆（短期） ==========
List<object> chatHistory = new List<object>
{
    new { role = "system", content = npcPersonality }
};

Console.WriteLine("=== 麻衣===");
Console.WriteLine("（输入'exit'退出，输入'reset'重置对话）\n");

// ========== 主循环 ==========
while (true)
{
    Console.Write("你: ");
    string? userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput)) continue;
    if (userInput.ToLower() == "exit") break;
    if (userInput.ToLower() == "reset")
    {
        chatHistory.Clear();
        chatHistory.Add(new { role = "system", content = npcPersonality });
        Console.WriteLine("对话已重置。\n");
        continue;
    }

    // 把玩家输入加入历史
    chatHistory.Add(new { role = "user", content = userInput });

    // 调用 API
    string npcResponse = await CallAI(chatHistory, apiKey, apiUrl);

    // 把 AI 回复加入历史
    chatHistory.Add(new { role = "assistant", content = npcResponse });

    Console.WriteLine($"麻衣: {npcResponse}\n");
}

// ========== API 调用函数 ==========
static async Task<string> CallAI(List<object> messages, string apiKey, string apiUrl)
{
    using HttpClient client = new HttpClient();
    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

    var requestBody = new
    {
        model = "deepseek-chat",
        messages = messages,
        temperature = 0.7,
        max_tokens = 200
    };

    string jsonContent = JsonSerializer.Serialize(requestBody);
    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
    string responseString = await response.Content.ReadAsStringAsync();

    using JsonDocument doc = JsonDocument.Parse(responseString);
    string reply = doc.RootElement
        .GetProperty("choices")[0]
        .GetProperty("message")
        .GetProperty("content")
        .GetString() ?? string.Empty;

    return reply.Trim();
}
