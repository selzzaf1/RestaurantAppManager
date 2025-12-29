using Business.Abstract;
using DataAccess.Abstract;
using Entities.TableModels;
using System.Collections.Generic;

namespace Business.Concrete
{
    public class OrderManager : IOrderService
    {
        private readonly IOrderDal _orderDal;
        public OrderManager(IOrderDal orderDal)
        {
            _orderDal = orderDal;
        }

        public void Add(Order order)
        {
            _orderDal.Add(order);
        }

        public void Update(Order order)
        {
            _orderDal.Update(order);
        }

        public void Delete(Order order)
        {
            _orderDal.Delete(order);
        }

        public Order GetById(int id)
        {
            return _orderDal.GetById(id);
        }

        public List<Order> GetAll()
        {
            return _orderDal.GetAll();
        }
    }
}
