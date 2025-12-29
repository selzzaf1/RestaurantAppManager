using Business.Abstract;
using DataAccess.Abstract;
using Entities.TableModels;
using System.Collections.Generic;

namespace Business.Concrete
{
    public class ReservationManager : IReservationService
    {
        private readonly IReservationDal _reservationDal;
        public ReservationManager(IReservationDal reservationDal)
        {
            _reservationDal = reservationDal;
        }

        public void Add(Reservation reservation)
        {
            _reservationDal.Add(reservation);
        }

        public void Update(Reservation reservation)
        {
            _reservationDal.Update(reservation);
        }

        public void Delete(Reservation reservation)
        {
            _reservationDal.Delete(reservation);
        }

        public Reservation? GetById(int id)
        {
            return _reservationDal.GetById(id);
        }

        public List<Reservation> GetAll()
        {
            return _reservationDal.GetAll();
        }
    }
}
