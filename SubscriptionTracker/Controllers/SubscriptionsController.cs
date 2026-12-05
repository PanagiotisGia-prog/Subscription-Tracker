using Microsoft.AspNetCore.Mvc;
using SubscriptionTracker.Data.Services;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Controllers;

public class SubscriptionsController(ISubscriptionServices subscriptionService) : Controller
{
    private readonly ISubscriptionServices _subscriptionService = subscriptionService;

    public async Task<IActionResult> Index()
    {
        var subscription = await _subscriptionService.GetAll();
        return View(subscription);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Subscription subscription)
    {
        if (ModelState.IsValid)
        {
            await _subscriptionService.Add(subscription: subscription);

            return RedirectToAction("Index");
        }

        return View(subscription);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var sub = await _subscriptionService.GetById(id);
        
        if (sub == null)
            return NotFound();
        
        return View(sub);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Subscription subscription)
    {
        if (id != subscription.Id) return NotFound();

        if (ModelState.IsValid)
        {
            await _subscriptionService.Update(subscription: subscription);
            return RedirectToAction("Index");
        }
        
        return View(subscription);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var sub = await _subscriptionService.GetById(id);

        if (sub == null)
            return NotFound();

        return View(sub);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var sub = await _subscriptionService.GetById(id);

        if (sub == null)
            return NotFound();

        return View(sub);        
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _subscriptionService.Delete(id);
        return RedirectToAction("Index"); 
    }

    public IActionResult SubChart()
    {
        var data = _subscriptionService.GetSubChart().Cast<object>().ToList();
        return Json(data);
    }

}