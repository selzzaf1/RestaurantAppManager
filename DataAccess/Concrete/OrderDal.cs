using DataAccess.Abstract;
using DataAccess.Context;
using Entities.TableModels;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess.Concrete
{
    public class OrderDal : IOrderDal
    {
        private readonly ApplicationDbContext _context;
        public OrderDal(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }

        public void Update(Order order)
        {
            _context.Orders.Update(order);
            _context.SaveChanges();
        }

        public void Delete(Order order)
        {
            _context.Orders.Remove(order);
            _context.SaveChanges();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Find(id);
        }

        public List<Order> GetAll()
        {
            return _context.Orders.ToList();
        }
    }
}
