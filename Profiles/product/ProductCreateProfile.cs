using AutoMapper;
using project_ecommers.DTO;
using project_ecommers.Helper;
using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace project_ecommers.Profiles.product
{
    public class ProductCreateProfile : Profile
    {
        public ProductCreateProfile()
        {

            // ===========================
            // ===========================
            // CREATE: ProductView -> ProductModel
            // ===========================
            // Mapping ProductView (DTO) → ProductModel (Entity)
            CreateMap<ProductView, ProductModel>()
                .ForMember(dest => dest.created_at, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.update_at, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.ProductAttributeValues, opt => opt.MapFrom(src => src.Attributes))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember, ctx) =>
                    ShouldMapHelper.ShouldMap(srcMember)));

                
            //// 2️⃣ ProductModel -> ProductView
            //CreateMap<ProductModel, ProductView>()
            //    .ForMember(dest => dest.productAttributeValues,
            //        opt => opt.MapFrom(src => SerializeAttributesHelper.SerializeAttributes(src.Attributes)))
            //    .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src => src.MainImage))
            //    .ForMember(dest => dest.secondaryImage, opt => opt.MapFrom(src => src.secondaryImage))
            //    .ForMember(dest => dest.PublicIdImageMain, opt => opt.MapFrom(src => src.PublicIdImageMain))
            //    .ForMember(dest => dest.PublicIdImageSecondary, opt => opt.MapFrom(src => src.PublicIdImageSecondary))
            //    .ForMember(dest => dest.ids, opt => opt.MapFrom(src => src.idImages))
            //    .ForMember(dest => dest.ViewProductImages, opt => opt.Ignore())
            //    .ForMember(dest => dest.Attributes, opt => opt.Ignore()); // nếu muốn map, phải tạo map riêng Model <-> View

        }

      
    }
}
