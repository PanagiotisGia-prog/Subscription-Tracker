using SubscriptionTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace SubscriptionTracker.Data.Services;

public class SubscriptionServices(SubscriptionDBContext context) : ISubscriptionServices
{
    private readonly SubscriptionDBContext _context = context;

    public async Task Add(Subscription subscription)
    {
        subscription.NextBillingDate = CalculateNextBilling(subscription.StartDate, subscription.Cycle);

        _context.Subscriptions.Add(subscription);
        
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Subscription>> GetAll()
    {
        var subscriptions = await _context.Subscriptions
            .OrderBy(s => s.NextBillingDate)
            .ToListAsync();
        return subscriptions;
    }

    public async Task<Subscription?> GetById(int id)
    {
        return await _context.Subscriptions.FindAsync(id);
    }

    public async Task Update(Subscription subscription)
    {
        subscription.NextBillingDate = CalculateNextBilling(subscription.StartDate, subscription.Cycle);
        _context.Update(subscription);
        await _context.SaveChangesAsync();
    }

    public async Task Delete(int id)
    {
        var sub = await _context.Subscriptions.FindAsync(id);
        if (sub != null)
        {
            _context.Subscriptions.Remove(sub);
            await _context.SaveChangesAsync();
        }
    }

    public DateTime? CalculateNextBilling(DateTime start, BillingCycle cycle)
    {
        return cycle switch
        {
            BillingCycle.Weekly     => start.AddDays(7),
            BillingCycle.Monthly    => start.AddMonths(1),
            BillingCycle.Quarterly  => start.AddMonths(3),
            BillingCycle.Semiannual => start.AddMonths(6),
            BillingCycle.Yearly     => start.AddYears(1),
            _                       => null
        };
    }

    public IQueryable GetSubChart()
    {
        var data = _context.Subscriptions
                            .GroupBy(s => s.ServiceCategory)
                            .Select(a => new
                            {
                                Category = a.Key.ToString(),
                                Total = a.Sum(s => s.Amount)
                            });

        return data;
    }
}