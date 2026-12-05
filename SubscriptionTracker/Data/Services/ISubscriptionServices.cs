using SubscriptionTracker.Models;

namespace SubscriptionTracker.Data.Services;

public interface ISubscriptionServices
{
    public Task Add(Subscription subscription);

    public Task<IEnumerable<Subscription>> GetAll();

    public Task<Subscription?> GetById(int id);

    public Task Update(Subscription subscription);

    public Task Delete(int id);

    public IQueryable GetSubChart();
}