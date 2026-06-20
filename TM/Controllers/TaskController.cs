using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;
using TM.DbContexts;
using TM.DTos.Task;
using TM.Models;

namespace TM.Controllers

{
    [Authorize]

    public class TaskController : Controller
    {
        public readonly TMContext _dbContext;

        public TaskController(TMContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("GetByCriteria")]
        public IActionResult GetByCriteria (SearchTaskDto searchTaskDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var data = from t in _dbContext.Tasks
                       where (t.StatusId == searchTaskDto.StatusId || t.Title == searchTaskDto.Title) && t.UserId == long.Parse(userId)
                       select new GetAllTasksDto
                       {
                           Id = t.Id,
                           Title = t.Title,
                           Description = t.Description,
                           StatusId = t.StatusId,
                           FromDate = t.FromDate,
                           ToDate = t.ToDate
                       };
            if(!data.Any())
            {
                return NotFound("No Tasks Found");
            }
            else
            {
                return Ok (data);
            }
        }

        [HttpGet("SearchTasksByIdDto")]
        public IActionResult GetById(SearchTasksByIdDto searchTasksByIdDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var task = _dbContext.Tasks.FirstOrDefault(x=> x.Id == searchTasksByIdDto.Id);

            if (task == null)
                return NotFound("No Task Found");
            if (task.UserId != long.Parse(userId))
                return BadRequest("Not Yours Task");

            var data = new GetSingleTaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                StatusId = task.StatusId,
                FromDate = task.FromDate,
                ToDate = task.ToDate
            };
            return Ok(data);
        }

        [HttpPost ("AddTask")]
        public IActionResult AddTask([FromBody]AddTaskDto addTaskDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (addTaskDto.FromDate > addTaskDto.ToDate)
            {
                return BadRequest("Invalid Date Range");
            }

            var task = new TM.Models.Task
            {
                Id = 0,
                Title = addTaskDto.Title,
                Description = addTaskDto.Description,
                FromDate = addTaskDto.FromDate,
                ToDate = addTaskDto.ToDate,
                StatusId = addTaskDto.StatusId,
                UserId = long.Parse(userId)
            };
            _dbContext.Tasks.Add(task);
            _dbContext.SaveChanges();
            return Ok("Task Added");
        }

        [HttpPut ("UpdateTask")]
        public IActionResult UpdateTask([FromBody]UpdateTaskDto updateTaskDto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var task = _dbContext.Tasks.FirstOrDefault(x => x.Id == updateTaskDto.Id);

            if (task == null)
                return NotFound("No Task Found");
            if (task.UserId != long.Parse(userId))
                return BadRequest("Not Yours Task");

            task.Title = updateTaskDto.Title;
            task.Description = updateTaskDto.Description;
            task.FromDate = updateTaskDto.FromDate;
            task.ToDate = updateTaskDto.ToDate;
            task.StatusId = updateTaskDto.StatusId;

            _dbContext.SaveChanges();
            return Ok("Task Information Updated");
        }

        [HttpDelete ("DeleteTask")]
        public IActionResult DeleteTask( [FromBody]long id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            var task = _dbContext.Tasks.FirstOrDefault(x=> x.Id == id);

            if (task == null)
                return NotFound("No Task Found");
            if (task.UserId != long.Parse(userId))
                return BadRequest("Not Yours Task");

            _dbContext.Remove(task);
            _dbContext.SaveChanges();
            return Ok("Task Deleted");
        }
    }
}

//var role = User.FindFirst(ClaimTypes.Role)?.Value;
//var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;