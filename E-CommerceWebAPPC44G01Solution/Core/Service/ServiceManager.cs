using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DomainLayer.Contracts;
using DomianLayer.Contracts;
using DomianLayer.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServiceAbstraction;

namespace Service
{
    public class ServiceManager(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IBasketRepository _basketRepository,
        UserManager<ApplicationUser> _userManager,
        IConfiguration configuration,
        ICasheService casheService     // ✅ أضفنا الكاش سيرفيس هنا
    ) : IServiceManager
    {
        private readonly Lazy<IProductService> _LazyProductService =
           new(() => new ProductService(unitOfWork, mapper));

        private readonly Lazy<IBasketService> _LazyBasketService =
            new(() => new BasketService(_basketRepository, mapper));

        private readonly Lazy<IAuthenticationService> _LazyAthuenticationService =
            new(() => new AuthenticationService(_userManager, configuration, mapper));

        private readonly Lazy<IOrderService> _LazyOrderService =
            new(() => new OrderService(_basketRepository, mapper, unitOfWork));

        private readonly Lazy<IPaymentService> _LazyPaymentService =
            new(() => new PaymentService(configuration, _basketRepository, unitOfWork, mapper));

        //  هنا الإضافة الجديدة للكاش
        private readonly ICasheService _casheService = casheService;
        public ICasheService CasheService => _casheService;

        public IProductService ProductService => _LazyProductService.Value;
        public IBasketService BasketService => _LazyBasketService.Value;
        public IAuthenticationService AuthenticationService => _LazyAthuenticationService.Value;
        public IOrderService OrderService => _LazyOrderService.Value;
        public IPaymentService PaymentService => _LazyPaymentService.Value;
    }
}
