using AutoMapper;
using project_ecommers.DTO;
using project_ecommers.Helper;
using project_ecommers.Model;

namespace project_ecommers.Profiles.product
{
    public class ProductViewProfile : Profile
    {
        public ProductViewProfile() {

            //CreateMap<ProductModel, ProductView>()
            //          .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src =>
            //              src.ProductImages.FirstOrDefault(i => i.IsMain) != null
            //                  ? src.ProductImages.FirstOrDefault(i => i.IsMain)!.ImageUrl
            //                  : null)) // ✅ tránh null reference
            //          .ForMember(dest => dest.secondaryImage, opt => opt.MapFrom(src =>
            //              src.ProductImages
            //                  .Where(i => !i.IsMain)
            //                  .Select(i => i.ImageUrl)
            //                  .ToArray())); // ✅ dest là string[]
            CreateMap<ProductAttributeValuesModel, ProductAttributeValuesView>();
            CreateMap<ProductModel, ProductView>()
                .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src => src.MainImage))
                .ForMember(dest => dest.secondaryImage, opt => opt.MapFrom(src => src.secondaryImage))
                .ForMember(dest => dest.PublicIdImageMain, opt => opt.MapFrom(src => src.PublicIdImageMain))
                .ForMember(dest => dest.PublicIdImageSecondary, opt => opt.MapFrom(src => src.PublicIdImageSecondary))
                .ForMember(dest => dest.ids, opt => opt.MapFrom(src => src.idImages))
                .ForMember(dest => dest.ViewProductImages, opt => opt.Ignore())
                   //.ForMember(dest => dest.productAttributeValues, opt => opt.MapFrom(src => src.Attributes));
                   .ForMember(dest => dest.productAttributeValues,
                      opt => opt.MapFrom(src => SerializeAttributesHelper.SerializeAttributes(src.Attributes)));


            //CreateMap<ViewProductImage, ProductImages>()
            //    .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
            //    .ForMember(dest => dest.PublicId, opt => opt.MapFrom(src => src.PublicId)) // ✅ map PublicId
            //    .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId))
            //    .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            //    .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now))
            //    .ReverseMap();
        }
    }
}
