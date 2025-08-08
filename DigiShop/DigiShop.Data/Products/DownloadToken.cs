using DigiShop.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class DownloadToken : BaseEntities
    {
        public long UserId { get; set; }
        public long ProductFileId { get; set; }
        public string Token { get; set; }
        public DateTime ExpireAt { get; set; }
        public bool IsUsed { get; set; }
    }
}
