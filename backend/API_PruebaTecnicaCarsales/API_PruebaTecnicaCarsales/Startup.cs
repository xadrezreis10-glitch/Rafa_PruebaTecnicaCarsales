using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API_PruebaTecnicaCarsales
{

    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // 🔹 Configuración de servicios
        public void ConfigureServices(IServiceCollection services)
        {
            // Controladores
            services.AddControllers();

            // Cliente HTTP (para consumir APIs externas)
            services.AddHttpClient();

            // Swagger (documentación automática)
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "API_PruebaTecnicaCarsales",
                    Version = "v1",
                    Description = "API simple para obtener episodios desde la Rick & Morty API"
                });
            });

            // 🔹 Habilitar CORS para cualquier origen, método y header
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });
        }

        // 🔹 Configuración del pipeline HTTP
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                // Swagger disponible en /swagger
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API_PruebaTecnicaCarsales v1");
                    c.RoutePrefix = "swagger"; // URL manual: /swagger
                });
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            // 🔹 Aplicar política de CORS
            app.UseCors("AllowAll");

            app.UseAuthorization();

            // 🔹 Servir archivos estáticos (Angular)
            app.UseStaticFiles();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                // 🔹 Si la ruta no es API ni Swagger, servir Angular
                endpoints.MapFallbackToFile("index.html");
            });
        }
    }


    //public class Startup
    //{
    //    public Startup(IConfiguration configuration)
    //    {
    //        Configuration = configuration;
    //    }

    //    public IConfiguration Configuration { get; }

    //    // Se ejecuta al iniciar la app
    //    public void ConfigureServices(IServiceCollection services)
    //    {
    //        // Controladores
    //        services.AddControllers();

    //        // Cliente HTTP (para consumir APIs externas)
    //        services.AddHttpClient();

    //        // Swagger (documentación automática)
    //        services.AddSwaggerGen(c =>
    //        {
    //            c.SwaggerDoc("v1", new OpenApiInfo
    //            {
    //                Title = "API_PruebaTecnicaCarsales",
    //                Version = "v1",
    //                Description = "API simple para obtener episodios desde la Rick & Morty API"
    //            });
    //        });

    //        services.AddCors(options =>
    //        {
    //            options.AddPolicy("AllowAll", builder =>
    //            {
    //                builder
    //                    .AllowAnyOrigin()   // Permite cualquier dominio
    //                    .AllowAnyMethod()   // Permite GET, POST, PUT, DELETE, etc.
    //                    .AllowAnyHeader();  // Permite cualquier header
    //            });
    //        });
    //    }

    //    // Configuración del pipeline HTTP
    //    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    //    {
    //        if (env.IsDevelopment())
    //        {
    //            app.UseDeveloperExceptionPage();

    //            // Swagger seguirá disponible en /swagger
    //            app.UseSwagger();
    //            app.UseSwaggerUI(c =>
    //            {
    //                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API_PruebaTecnicaCarsales v1");
    //                c.RoutePrefix = "swagger"; // ahora se abre manualmente en /swagger
    //            });
    //        }

    //        app.UseHttpsRedirection();
    //        app.UseRouting();
    //        app.UseAuthorization();

    //        // 🔥 Servir archivos estáticos (Angular)
    //        app.UseStaticFiles();

    //        app.UseEndpoints(endpoints =>
    //        {
    //            endpoints.MapControllers();

    //            // 🔥 Si la ruta no es API ni Swagger, sirve Angular
    //            endpoints.MapFallbackToFile("index.html");
    //        });
    //    }
    //}
}

    //public class Startup
    //{
    //    public Startup(IConfiguration configuration)
    //    {
    //        Configuration = configuration;
    //    }

    //    public IConfiguration Configuration { get; }

    //    // Se ejecuta al iniciar la app
    //    public void ConfigureServices(IServiceCollection services)
    //    {
    //        // Controladores
    //        services.AddControllers();

    //        // Cliente HTTP (para consumir APIs externas)
    //        services.AddHttpClient();

    //        // Swagger (documentación automática)
    //        services.AddSwaggerGen(c =>
    //        {
    //            c.SwaggerDoc("v1", new OpenApiInfo
    //            {
    //                Title = "API_PruebaTecnicaCarsales",
    //                Version = "v1",
    //                Description = "API simple para obtener episodios desde la Rick & Morty API"
    //            });
    //        });
    //    }

    //    // Configuración del pipeline HTTP
    //    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    //    {
    //        if (env.IsDevelopment())
    //        {
    //            app.UseDeveloperExceptionPage();
    //            app.UseSwagger();
    //            app.UseSwaggerUI(c =>
    //            {
    //                c.SwaggerEndpoint("/swagger/v1/swagger.json", "API_PruebaTecnicaCarsales v1");
    //                c.RoutePrefix = string.Empty; // Swagger se abre directamente en la raíz
    //            });
    //        }

    //        app.UseRouting();

    //        app.UseAuthorization();

    //        app.UseEndpoints(endpoints =>
    //        {
    //            endpoints.MapControllers();
    //        });
    //    }
//}

    //public class Startup
    //{
    //    public Startup(IConfiguration configuration)
    //    {
    //        Configuration = configuration;
    //    }

    //    public IConfiguration Configuration { get; }

    //    // This method gets called by the runtime. Use this method to add services to the container.

    //    public void ConfigureServices(IServiceCollection services)
    //    {

    //        services.AddControllers();
    //        services.AddSwaggerGen(c =>
    //        {
    //            c.SwaggerDoc("v1", new OpenApiInfo { Title = "API_PruebaTecnicaCarsales", Version = "v1" });
    //        });
    //    }

    //    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    //    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    //    {
    //        if (env.IsDevelopment())
    //        {
    //            app.UseDeveloperExceptionPage();
    //            app.UseSwagger();
    //            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "API_PruebaTecnicaCarsales v1"));
    //        }

    //        app.UseRouting();

    //        app.UseAuthorization();

    //        app.UseEndpoints(endpoints =>
    //        {
    //            endpoints.MapControllers();
    //        });
    //    }
    //}
//}
