using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RealTimeTasks.Data;
using RealTimeTasks.Web.Models;
using System;
using System.Threading.Tasks;

namespace RealTimeTasks.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly IHubContext<TasksHub> _hub;

        public TasksController(IConfiguration configuration, IHubContext<TasksHub> hub)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
            _hub = hub;
        }
       

        [HttpGet("getall")]
        public List<TaskItem> GetAll()
        {
            return GetAllTasks();
        }

        [HttpPost("addtask")]
        public void AddTask(AddTaskViewModel vm)
        {
            var repo = new TasksRepository(_connectionString);
            repo.AddTask(vm.Title);
            var allTasks = repo.GetAllIncompletedTasks();
            _hub.Clients.All.SendAsync("allTasks", allTasks);
        }

        [HttpPost("update")]
        public void UpdateTask(UpdateTaskViewModel vm)
        {
            var repo = new TasksRepository(_connectionString);
            var currentUser = GetCurrentUser();
            repo.UpdateTask(vm.TaskId, currentUser);
            var allTasks = repo.GetAllIncompletedTasks();
            _hub.Clients.All.SendAsync("allTasks", allTasks);
        }

        [HttpPost("markcomplete")]
        public void MarkCompleted(UpdateTaskViewModel vm)
        {
            var repo = new TasksRepository(_connectionString);
            var currentUser = GetCurrentUser();
            repo.MarkComplete(vm.TaskId, currentUser);
            var allTasks = repo.GetAllIncompletedTasks();
            _hub.Clients.All.SendAsync("allTasks", allTasks);
        }

        public List<TaskItem> GetAllTasks()
        {
            var repo = new TasksRepository(_connectionString);
            return repo.GetAllIncompletedTasks();
        }

        private User GetCurrentUser()
        {
            var repo = new UserRepository(_connectionString);
            var currentUser = repo.GetByEmail(User.Identity.Name);
            return currentUser;

        }
    }
}
