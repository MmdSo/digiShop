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

namespace DigiShop.Core.Services.Products.DownloadTokensServices
{
    public class DownloadTokenServices : GenericRepository<DownloadToken>, IDownloadTokenServices
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public DownloadTokenServices(AppDbContext context , IMapper mapper) : base(context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<long> AddTokens(DownloadTokenViewModel token)
        {
            var tok = _mapper.Map<DownloadTokenViewModel , DownloadToken>(token);
            await AddEntity(tok);
            await SaveChanges();

            return tok.Id;
        }

        public async Task DeleteToken(long Id)
        {
            var token = GetTokenById(Id);

            var tok = _mapper.Map<DownloadToken>(token);
            tok.IsDeleted = true;

            EditEntity(tok);
            await SaveChanges();
        }

        public async Task EditToken(DownloadTokenViewModel token)
        {
            var tok = _mapper.Map<DownloadTokenViewModel, DownloadToken>(token);
            EditEntity(tok);
            await SaveChanges();
        }

        public async Task<string> GenerateToken(long productId, TimeSpan validFor, long userId)
        {
            var tokenValue = Guid.NewGuid().ToString("N");

            var entity = new DownloadToken
            {
                UserId = userId,
                Token = tokenValue,
                ProductFileId = productId,
                ExpireAt = DateTime.UtcNow.Add(validFor),
                IsUsed = false,
                DateCreated = DateTime.UtcNow
            };

            await AddEntity(entity);
            await SaveChanges();

            return tokenValue;
        }

        public IEnumerable<DownloadTokenViewModel> GetAllTokens()
        {
            var token = _mapper.Map<IEnumerable<DownloadToken>, IEnumerable<DownloadTokenViewModel>>(GetAll());
            return token;
        }

        public DownloadTokenViewModel GetTokenById(long Id)
        {
           var token = _mapper.Map<DownloadToken , DownloadTokenViewModel>(GetEntityById(Id));

            return token;
        }

        public async Task<DownloadTokenViewModel> GetTokenByValue(string token)
        {
            var tok = _mapper.Map<DownloadToken , DownloadTokenViewModel>(GetAll().FirstOrDefault(t => t.Token == token));
            return tok;
        }

        public async Task<IEnumerable<DownloadTokenViewModel>> GetTokensByProductId(long productId)
        {
            var token = _mapper.Map<IEnumerable<DownloadToken>, IEnumerable<DownloadTokenViewModel>>(GetAll().Where(p => p.ProductFileId == productId));
            return token;
        }

        public async Task InvalidateToken(string token)
        {
            var entity =  _context.Set<DownloadToken>().FirstOrDefault(t => t.Token == token);

            if (entity != null)
            {
                entity.IsUsed = true;
                EditEntity(entity);
                await SaveChanges();
         
            }
            
        }

        public async Task<bool> IsValidToken(string token)
        {
            var entity =  _context.Set<DownloadToken>().FirstOrDefault(t => t.Token == token);

            if (entity == null) 
                return false;

            return entity.ExpireAt > DateTime.UtcNow && !entity.IsUsed;
        }

        public async Task RemoveExpiredTokens()
        {
            var expiredTokens =  _context.Set<DownloadToken>().Where(t => t.ExpireAt <= DateTime.UtcNow || t.IsUsed).ToList();

            if (expiredTokens.Any())
            {
                foreach (var token in expiredTokens)
                {
                    DeleteEntity(token);
                }
                await SaveChanges();
            }
        }
    }
}
