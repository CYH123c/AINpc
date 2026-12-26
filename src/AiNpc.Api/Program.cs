using AiNpc.Api;
using AiNpc.Services;
using AiNpc.Data;
using AiNpc.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string? apiKey = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.Error.WriteLine("未检测到 DEEPSEEK_API_KEY 环境变量，API 无法启动 NPC 对话。");
    return;
}

var llmClient = new LlmClient(apiKey);
var store = new NpcStore();
var npcService = new NpcService(llmClient, store);

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/npc/chat", async (ChatRequest request) =>
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return Results.BadRequest(new { error = "message 不能为空" });
        }   
        
        var reply=await npcService.ReplyAsync(request.Message);
        
        return Results.Ok(
            new
            {
                reply,
                state = npcService.State
            });
    });

app.MapGet("/api/npc/state", () => Results.Ok(npcService.State));

app.MapPut("/api/npc/state", (NpcState state) =>
{
    var updated = npcService.UpdateState(state);
    return Results.Ok(updated);
});

app.Run();
