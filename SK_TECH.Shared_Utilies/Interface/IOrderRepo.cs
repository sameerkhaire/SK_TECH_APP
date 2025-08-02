using SK_TECH.DomainModels.Entites;
using SK_TECH.Shared_Utilies.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SK_TECH.Shared_Utilies.Interface
{
    public interface IOrderRepo:IRepo<Order>
    {
        OrderModel GetOrderDetails(string id);
        IEnumerable<Order> GetUserOrders(int UserId);
        PagingListModel<OrderModel> GetOrderList(int page,int pageSize);
    }
}
