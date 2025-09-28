using BusinessObject.Models;
using DataAccess;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OData;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Net.Http.Headers;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Microsoft.OpenApi.Models;
using Repositories;
using Repositories.Impl;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text;
using TalkoAPI.Hubs;
using TalkoAPI.Services;

namespace TalkoAPI
{
    public class Program {
        public static void Main(string[] args) {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<IChatRepository, ChatRepository>();
            builder.Services.AddScoped<IMessageRepository, MessageRepository>();
            builder.Services.AddScoped<IMessageStatusRepository, MessageStatusRepository>();
            builder.Services.AddScoped<IContactRepository, ContactRepository>();
            builder.Services.AddScoped<MessageDAO>();
            builder.Services.AddScoped<ContactDAO>();
            builder.Services.AddScoped<UserDAO>();
            builder.Services.AddDbContext<TalkoContext>();

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
            builder.Services.AddTransient<IEmailService, EmailService>();
            builder.Services.AddMemoryCache();


            builder.Services.AddSignalR();
            builder.Services.Configure<CloudinarySettings>(builder.Configuration.GetSection("CloudinarySettings"));
            builder.Services.AddSingleton<CloudinaryService>();



            builder.Services.AddControllers(options => {
                options.OutputFormatters.Add(new CsvMediaFormatter());
                options.FormatterMappings.SetMediaTypeMappingForFormat(
                    "csv", MediaTypeHeaderValue.Parse("text/csv"));
            }).AddOData(option => option.Select().Filter().OrderBy().Count().SetMaxTop(100)
            .AddRouteComponents("odata", GetEdmModel())).AddXmlDataContractSerializerFormatters();


            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt => {
                opt.TokenValidationParameters = new TokenValidationParameters {
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"])),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true
                };
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    policy => policy.AllowAnyOrigin()
                                    .AllowAnyMethod()
                                    .AllowAnyHeader());
            });


            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                c.OperationFilter<AddResponseHeadersFilter>();
            });

            var app = builder.Build();
            app.MapHub<ChatHub>("/chatHub");

            app.UseCors("AllowAll");

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();

            if (app.Environment.IsDevelopment()) {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.MapControllers();

            app.Run();
        }
        public class AddResponseHeadersFilter : IOperationFilter {
            public void Apply(OpenApiOperation operation, OperationFilterContext context) {
                if (operation.Responses.ContainsKey("200")) {
                    operation.Responses["200"].Content.Add(
                        "text/csv",
                        new OpenApiMediaType {
                            Schema = new OpenApiSchema { Type = "string", Format = "binary" }
                        });
                }
            }
        }


        public static IEdmModel GetEdmModel() {
            ODataConventionModelBuilder modelBuilder = new ODataConventionModelBuilder();
            modelBuilder.EntitySet<Message>("Messages");
            return modelBuilder.GetEdmModel();
        }
    }

    
}
