using AutoMapper;
using ClinicManagementSystem.DTOs.Clinic;
using ClinicManagementSystem.DTOs.Doctor;
using ClinicManagementSystem.Entities;

namespace ClinicManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<UpdateClinicStatusDto, Clinic>();

            CreateMap<Doctor, DoctorDto>()
                     .ForMember(D=>D.Title, opt => opt.MapFrom(S=>S.Title.ToString()))
                     .ForMember(D=>D.ClinicName, opt => opt.MapFrom(S=>S.clinic.Name));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>()
                     .ForMember(D => D.Title, opt => opt.MapFrom(S => S.Title.ToString()));
        }
    }
}
