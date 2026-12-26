using AiNpc.Models;
using Microsoft.Data.Sqlite;

namespace AiNpc.Data;

public class NpcStore
{
    private readonly string _connectionString;
    public NpcStore(string connectionString="Data Source=npc.db")
    {
        _connectionString = connectionString;
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var command = connection.CreateCommand();
        command.CommandText="""
                            CREATE TABLE IF NOT EXISTS npc_state (
                                id INTEGER PRIMARY KEY CHECK (id = 1),
                                mood TEXT NOT NULL,
                                trust INTEGER NOT NULL,
                                goal TEXT NOT NULL,
                                updated_at TEXT NOT NULL
                            );

                            CREATE TABLE IF NOT EXISTS chat_messages (
                                id INTEGER PRIMARY KEY AUTOINCREMENT,
                                role TEXT NOT NULL,
                                content TEXT NOT NULL,
                                created_at TEXT NOT NULL
                            );

                            INSERT OR IGNORE INTO npc_state (id, mood, trust, goal, updated_at)
                            VALUES (1, '元气', 0, '和玩家聊天', $now);
                            """;
        command.Parameters.AddWithValue("$now", DateTime.UtcNow.ToString("O"));
        command.ExecuteNonQuery();
    }
    
    public NpcState? LoadState()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var command=connection.CreateCommand();
        command.CommandText = "SELECT mood, trust, goal FROM npc_state WHERE id = 1";
        
        using var reader=command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return new NpcState
        {
            Mood = reader.GetString(0),
            Trust = reader.GetInt32(1),
            Goal = reader.GetString(2),
        };
    }

    public void SaveState(NpcState state)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var command = connection.CreateCommand();
        command.CommandText="""
                            UPDATE npc_state
                            SET mood = $mood, trust = $trust, goal = $goal, updated_at = $updatedAt
                            WHERE id = 1
                            """;
        command.Parameters.AddWithValue("$mood", state.Mood);
        command.Parameters.AddWithValue("$trust", state.Trust);
        command.Parameters.AddWithValue("$goal", state.Goal);
        command.Parameters.AddWithValue("$updatedAt", DateTime.UtcNow);
        command.ExecuteNonQuery();
    }

    public List<ChatMessage> LoadChatMessages()
    {
        var message=new List<ChatMessage>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT role, content FROM chat_messages ORDER BY id ASC";
        
        using var reader=command.ExecuteReader();
        while (reader.Read())
        {
            message.Add(new ChatMessage(reader.GetString(0), reader.GetString(1)));
        }

        return message;
    }

    public void AddMessage(ChatMessage message)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        
        using var command = connection.CreateCommand();
        command.CommandText="""
                            INSERT INTO chat_messages (role, content, created_at)
                            VALUES ($role, $content, $createdAt)
                            """;
        command.Parameters.AddWithValue("$role", message.Role);
        command.Parameters.AddWithValue("$content", message.Content);
        command.Parameters.AddWithValue("$createdAt", DateTime.UtcNow);
        command.ExecuteNonQuery();
    }

    public void ClearMessages()
    {
        using var connection = new SqliteConnection(_connectionString); 
        connection.Open();
        
        using var command = connection.CreateCommand();
        command.CommandText="DELETE FROM chat_messages";
        command.ExecuteNonQuery();
    }
}