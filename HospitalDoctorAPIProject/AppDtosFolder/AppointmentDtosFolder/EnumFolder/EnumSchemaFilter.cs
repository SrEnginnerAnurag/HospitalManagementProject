using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HospitalApplicationAPIProject.AppDtosFolder.AppointmentDtosFolder.EnumFolder
{
    public class EnumSchemaFilter : ISchemaFilter
    {
        // ye class swageer per AppoinMentStatus enum ko as a string show karne ke liye hai. o by default integer hota hai  
        // Go in program.cs file and add this line in AddSwaggerGen(c => { }) method
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type.IsEnum)
            {
                schema.Enum.Clear();
                foreach (var name in Enum.GetNames(context.Type))
                {
                    schema.Enum.Add(new OpenApiString(name));
                }
            }
        }
    }
}
