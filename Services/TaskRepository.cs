using Microsoft.Data.Sqlite;
using ToDoApp.Models;
using System.Collections.Generic;
using System;
using Microsoft.Extensions.Configuration;

namespace ToDoApp.Services
{
    public class TaskRepository
    {
        private readonly string _connectionString;

        public TaskRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        // Инициализация БД (вызывается при старте)
        public void InitializeDatabase()
        {
            // Ensure directory exists
            var builder = new SqliteConnectionStringBuilder(_connectionString);
            var path = builder.DataSource;
            var directory = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            using var connection = GetConnection();
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Tasks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    Category TEXT NOT NULL,
                    CreatedAt TEXT NOT NULL
                );";
            command.ExecuteNonQuery();
        }

        public List<TaskItem> GetTasksByCategory(string category)
        {
            var tasks = new List<TaskItem>();

            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Title, IsCompleted, Category, CreatedAt FROM Tasks WHERE Category = @Category ORDER BY CreatedAt DESC";
                command.Parameters.AddWithValue("@Category", category);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(new TaskItem
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            IsCompleted = reader.GetInt32(2) == 1,
                            Category = reader.GetString(3),
                            CreatedAt = DateTime.Parse(reader.GetString(4))
                        });
                    }
                }
            }

            return tasks;
        }

        public void AddTask(TaskItem task)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Tasks (Title, IsCompleted, Category, CreatedAt)
                    VALUES (@Title, @IsCompleted, @Category, @CreatedAt)";
                
                command.Parameters.AddWithValue("@Title", task.Title);
                command.Parameters.AddWithValue("@IsCompleted", task.IsCompleted ? 1 : 0);
                command.Parameters.AddWithValue("@Category", task.Category);
                command.Parameters.AddWithValue("@CreatedAt", task.CreatedAt.ToString("o")); // ISO 8601

                command.ExecuteNonQuery();
            }
        }

        public void ToggleTaskStatus(int id)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                // Сначала получаем текущий статус
                var selectCmd = connection.CreateCommand();
                selectCmd.CommandText = "SELECT IsCompleted FROM Tasks WHERE Id = @Id";
                selectCmd.Parameters.AddWithValue("@Id", id);
                
                var currentStatusObj = selectCmd.ExecuteScalar();
                if (currentStatusObj != null)
                {
                    long currentStatus = (long)currentStatusObj;
                    long newStatus = currentStatus == 1 ? 0 : 1;

                    var updateCmd = connection.CreateCommand();
                    updateCmd.CommandText = "UPDATE Tasks SET IsCompleted = @IsCompleted WHERE Id = @Id";
                    updateCmd.Parameters.AddWithValue("@IsCompleted", newStatus);
                    updateCmd.Parameters.AddWithValue("@Id", id);
                    updateCmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteTask(int id)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Tasks WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }

        public void ClearCompleted(string category)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Tasks WHERE Category = @Category AND IsCompleted = 1";
                command.Parameters.AddWithValue("@Category", category);
                command.ExecuteNonQuery();
            }
        }
    }
}
