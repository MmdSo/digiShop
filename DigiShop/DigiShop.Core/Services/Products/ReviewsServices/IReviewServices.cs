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
        IEnumerable<DisplayReviewViewModel> GetAllReviews();
        IEnumerable<DisplayReviewViewModel> GetReviewsByProductId(long productId);
        IEnumerable<DisplayReviewViewModel> GetReviewsByUserId(long userId);
        double GetAvarageRating(long productId);
        DisplayReviewViewModel GetReviewById(long Id);
        Task<DisplayReviewViewModel> AddReviews(CreateReviewViewModel review, long userId);
        Task EditReview (DisplayReviewViewModel review);
        Task<bool> DeleteReview(long Id);
        Task<bool> ApprovedComment(long ReviewId, bool isApproved);
    }
}
