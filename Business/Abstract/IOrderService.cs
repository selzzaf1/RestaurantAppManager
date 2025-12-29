using Entities.TableModels;
using System.Collections.Generic;

namespace Business.Abstract
{
    public interface IOrderService
    {
        void Add(Order order);
        void Update(Order order);
        void Delete(Order order);
        Order GetById(int id);
        List<Order> GetAll();
    }
}
