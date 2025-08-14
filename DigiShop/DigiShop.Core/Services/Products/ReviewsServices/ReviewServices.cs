using AutoMapper;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Services.Products.ReviewsServices
{
    public class ReviewServices : GenericRepository<Reviews>, IReviewServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public ReviewServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddReviews(ReviewViewModel review)
        {
            var re = _mapper.Map<ReviewViewModel , Reviews>(review);
            await AddEntity(re);
            await SaveChanges();
            return re.Id;
        }

        public async Task ApprovedComment(long ReviewId, bool isApproved)
        {
            var review = GetReviewById(ReviewId);
            var re = _mapper.Map<Reviews>(review);

            if (re != null)
            {
                re.IsApproved = isApproved;
                EditEntity(re);
            }
            await SaveChanges();
        }

        public async Task DeleteReview(long Id)
        {
            ReviewViewModel review = GetReviewById(Id);

            var re = _mapper.Map<Reviews>(review);

            re.IsDeleted = true;
            EditEntity(re);
            await SaveChanges();
        }

        public async Task EditReview(ReviewViewModel review)
        {
            var re = _mapper.Map<ReviewViewModel , Reviews>(review);

            EditEntity(re);
            await SaveChanges();
        }

        public IEnumerable<ReviewViewModel> GetAllReviews()
        {
            var review = _mapper.Map<IEnumerable<Reviews>, IEnumerable<ReviewViewModel>>(GetAll());
            return review;
        }

        public double GetAvarageRating(long productId)
        {
            var approvedReviews = GetAll()
            .Where(r => r.ProductId == productId && r.IsApproved)
            .ToList();

            if (!approvedReviews.Any())
                return 0;

            return approvedReviews.Average(r => r.Rating);
        }

        public ReviewViewModel GetReviewById(long Id)
        {
            var review = _mapper.Map<Reviews , ReviewViewModel>(GetAll().FirstOrDefault(r => r.Id == Id));
            return review;
        }

        public IEnumerable<ReviewViewModel> GetReviewsByProductId(long productId)
        { 
            var review = _mapper.Map<IEnumerable<Reviews> , IEnumerable<ReviewViewModel>>(GetAll().Where(r => r.ProductId == productId));
            return review;
        }

        public IEnumerable<ReviewViewModel> GetReviewsByUserId(long userId)
        {
            var review = _mapper.Map<IEnumerable<Reviews>, IEnumerable<ReviewViewModel>>(GetAll().Where(r => r.UserId == userId));
            return review;
        }
        
    }
}
