using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodosController : ControllerBase
    {
        private readonly IDynamoDBContext _db;

        public TodosController(IAmazonDynamoDB dynamoDb)
        {
            _db = new DynamoDBContext(dynamoDb);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var conditions = new List<Amazon.DynamoDBv2.DataModel.ScanCondition>();
            var todos = await _db.ScanAsync<TodoItem>(conditions).GetRemainingAsync();
            return Ok(todos);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TodoItem todo)
        {
            todo.Id = Guid.NewGuid().ToString();
            await _db.SaveAsync(todo);
            return Ok(todo);
        }
    }

    [DynamoDBTable("Todos")]
    public class TodoItem
    {
        [DynamoDBHashKey]
        public string Id { get; set; } = string.Empty;

        [DynamoDBProperty]
        public string Title { get; set; } = string.Empty;

        [DynamoDBProperty]
        public bool IsCompleted { get; set; }
    }
}
