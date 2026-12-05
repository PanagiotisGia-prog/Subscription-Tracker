using System.ComponentModel.DataAnnotations;

namespace SubscriptionTracker.Models
{
    public class Subscription
    {
        public int Id { get; set; } // The Id will be assigned automatically 

        // The amount of each subscription
        [Required]
        [DataType(DataType.Currency)]
        [Range(0.01, 10000, ErrorMessage = "The amount must be between 0.01 and 10.000")]
        public decimal Amount { get; set; }
        
        // Text for user details
        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        public string? UserId { get; set; } // Right now is not needed. If won't be production ready can be removed


        // Reading the service of the user is subscribed and the category that it belongs
        [Required]
        [Display(Name = "Service name")]
        [StringLength(100)]
        public string? Name { get; set; } // Site name the user is subscribed

        [Display(Name = "Category")]
        public Category ServiceCategory { get; set; }


        // Tracking user's active subscriptions and auto renewal or cancelation
        [Required]
        [Display(Name = "Start date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Display(Name = "Next billing date")]
        [DataType(DataType.Date)]
        public DateTime? NextBillingDate { get; set; }

        [Display(Name = "Active subscriptions")]
        public bool IsActive { get; set; } = true;
    
        [Display(Name = "Auto renew subscription")]
        public bool Autorenew { get; set; } = true;


        // Tracking the billing cycle and custom billing
        [Required]
        [Display(Name = "Billing cycle")]
        public BillingCycle Cycle { get; set; } = BillingCycle.Monthly;
    }
}