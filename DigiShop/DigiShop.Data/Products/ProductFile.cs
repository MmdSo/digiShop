using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class ProductFile : BaseEntities
    {
        public long ProductId { get; set; }
        public string FileName { get; set; }
        public string Format { get; set; }
        public string Volume { get; set; }
        public string? FileData  { get; set; }

        #region relations
        public Product Product { get; set; }
        #endregion
    }
}
