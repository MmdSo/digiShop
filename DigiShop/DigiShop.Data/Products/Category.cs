using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class Category : BaseEntities
    {
        public string Title { get; set; }
        public string? CategoryImage { get; set; }

        #region Relations
        public ICollection<Product>? Products { get; set;}
        #endregion
    }
}
