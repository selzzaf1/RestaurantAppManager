using DataAccess.Abstract;
using DataAccess.Context;
using Entities.TableModels;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess.Concrete
{
    public class ReservationDal : IReservationDal
    {
        private readonly ApplicationDbContext _context;
        public ReservationDal(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
        }

        public void Update(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();
        }

        public void Delete(Reservation reservation)
        {
            _context.Reservations.Remove(reservation);
            _context.SaveChanges();
        }

        public Reservation? GetById(int id)
        {
            return _context.Reservations.Find(id);
        }

        public List<Reservation> GetAll()
        {
            return _context.Reservations.ToList();
        }
    }
}
