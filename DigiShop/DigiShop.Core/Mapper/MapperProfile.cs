using AutoMapper;
using DigiShop.Core.ViewModels.ProductViewModel;
using DigiShop.Core.ViewModels.RefreshTokenViewModel;
using DigiShop.Core.ViewModels.SaleViewModel;
using DigiShop.Core.ViewModels.SetingViewModel;
using DigiShop.Core.ViewModels.UsersViewModel;
using DigiShop.Data.Products;
using DigiShop.Data.RefreshTokens;
using DigiShop.Data.Sales;
using DigiShop.Data.Setting;
using DigiShop.Data.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigiShop.Core.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            #region Users
            CreateMap<User, UserViewModel>();
            CreateMap<UserViewModel , User>();

            CreateMap<LoginViewModel, User>();
            CreateMap<User , LoginViewModel>();

            CreateMap<RegisterViewModel, User>();
            CreateMap<User , RegisterViewModel>();

            CreateMap<ProfileViewModel, User>();
            CreateMap<User , ProfileViewModel>();

            CreateMap<User, ForgetPasswordViewModel>();
            CreateMap<ForgetPasswordViewModel , User>();

            CreateMap<User, ChangeEmailViewModel>();
            CreateMap<ChangeEmailViewModel, User>();

            CreateMap<User, ChangePasswordViewModel>();
            CreateMap<ChangePasswordViewModel , User>();

            CreateMap<Role , RoleViewModel>();
            CreateMap<RoleViewModel , Role>();

            CreateMap<Permissions , PermissionViewModel>();
            CreateMap<PermissionViewModel , Permissions>();

            #endregion

            #region product
            CreateMap<Product , ProductViewModel>();
            CreateMap<ProductViewModel , Product>();

            CreateMap<CreateReviewViewModel , Reviews>();
            CreateMap<DisplayReviewViewModel , Reviews>();
            CreateMap<Reviews , DisplayReviewViewModel>();

            CreateMap<ProductFile , ProductFileViewModel>();
            CreateMap<ProductFileViewModel , ProductFile>();

            CreateMap<Order , OrderViewModel>();
            CreateMap<OrderViewModel , Order>();

            CreateMap<OrderItems, OrderItemViewModel>();
            CreateMap<OrderItemViewModel, OrderItems>();

            CreateMap<AddOrderItemRequest, OrderItemViewModel>();
            CreateMap<OrderItemViewModel, AddOrderItemRequest>();

            CreateMap<DownloadToken , DownloadTokenViewModel>();
            CreateMap<DownloadTokenViewModel , DownloadToken>();

            CreateMap<DiscountCode , DiscountCodeViewModel>();
            CreateMap<DiscountCodeViewModel , DiscountCode>();

            CreateMap<Category , CategoryViewModel>();
            CreateMap<CategoryViewModel , Category>();
            #endregion

            #region sale
            CreateMap<Invoice , InvoiceViewModel>();
            CreateMap<InvoiceViewModel , Invoice>();
            #endregion

            #region TokenRefresh
            CreateMap<RefreshToken, TokenResponseViewModel>();
            CreateMap<TokenResponseViewModel, RefreshToken>();

            CreateMap<RefreshToken, TokenRequestViewmModel>();
            CreateMap<TokenRequestViewmModel, RefreshToken>();

            #endregion

            #region Settings
            CreateMap<Logo, LogoViewModel>();
            CreateMap<LogoViewModel, Logo>();

            CreateMap<AboutUs, AboutUsViewModel>();
            CreateMap<AboutUsViewModel, AboutUs>();
            #endregion
        }
    }
}
