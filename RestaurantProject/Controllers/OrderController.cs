using Business.Abstract;
using Entities.TableModels;
using Microsoft.AspNetCore.Mvc;
using System;

namespace RestaurantProject.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            var orders = _orderService.GetAll();
            return View(orders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            order.OrderDate = DateTime.Now;
            _orderService.Add(order);
            return RedirectToAction("Index");
        }
    }
}
