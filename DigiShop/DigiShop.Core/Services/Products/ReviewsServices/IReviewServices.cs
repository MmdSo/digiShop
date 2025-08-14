using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.ReviewsServices
{
    public interface IReviewServices : IGenericRepository<Reviews>
    {
        IEnumerable<ReviewViewModel> GetAllReviews();
        IEnumerable<ReviewViewModel> GetReviewsByProductId(long productId);
        IEnumerable<ReviewViewModel> GetReviewsByUserId(long userId);
        double GetAvarageRating(long productId);
        ReviewViewModel GetReviewById(long Id);
        Task<long> AddReviews(ReviewViewModel review);
        Task EditReview (ReviewViewModel review);
        Task DeleteReview(long Id);
        Task ApprovedComment(long ReviewId, bool isApproved);
    }
}
