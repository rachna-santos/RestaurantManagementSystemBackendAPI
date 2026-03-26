using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using Restaurant_Management_System_Backend_API.Model;

namespace Restaurant_Management_System_Backend_API.Repository
{
    public class AuthService: IAuthService
    {
        private readonly MyDbContext _context;
        
        public AuthService(MyDbContext context) 
        { 
          _context = context;
        }
        [HttpPost]
        public async Task<Tables> Createtable(Tables model)
        {
            var tableItem = new Tables
            {
                TableNumber = model.TableNumber,
                Capacity = model.Capacity,
                Status = model.Status,

            };
            await _context.Tables.AddAsync(tableItem);
            await _context.SaveChangesAsync();
            return tableItem;
        }
        [HttpDelete]
        public async Task<MenuItems> Delete(int id)
        {
            var result = await _context.Menu.FirstOrDefaultAsync(p=>p.MenuItemId==id);
            _context.Menu.Remove(result);
            await _context.SaveChangesAsync();
            return result;
        }

        [HttpDelete]
        public async Task<Tables> Deletetable(int id)
        {
            var result = await _context.Tables.FirstOrDefaultAsync(p => p.TableId == id);
            _context.Tables.Remove(result);
            await _context.SaveChangesAsync();
            return result;
        }
        [HttpGet]
        public async Task<tableTDO> EditTable(tableTDO model)
        {
            var GetTable = await _context.Tables.FirstOrDefaultAsync(p => p.TableId == model.TableId);
            if (GetTable == null)
                return null;

            if (model.TableNumber != null)
                GetTable.TableNumber = model.TableNumber.Value;
            if (model.Capacity != null)
                GetTable.Capacity = model.Capacity.Value;
            if (model.Status != null)
                GetTable.Status = model.Status;

            _context.Tables.Update(GetTable);
            await _context.SaveChangesAsync();
            return model;
        }
        [HttpGet]
        public async Task<Tables> Edittableid(int id)
        {
            var GetTables = await _context.Tables.FirstOrDefaultAsync(p => p.TableId == id);
            return GetTables;
        }
        [HttpGet]
        public async Task<List<Tables>> List()
        {
            var table = await _context.Tables.ToListAsync();
            return table;
        }

        [HttpPost]
        public async Task<MenuItems> menu(MenuItems model)
        {
            var menuItem = new MenuItems
            {
                MenuName = model.MenuName,
                Description = model.Description,
                Price = model.Price,
                Category = model.Category,
                IsAvailable = model.IsAvailable
                
            };
            await _context.Menu.AddAsync(menuItem);
            await _context.SaveChangesAsync();
            return menuItem;

        }
        
        [HttpGet]
        public async Task<List<MenuItems>> Menu()
        {
            var MenuItems = await _context.Menu.ToListAsync();
            return MenuItems;
        }

        [HttpGet]
        public async Task<MenuItems> Menu(int id)
        {
            var GetMenu = await _context.Menu.FirstOrDefaultAsync(p => p.MenuItemId == id);
            return GetMenu;
        }
        [HttpPut]
        public async Task<MenuItemsTDO> Menu(MenuItemsTDO model)
        {
            var GetMenu = await _context.Menu.FirstOrDefaultAsync(p => p.MenuItemId == model.MenuItemId);
            if (GetMenu == null)
                return null;

            if(model.MenuName !=null)
                GetMenu.MenuName = model.MenuName;
            if(model.Description != null)
            GetMenu.Description = model.Description;
            if(model.Price != null)
                GetMenu.Price = model.Price.Value;
            if(model.Category != null)
                GetMenu.Category = model.Category;
            if(model.IsAvailable != null)
                GetMenu.IsAvailable = model.IsAvailable.Value;
            _context.Menu.Update(GetMenu);  
            await _context.SaveChangesAsync();
            return model;


        }

        [HttpGet]
        public async Task<List<Tables>> CheckAvailability()
        {
            var data = _context.Tables
           .Where(x => x.Status == "Available")
           .ToList();
            return data;
        }

        [HttpPost]
        public async Task<Orders> Addorder(Orders model)
        {
            Orders order = new Orders
            {
                TableId = model.TableId,
                OrderTime = model.OrderTime,
                Status = "Pending"
            };
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }

        [HttpGet]
        public async Task<List<Orders>> ViewOrder()
        {
            var data = await _context.Orders.ToListAsync();
            return data;
        }
        [HttpPut]
        public async Task<Orders> CompleteStatus(int id)
        {
            var data = await _context.Orders.FirstOrDefaultAsync(p=>p.OrderId==id);

            if (data !=null)
            {
                data.Status = "Complete";

            }
            _context.Orders.Update(data);
            await _context.SaveChangesAsync();

            return data;
        }

        [HttpPut]
        public async Task<Orders> CancelStatus(int id)
        {
            var data = await _context.Orders.FirstOrDefaultAsync(p => p.OrderId == id);

            if (data != null)
            {
                data.Status = "Cancel";

            }
            _context.Orders.Update(data);
           await _context.SaveChangesAsync();

            return data;
        }

        [HttpPost]
        public async Task<OrderItems> OrderItems(OrderitemsModel model)
        {
            OrderItems order = new OrderItems
            {
                MenuItemId = model.MenuItemId,
                OrderId = model.OrderId,
                Quantity = model.Quantity,
                TotalPrice = model.TotalPrice,
                
            };
            await _context.OrderItems.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;
        }

        [HttpGet]
        public async Task<List<OrderItems>> GetOrderItems()
        {
            var data = await _context.OrderItems.ToListAsync();
            return data;
        }
 
    }


}
