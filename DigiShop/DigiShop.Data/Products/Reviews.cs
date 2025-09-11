using DigiShop.Data.Context;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Data.Products
{
    public class Reviews : BaseEntities
    {
        public long ProductId { get; set; }
        public long UserId { get; set; }

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5.")]
        public int Rating { get; set; }

        public string Comment { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public long? ParentId { get; set; }

        #region relations
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("ParentId")]
        public virtual Reviews? ParentReview { get; set; }

        public virtual ICollection<Reviews> Replies { get; set; }
        #endregion

    }
}
