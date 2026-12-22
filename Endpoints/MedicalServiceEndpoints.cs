using Clinic.Features.MedicalServices.CreateMedicalService;
using Clinic.Features.MedicalServices.DeleteMedicalService;
using Clinic.Features.MedicalServices.GetMedicalServiceById;
using Clinic.Features.MedicalServices.GetMedicalServices;
using Clinic.Features.MedicalServices.UpdateMedicalService;

namespace Clinic.Endpoints
{
    public static class MedicalServiceEndpoints
    {
        public static void AddMedicalServiceHandlers(this IServiceCollection services)
        {
            services.AddScoped<CreateMedicalServiceHandler>();
            services.AddScoped<GetMedicalServicesHandler>();
            services.AddScoped<GetMedicalServiceByIdHandler>();
            services.AddScoped<UpdateMedicalServiceHandler>();
            services.AddScoped<DeleteMedicalServiceHandler>();
        }

        public static void MapMedicalServiceEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/medical-services").WithTags("MedicalServices");

            CreateMedicalServiceEndpoint.Map(group);
            GetMedicalServicesEndpoint.Map(group);
            GetMedicalServiceByIdEndpoint.Map(group);
            DeleteMedicalServiceEndpoint.Map(group);
            UpdateMedicalServiceEndpoint.Map(group);
        }
    }
}
