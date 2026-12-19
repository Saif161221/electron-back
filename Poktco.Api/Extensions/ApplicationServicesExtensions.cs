using MailKit;
using Microsoft.EntityFrameworkCore;
using Poktco.Api.Helpers;
using Poktco.Api.Services;
using Poktco.Core.DTOs.Payment;
using Poktco.Core.Interfaces;
using Poktco.Core.Models.Entites;
using Poktco.Core.Services;
using Poktco.Core.Services.Programe;
using Poktco.Core.Services.Programe.Admin;
using Poktco.Core.Services.Programe.user;
using Poktco.Repository.Data.Context;
using Poktco.Repository.Services;
using Poktco.Repository.Services.Programe;
using Poktco.Repository.Services.Programe.Admin;
using Poktco.Repository.Services.Programe.User;
using Poktco.Service;

namespace Poktco.Api.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient();

            services.AddAutoMapper(typeof(MappingProfile).Assembly);

            #region Mapping without Assembly
            //services.AddAutoMapper(
            //     typeof(AddressMappingProfile),
            //     typeof(BrandMappingProfile),
            //     typeof(CategoryMappingProfile),
            //     typeof(CouponMappingProfile),
            //     typeof(DeliveryMethodMappingProfile),
            //     typeof(DiscountMappingProfile),
            //     typeof(FavoriteMappingProfile),
            //     typeof(MappingProfile),
            //     typeof(OrderItemMappingProfile),
            //     typeof(OrderMappingProfile),
            //     typeof(PhoneNumberMappingProfile),
            //     typeof(ProductMappingProfile),
            //     typeof(ReviewMappingProfile),
            //     typeof(SliderImageMappingProfile),
            //     typeof(SliderMappingProfile),
            //     typeof(AppUserMappingProfile),
            //     typeof(CartMappingProfile)
            // );
            #endregion

            //// Add DbContext
            //services.AddDbContext<StoreContext>(options =>
            //    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            //           .EnableSensitiveDataLogging()
            //           .LogTo(Console.WriteLine));


            // Register Account & Authentication Services
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<ITokenService, TokenService>();

            // Register File Handling Service
            services.AddScoped<IFileService, FileService>();

            // Register Project Services 
            services.AddScoped<IAddressService, AddressService>();
            services.AddScoped<IPhoneNumberService, PhoneNumberService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ISliderService, SliderService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<ICouponService, CouponService>();
            services.AddScoped<IDeliveryMethodService, DeliveryMethodService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IFixedPageService, FixedPageService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IHyperPayService, HyperPayService>();
            services.AddScoped<IFooterService, FooterService>();
            services.AddScoped<IHelpServiceRepository, HelpServiceRepository>();
            services.Configure<HyperPaySettings>(
                  configuration.GetSection("HyperPay"));
           

            // Admin [ Register Project Services ]
            services.AddScoped<IAdminCategoryService, AdminCategoryService>();
            services.AddScoped<IAdminBrandService, AdminBrandService>();
            services.AddScoped<IAdminSliderService, AdminSliderService>();
            services.AddScoped<IAdminProductService, AdminProductService>();
            services.AddScoped<IAdminFavoriteService, AdminFavoriteService>();
            services.AddScoped<IAdminCouponService, AdminCouponService>();
            services.AddScoped<IAdminDeliveryMethodService, AdminDeliveryMethodService>();
            services.AddScoped<IAdminAccountService, AdminAccountService>();
            services.AddScoped<IAdminOrderService, AdminOrderService>();
            services.AddScoped<IAdminDashboardService, AdminDashboardService>();
            services.AddScoped<IAdminFixedPageService, AdminFixedPageService>();


            // user
            services.AddScoped<IUserCouponService, UserCouponService>();

            // Chatbot Services
            services.AddScoped<IChatIntentDetector, ChatIntentDetector>();
            services.AddScoped<IChatResponseBuilder, ChatResponseBuilder>();
            services.AddScoped<IChatbotHistoryService, ChatbotHistoryService>();
            services.AddSingleton<IAiSettingsService, AiSettingsService>();
            services.AddSingleton<IAiChatClient, AiChatClient>();
            services.AddScoped<IAiChatbotAgent, AiShoppingAgent>();
            services.AddScoped<IChatbotService, ChatbotService>();

            // AutoMapper - include chatbot profile
            services.AddAutoMapper(typeof(ChatbotMappingProfile).Assembly);

            return services;
        }
    }
}
