using Microsoft.Data.Sqlite;
using TaskManager.Models;

namespace TaskManager.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly string _connectionString;

    public TaskRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("Default")!;
    }

    public IEnumerable<TaskItem> GetAll(string? status = null, string? priority = null, string? search = null)
    {
        var result = new List<TaskItem>();
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();

        // Динамический SQL с параметрами — защита от инъекций
        var sql = """
            SELECT id, title, description, due_date, priority, status, created_at, updated_at
            FROM tasks
            WHERE 1 = 1
        """;

        if (!string.IsNullOrWhiteSpace(status))
        {
            sql += " AND status = $status";
            cmd.Parameters.AddWithValue("$status", status);
        }
        if (!string.IsNullOrWhiteSpace(priority))
        {
            sql += " AND priority = $priority";
            cmd.Parameters.AddWithValue("$priority", priority);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND LOWER(title) LIKE $search";
            cmd.Parameters.AddWithValue("$search", $"%{search.ToLower()}%");
        }

        // Сначала «Новые», потом «В работе», потом «Выполнена».
        // Внутри статуса — «Высокий» приоритет первым. Затем по сроку.
        sql += """
             ORDER BY
                CASE status   WHEN 'New' THEN 0 WHEN 'InProgress' THEN 1 ELSE 2 END,
                CASE priority WHEN 'High' THEN 0 WHEN 'Medium' THEN 1 ELSE 2 END,
                due_date ASC
        """;

        cmd.CommandText = sql;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            result.Add(Map(reader));

        return result;
    }

    public TaskItem? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT id, title, description, due_date, priority, status, created_at, updated_at
            FROM tasks
            WHERE id = $id
        """;
        cmd.Parameters.AddWithValue("$id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public TaskItem Add(TaskInput input)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            INSERT INTO tasks (title, description, due_date, priority, status, created_at, updated_at)
            VALUES ($title, $description, $due_date, $priority, $status, $created_at, $updated_at)
            RETURNING id
        """;
        var now = DateTime.UtcNow.ToString("o");
        cmd.Parameters.AddWithValue("$title", input.Title);
        cmd.Parameters.AddWithValue("$description", (object?)input.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$due_date", input.DueDate.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$priority", input.Priority.ToString());
        cmd.Parameters.AddWithValue("$status", input.Status.ToString());
        cmd.Parameters.AddWithValue("$created_at", now);
        cmd.Parameters.AddWithValue("$updated_at", now);

        int id = Convert.ToInt32(cmd.ExecuteScalar());
        return GetById(id)!;
    }

    public bool Update(int id, TaskInput input)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            UPDATE tasks
            SET title = $title, description = $description, due_date = $due_date,
                priority = $priority, status = $status, updated_at = $updated_at
            WHERE id = $id
        """;
        cmd.Parameters.AddWithValue("$title", input.Title);
        cmd.Parameters.AddWithValue("$description", (object?)input.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$due_date", input.DueDate.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$priority", input.Priority.ToString());
        cmd.Parameters.AddWithValue("$status", input.Status.ToString());
        cmd.Parameters.AddWithValue("$updated_at", DateTime.UtcNow.ToString("o"));
        cmd.Parameters.AddWithValue("$id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM tasks WHERE id = $id";
        cmd.Parameters.AddWithValue("$id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    private static TaskItem Map(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Title = r.GetString(1),
        Description = r.IsDBNull(2) ? null : r.GetString(2),
        DueDate = DateOnly.Parse(r.GetString(3)),
        Priority = Enum.Parse<Priority>(r.GetString(4)),
        Status = Enum.Parse<Status>(r.GetString(5)),
        CreatedAt = DateTime.Parse(r.GetString(6), null, System.Globalization.DateTimeStyles.RoundtripKind),
        UpdatedAt = DateTime.Parse(r.GetString(7), null, System.Globalization.DateTimeStyles.RoundtripKind),
    };
}
