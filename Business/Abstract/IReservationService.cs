using Entities.TableModels;
using System.Collections.Generic;

namespace Business.Abstract
{
    public interface IReservationService
    {
        void Add(Reservation reservation);
        void Update(Reservation reservation);
        void Delete(Reservation reservation);
        Reservation? GetById(int id);
        List<Reservation> GetAll();
    }
}
