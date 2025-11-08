using AutoMapper;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.CourseCount, opt => opt.MapFrom(src => src.Courses.Count));

            CreateMap<CreateCategoryDto, Category>();
            CreateMap<UpdateCategoryDto, Category>();

            // Course mappings
            CreateMap<Course, CourseDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.Schedule,
                    opt => opt.MapFrom(src => src.CourseSchedule.Select(cs => new ScheduleDto
                    {
                        ScheduleId = cs.ScheduleId,
                        ScheduleDate = cs.ScheduleDate
                    }).ToList()));

            CreateMap<CreateCourseDto, Course>()
                .ForMember(dest => dest.CourseSchedule, opt => opt.Ignore());
            CreateMap<UpdateCourseDto, Course>();


            // user mappings
            // Mapping untuk Read (User -> UserDto)
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.UserRoleId, opt => opt.MapFrom(src => src.UserRoleId))
                // Pastikan UserRole tidak null sebelum mengakses Role
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.UserRole != null ? src.UserRole.Role : "N/A"));

            // Mapping untuk Create (CreateUserDto -> User)
            CreateMap<CreateUserDto, User>();

            // Mapping untuk Update (UpdateUserDto -> User)
            CreateMap<UpdateUserDto, User>();


            // Payment Method mappings
            CreateMap<PaymentMethod, PaymentMethodDto>();
            CreateMap<CreatePaymentMethodDto, PaymentMethod>();
            CreateMap<UpdatePaymentMethodDto, PaymentMethod>()
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));


        }
    }
}
