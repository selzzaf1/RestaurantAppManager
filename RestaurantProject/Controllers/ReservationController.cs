using Business.Abstract;
using Entities.TableModels;
using Microsoft.AspNetCore.Mvc;
using System;

namespace RestaurantProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public IActionResult Index()
        {
            var reservations = _reservationService.GetAll();
            return View(reservations);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            reservation.Status = "Pending";
            _reservationService.Add(reservation);
            return RedirectToAction("Index");
        }
    }
}
