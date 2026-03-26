using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Restaurant_Management_System_Backend_API.Model;

namespace Restaurant_Management_System_Backend_API.Repository
{
    public interface IAuthService
    {
        Task<MenuItems> menu(MenuItems model);
        Task<List<MenuItems>> Menu();
        Task<MenuItemsTDO> Menu(MenuItemsTDO model);
        Task<MenuItems> Menu(int id);
        Task<MenuItems> Delete(int id);
        Task<Tables> Createtable(Tables model);
        Task<List<Tables>> List();
        Task<tableTDO> EditTable(tableTDO model);
        Task<Tables> Edittableid(int id);
        Task<Tables> Deletetable(int id);
        Task <List<Tables>> CheckAvailability();
        Task<Orders> Addorder(Orders model);
        Task<List<Orders>> ViewOrder();
        Task<Orders> CompleteStatus(int id);
        Task<Orders> CancelStatus(int id);
        Task<OrderItems> OrderItems(OrderitemsModel model);
        Task<List<OrderItems>> GetOrderItems();

    }
}






