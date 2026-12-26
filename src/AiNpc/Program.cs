using AiNpc.Services;
using AiNpc.Data;

string? apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("未检测到 DEEPSEEK_API_KEY 环境变量。");
    Console.WriteLine("请配置新的 API Key 后重新运行程序。");
    return;
}

var llmClient = new LlmClient(apiKey);
var store = new NpcStore();
var npcService=new NpcService(llmClient,store);

Console.WriteLine("=== 麻衣 ===");
Console.WriteLine("（输入'exit'退出，输入'reset'重置对话）\n");

while (true)
{
    Console.Write("你: ");
    string? userInput = Console.ReadLine();
    
    if(string.IsNullOrWhiteSpace(userInput)) continue;
    if(userInput.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;

    if (userInput.Equals("reset", StringComparison.OrdinalIgnoreCase))
    {
        npcService.Reset();
        Console.WriteLine("对话已重置。\n");
        continue;
    }

    var reply = await npcService.ReplyAsync(userInput);
    Console.WriteLine($"麻衣: {reply}\n");
}