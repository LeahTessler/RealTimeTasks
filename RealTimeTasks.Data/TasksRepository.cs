using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealTimeTasks.Data
{
    public class TasksRepository
    {
        private readonly string _connectionString;

        public TasksRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<TaskItem> GetAllIncompletedTasks()
        {
            using var ctx = new TasksDataContext(_connectionString);
            return ctx.TaskItems.Where(t => !t.IsCompleted).ToList();
        }

        public void AddTask(string title)
        {
            using var ctx = new TasksDataContext(_connectionString);
            ctx.TaskItems.Add(new TaskItem {Title= title});
            ctx.SaveChanges();
        }

        public void UpdateTask(int taskId, User user)
        {
            using var ctx = new TasksDataContext(_connectionString);
            ctx.Database.ExecuteSqlInterpolated($"UPDATE TaskItems SET UserId = {user.Id} WHERE Id = {taskId}");
            ctx.SaveChanges();
        }

        public void MarkComplete(int taskId,User user)
        {
            using var ctx = new TasksDataContext(_connectionString);
            ctx.Database.ExecuteSqlInterpolated($"UPDATE TaskItems SET IsCompleted = 1 WHERE UserId = {user.Id} AND Id = {taskId}");
            ctx.SaveChanges();
        }
    }
}
