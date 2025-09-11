using DigiShop.Core.ViewModels.BaseViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.ProductViewModel
{
    public class DisplayReviewViewModel : BaseViewModel
    {
        public string Comment { get; set; }
        public string? UserName { get; set; }
        public string? Avatar { get; set; }
        public bool IsApproved { get; set; }
        public int Rating { get; set; }
        public DateTime CreateAt { get; set; }
        public List<DisplayReviewViewModel> Replies { get; set; } = new List<DisplayReviewViewModel>();
    }
}
