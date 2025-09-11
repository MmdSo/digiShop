using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class Product : BaseEntities
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Volume { get; set; }
        public decimal Price { get; set; }
        public bool IsFree { get; set; }
        public string? ProductImage { get; set; }

        #region relations
        public ICollection<ProductFile> Files { get; set; }

        public ICollection<Reviews> Reviews { get; set; }
        #endregion
    }
}
