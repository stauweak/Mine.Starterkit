using AutoMapper;
using $ext_safeprojectname$.Domain;
using $ext_safeprojectname$.Controllers.v1.Models;

namespace $ext_safeprojectname$.MapperProfiles
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            CreateMap<DomainEntity, DomainModel>();
            CreateMap<CreateDomainModel, DomainEntity > ();
        }
    }
}
