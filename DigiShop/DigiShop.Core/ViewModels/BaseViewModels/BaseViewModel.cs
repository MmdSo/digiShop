using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.ViewModels.BaseViewModels
{
    public class BaseViewModel
    {
        [BindNever]
        public long Id { get; set; }
        [BindNever]
        public DateTime DateCreated { get; set; }
        [BindNever]
        public DateTime DateModified { get; set; }
        [BindNever]
        public bool IsDeleted { get; set; }
    }
}
