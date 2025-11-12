using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ProductApiClient _productClient;

        public OrdersController(IHttpClientFactory clientFactory)
        {
            var client = clientFactory.CreateClient("ProductService");
            _productClient = new ProductApiClient(client);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            return Ok(OrderRepository.Orders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order orderRequest)
        {
            var product = await _productClient.GetProductByIdAsync(orderRequest.ProductId);

            if (product == null)
                return BadRequest("Invalid Product ID.");

            if (product.StockAvailable == 0)
                return BadRequest("Product is Out of stock…!!!");

            if (orderRequest.Quantity > product.StockAvailable)
                return BadRequest("The given quantity for the given product is not available…!!");

            orderRequest.TotalPrice = orderRequest.Quantity * product.Price;
            orderRequest.Id = OrderRepository.Orders.Count + 1;

            OrderRepository.Orders.Add(orderRequest);
            return Ok(orderRequest);
        }
    }
}
