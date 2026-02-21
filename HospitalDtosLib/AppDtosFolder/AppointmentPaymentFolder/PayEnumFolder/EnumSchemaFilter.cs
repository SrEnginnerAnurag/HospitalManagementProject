using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentPaymentFolder.PayEnumFolder
{
    public class EnumSchemaFilter:ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (!context.Type.IsEnum) return;

            var enumNames = Enum.GetNames(context.Type);
            schema.Enum.Clear(); // Clear numeric values

            foreach (var name in enumNames)
            {
                schema.Enum.Add(new Microsoft.OpenApi.Any.OpenApiString(name));
            }

            schema.Type = "string";  // 👈 so Swagger shows dropdown
            schema.Format = null;
        }
    }
}
