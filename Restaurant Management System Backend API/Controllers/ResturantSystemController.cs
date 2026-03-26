using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Restaurant_Management_System_Backend_API.Model;
using Restaurant_Management_System_Backend_API.Repository;

namespace Restaurant_Management_System_Backend_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResturantSystemController : ControllerBase
    {
        private readonly IAuthService _authService;
        public ResturantSystemController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpGet("menu")]
        public async Task<IActionResult> GetMenuItems()
        {
            var menuItems = await _authService.Menu();
            return Ok(menuItems);
        }
        [HttpPost("menu")]
        public async Task<IActionResult> Menu([FromBody] MenuItems model)
        {
            var menuItem = await _authService.menu(model);
            return Ok("Data add Successfully");
        }
        [HttpGet("mune/{id}")]
        public async Task<IActionResult> Menu(int id)
        {
            var getnume = await _authService.Menu(id);
            return Ok(getnume);
        }

        [HttpPut("menu")]
        public async Task<IActionResult> Menu([FromBody] MenuItemsTDO model)
        {
            var menuItem = await _authService.Menu(model);
            if (menuItem == null)
                return NotFound("Menu item not found");
            return Ok("Data update Successfully");
        }

        [HttpDelete("menu/{id}")]
        public async Task<IActionResult> Deletemenu(int id)
        {
           await _authService.Delete(id);
            return Ok("delete data successfully");

        }
        [HttpGet("table")]
        public async Task<IActionResult> TableList()
        {
            var posttble = await _authService.List();
            return Ok(posttble);
        }

        [HttpPost("table")]
        public async Task<IActionResult> CreateTable([FromBody] Tables model)
        {
            var posttble = await _authService.Createtable(model);
      
                return Ok("Data successfully Add");
        }

        [HttpGet("table/{id}")]
        public async Task<IActionResult> TableId(int id)
        {
            var posttble = await _authService.Edittableid(id);
            return Ok(posttble);
        }

        [HttpPut("table")]
        public async Task<IActionResult> EditTable([FromBody] tableTDO model)
        {
            var posttble = await _authService.EditTable(model);
            return Ok(posttble);
        }
        [HttpDelete("table/{id}")]
        public async Task<IActionResult> DeleteTable(int id)
        {
            var posttble = await _authService.Deletetable(id);
            return Ok("delete successfully");
        }
        [HttpGet("cehckAvailability")]
        public async Task<IActionResult> CehckAvailability()
        {
            var posttble = await _authService.CheckAvailability();
            return Ok(posttble);
        }

        [HttpPost("order")]
        public async Task<IActionResult> Addorder([FromBody] Orders model)
        {
            var posttble = await _authService.Addorder(model);

            return Ok("Data successfully Add");
        }

        [HttpGet("order")]
        public async Task<IActionResult> Orderlist()
        {
            var posttble = await _authService.ViewOrder();
            return Ok(posttble);
        }

        [HttpPut("completestatus")]
        public async Task<IActionResult> CompleteStatus(int id)
        {
            var posttble = await _authService.CompleteStatus(id);
            return Ok("Data update Successfully");
        }

        [HttpPut("cancelstatus")]
        public async Task<IActionResult> CancelStatus(int id)
        {
            var posttble = await _authService.CancelStatus(id);
            return Ok("Data update Successfully");
        }

        [HttpPost("orderitems")]
        public async Task<IActionResult> Addorderitems([FromBody] OrderitemsModel model)
        {
            var posttble = await _authService.OrderItems(model);

            return Ok("Data successfully Add");
        }

        [HttpGet("orderitems")]
        public async Task<IActionResult> Getorderitems()
        {
            var posttble = await _authService.GetOrderItems();

            return Ok(posttble);
        }
    }
}

