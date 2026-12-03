using EventManagement.Domain.Entities;

namespace EventManagement.Application.Abstractions.Persistence.Repositories
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T? GetById(Guid id);
        void Create(T data);
        void Update(T data);
        void Delete(Guid id);
        bool IsExist(Guid id);
    }
    public interface IBookingRepository : IRepository<Booking>
    {
        IEnumerable<Booking> GetPending();

        Booking? Confirm(Guid id);
        Booking? Reject(Guid id);
    }

}
