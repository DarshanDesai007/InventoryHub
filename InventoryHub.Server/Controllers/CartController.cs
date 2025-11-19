using InventoryHub.Server.Data;
using InventoryHub.Server.Entities;
using InventoryHub.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<CartSummaryDto>> GetCart()
        {
            return await GetCartSummaryAsync();
        }

        [HttpPost]
        public async Task<ActionResult<CartSummaryDto>> AddToCart(CartItemDto itemDto)
        {
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == itemDto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += itemDto.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return await GetCartSummaryAsync();
        }

        [HttpPut]
        public async Task<ActionResult<CartSummaryDto>> UpdateQuantity(CartItemDto itemDto)
        {
            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == itemDto.ProductId);

            if (existingItem != null)
            {
                if (itemDto.Quantity <= 0)
                {
                    _context.CartItems.Remove(existingItem);
                }
                else
                {
                    existingItem.Quantity = itemDto.Quantity;
                }
                await _context.SaveChangesAsync();
            }

            return await GetCartSummaryAsync();
        }

        [HttpDelete]
        public async Task<ActionResult<CartSummaryDto>> ClearCart()
        {
            var items = await _context.CartItems.ToListAsync();
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();

            return await GetCartSummaryAsync();
        }

        private async Task<CartSummaryDto> GetCartSummaryAsync()
        {
            var items = await _context.CartItems
                .Include(c => c.Product)
                .AsNoTracking()
                .Select(c => new CartItemDto
                {
                    Id = c.Id,
                    ProductId = c.ProductId,
                    ProductName = c.Product!.Name,
                    UnitPrice = c.Product.UnitPrice,
                    Quantity = c.Quantity
                })
                .ToListAsync();

            return new CartSummaryDto
            {
                Items = items
            };
        }
    }
}
