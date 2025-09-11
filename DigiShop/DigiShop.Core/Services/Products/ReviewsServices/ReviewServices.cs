using AutoMapper;
using DigiShop.Core.Services.Users.UsersServices;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Data.Context;
using DigiShop.Data.Products;
using DigiShop.Data.Repository;
using Microsoft.EntityFrameworkCore;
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
        private readonly IUserServices _userService;
        public ReviewServices(AppDbContext context, IMapper mapper, IUserServices userService) : base(context)
        {
            _mapper = mapper;
            _context = context;
            _userService = userService;
        }

        public async Task<DisplayReviewViewModel> AddReviews(CreateReviewViewModel review, long userId)
        {
            if (!review.ProductId.HasValue )
            {
                throw new ArgumentException("you should write a comment!");
            }

            var re = _mapper.Map<Reviews>(review);

            re.UserId = userId;
            re.CreateAt = DateTime.UtcNow;
            re.IsApproved = false;

            _context.reviews.Add(re);
            _context.SaveChanges();


            var displayModel = _mapper.Map<DisplayReviewViewModel>(re);
            var user = _userService.GetUserById(userId);

            if (user != null)
            {
                displayModel.UserName = user.UserName;
                displayModel.Avatar = user.Avatar;
            }

            return displayModel;
        }

        public async Task<bool> ApprovedComment(long ReviewId, bool isApproved)
        {
            var review = _context.reviews.FirstOrDefault(r => r.Id == ReviewId);

            if (review == null)
                return false;

            review.IsApproved = isApproved;

            
            _context.reviews.Update(review);
            await SaveChanges();

            return true;
        }

        public async Task<bool> DeleteReview(long Id)
        {
            var review = await _context.reviews.FindAsync(Id);


            if (review == null)
            {
                return false;
            }


            _context.reviews.Remove(review);


            await _context.SaveChangesAsync();

            return true;
        }

        public async Task EditReview(DisplayReviewViewModel review)
        {
            var rev = _mapper.Map<DisplayReviewViewModel, Reviews>(review);
            EditEntity(rev);
            await SaveChanges();
        }

        public IEnumerable<DisplayReviewViewModel> GetAllReviews()
        {
            var reviews = _mapper.Map<IEnumerable<Reviews>, IEnumerable<DisplayReviewViewModel>>(GetAll());
            return reviews;
        }

        public double GetAvarageRating(long productId)
        {
            var reviews = _context.reviews.Where(r => r.ProductId == productId);

            if (!reviews.Any())
                return 0;

            return  reviews.Average(r => r.Rating);
        }

        public DisplayReviewViewModel GetReviewById(long Id)
        {
            var entity = GetEntityById(Id);
            return _mapper.Map<Reviews, DisplayReviewViewModel>(entity);
        }

        public IEnumerable<DisplayReviewViewModel> GetReviewsByProductId(long productId)
        {
            var review = _context.reviews.Include(r => r.User).Include(r => r.Replies).ThenInclude(reply => reply.User)
                .Where(r => r.ProductId == productId && r.ParentId == null).OrderByDescending(r => r.CreateAt).ToList();

            return _mapper.Map<IEnumerable<DisplayReviewViewModel>>(review);
        }

        public IEnumerable<DisplayReviewViewModel> GetReviewsByUserId(long userId)
        {
            var review = _mapper.Map<IEnumerable<Reviews>, IEnumerable<DisplayReviewViewModel>>(GetAll().Where(r => r.UserId == userId));
            return review;
        }
    }
}
