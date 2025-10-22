using AutoMapper;
using project_ecommers.DTO;
using project_ecommers.Helper;
using project_ecommers.Model;
using StructuresOfClassFunction.DTO;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace project_ecommers.Profiles
{
    public class ProductUpdateProfile : Profile
    {
        public ProductUpdateProfile()
        {

            // ===========================
            // UPDATE (partial): ProductView -> ProductModel
            // ===========================
            CreateMap<ProductView, ProductModel>()
                .ForMember(dest => dest.created_at, opt => opt.Ignore()) // giữ nguyên created_at khi update
                .ForMember(dest => dest.update_at, opt => opt.MapFrom(_ => DateTime.Now))
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember, ctx) =>
                    ShouldMapHelper.ShouldMap(srcMember)));

           
        }

      
    }
}
