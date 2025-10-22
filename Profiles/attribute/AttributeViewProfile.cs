using AutoMapper;
using project_ecommers.DTO;
using project_ecommers.Model;

namespace project_ecommers.Profiles.attribute
{
    public class AttributeViewProfile : Profile
    {
        public AttributeViewProfile() {
            CreateMap<AttributeModel, AttributeView>();
             
        }
    }
}
