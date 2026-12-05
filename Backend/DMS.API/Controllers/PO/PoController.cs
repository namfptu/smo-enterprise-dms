using Common;
using DMS.API.AppCode.Enum;
using DMS.API.AppCode.Extensions;
using DMS.BUSINESS.Dtos.PO;
using DMS.BUSINESS.Services.PO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DMS.API.Controllers.PO
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PoController : ControllerBase
    {
        private readonly IPoService _service;

        public PoController(IPoService service)
        {
            _service = service;
        }

        /// <summary>
        /// Create a new purchase order with details and initial history
        /// </summary>
        [HttpPost("Create")]
        public async Task<IActionResult> CreateOrder([FromBody] PoHhkCreateDto createDto)
        {
            var transferObject = new TransferObject();

            try
            {
                // Get current user from claims (adjust based on your auth setup)
                var currentUser = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "SYSTEM";

                var result = await _service.CreateOrder(createDto);

                if (_service.Status && result != null)
                {
                    transferObject.Status = true;
                    transferObject.Data = result;
                    transferObject.MessageObject.MessageType = MessageType.Success;
                    transferObject.GetMessage("0100", _service); // Success message
                }
                else
                {
                    transferObject.Status = false;
                    transferObject.MessageObject.MessageType = MessageType.Error;
                    transferObject.GetMessage("0101", _service); // Error message
                }
            }
            catch (Exception ex)
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.MessageObject.Message = $"Lỗi khi tạo đơn hàng: {ex.Message}";
            }

            return Ok(transferObject);
        }

        /// <summary>
        /// Get order by code
        /// </summary>
        [HttpGet("GetByCode/{code}")]
        public async Task<IActionResult> GetByCode([FromRoute] string code)
        {
            var transferObject = new TransferObject();

            var result = await _service.GetOrderByCode(code);

            if (_service.Status && result != null)
            {
                transferObject.Data = result;
            }
            else
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.GetMessage("0001", _service);
            }

            return Ok(transferObject);
        }

        /// <summary>
        /// Search orders with pagination
        /// </summary>
        [HttpGet("Search")]
        public async Task<IActionResult> Search([FromQuery] BaseFilter filter)
        {
            var transferObject = new TransferObject();
            var result = await _service.Search(filter);

            if (_service.Status)
            {
                transferObject.Data = result;
            }
            else
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.GetMessage("0001", _service);
            }

            return Ok(transferObject);
        }

        /// <summary>
        /// Get all orders (simple list without pagination)
        /// </summary>
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] BaseFilter filter)
        {
            var transferObject = new TransferObject();
            var result = await _service.GetAllOrders(filter);

            if (_service.Status)
            {
                transferObject.Data = result;
            }
            else
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.GetMessage("0001", _service);
            }

            return Ok(transferObject);
        }

        /// <summary>
        /// Get order details by header code
        /// </summary>
        [HttpGet("GetDetails/{headerCode}")]
        public async Task<IActionResult> GetDetails([FromRoute] string headerCode)
        {
            var transferObject = new TransferObject();
            var result = await _service.GetOrderDetails(headerCode);

            if (_service.Status)
            {
                transferObject.Data = result;
            }
            else
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.GetMessage("0001", _service);
            }

            return Ok(transferObject);
        }

        /// <summary>
        /// Get order history by header code
        /// </summary>
        [HttpGet("GetHistory/{headerCode}")]
        public async Task<IActionResult> GetHistory([FromRoute] string headerCode)
        {
            var transferObject = new TransferObject();
            var result = await _service.GetOrderHistory(headerCode);

            if (_service.Status)
            {
                transferObject.Data = result;
            }
            else
            {
                transferObject.Status = false;
                transferObject.MessageObject.MessageType = MessageType.Error;
                transferObject.GetMessage("0001", _service);
            }

            return Ok(transferObject);
        }
    }
}
