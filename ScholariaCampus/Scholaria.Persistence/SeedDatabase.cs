using System.Collections.Frozen;
using System.Security.Claims;
using Bogus.Extensions.UnitedKingdom;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Scholaria.Domain.Models;
using Scholaria.Persistence.Configuration;
using Scholaria.Persistence.Models;

namespace Scholaria.Persistence;

public static class SeedDatabase
{
     public static async Task SeedRolesUsersAsync(
        UserManager<AppUser> userManager, 
        RoleManager<IdentityRole> roleManager,
        ILogger? logger,
        CancellationToken cancellationToken
        )
    {
       try
       {
         
            //Validar que no existan usuarios
            if (userManager.Users.Any()) return;

                //Definir los usuarios y roles iniciales
                var adminId = Guid.NewGuid().ToString();
                var clientId = Guid.NewGuid().ToString();


                //Definir los roles
                var rolAdmin = new IdentityRole
                {
                    Id = adminId,
                    Name = CustomRoles.ADMIN,
                    NormalizedName = CustomRoles.ADMIN.ToUpperInvariant()
                };

                var rolCliente = new IdentityRole
                {
                    Id = clientId,
                    Name = CustomRoles.CLIENTE,
                    NormalizedName = CustomRoles.CLIENTE.ToUpperInvariant()
                };

            //Validar que no existan roles
            if (! await roleManager.RoleExistsAsync(CustomRoles.ADMIN))
            {
                //Crear los roles
                await roleManager.CreateAsync(rolAdmin);
            }

            if(!await roleManager.RoleExistsAsync(CustomRoles.CLIENTE))
            {
                await roleManager.CreateAsync(rolCliente);
            }

        
            var userAdmin = new AppUser
            {
                UserName = "administrador",
                Email = "aj.garciar89@gmail.com",
                NombreCompleto = "Administrador del Sistema",
            };

            await userManager.CreateAsync(userAdmin, "Admin123$");

            var userCliente = new AppUser
            {
                UserName = "cliente",
                Email = "cliente@scholaria.com",
                NombreCompleto = "Cliente del Sistema",
            };

            await userManager.CreateAsync(userCliente, "Cliente123$");

            //Asignar roles a los usuarios
            await userManager.AddToRoleAsync(userAdmin, CustomRoles.ADMIN);
            await userManager.AddToRoleAsync(userCliente, CustomRoles.CLIENTE);

            //Agregar a cada rol sus respectivos claims

            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.CURSO_READ));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.CURSO_CREATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.CURSO_UPDATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.CURSO_DELETE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.INSTRUCTOR_CREATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.INSTRUCTOR_READ));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES   , PolicyMaster.INSTRUCTOR_UPDATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.INSTRUCTOR_DELETE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_CREATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_READ));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_UPDATE));
            await roleManager.AddClaimAsync(rolAdmin, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_DELETE));

            //Claims para el rol de cliente
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.CURSO_READ));
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.INSTRUCTOR_READ));
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_CREATE));
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_READ));
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_UPDATE));
            await roleManager.AddClaimAsync(rolCliente, new Claim(CustomClaims.POLICIES, PolicyMaster.COMENTARIO_DELETE));

       }
       catch (Exception ex)
       {
            logger?.LogWarning(ex, "Falló el proceso de Identity seed.");
       }
    }

    public static async Task SeedPreciosAsync(
        ApplicationDbContext context, 
        ILogger? logger,
        CancellationToken cancellationToken
        )
    {
       try
       {
        //Validamos que exista la tabla de precios y que no tenga datos. Si no existe o tiene datos, no hacemos nada
            if(context.Precios is null || context.Precios.Any()) return;

        //Buscamos datos del archivo JSON
        var preciosJson = GetJsonFile("precios.json");

        //Deserializamos los datos
        var precios = JsonConvert.DeserializeObject<List<Precio>>(preciosJson);

        //Validamos que existan datos
        if(precios is null || precios?.Any() == false) return;

        //Agregamos los datos a la base de datos
        context.Precios.AddRange(precios!);
        await context.SaveChangesAsync(cancellationToken);

       }
       catch (Exception ex)
       {
            logger?.LogWarning(ex, "No se pudieron sembrar los precios en la base de datos.");
       }
    }


    public static async Task SeedInstructoresAsync(
        ApplicationDbContext context, 
        ILogger? logger,
        CancellationToken cancellationToken
        )
    {
       try
       {
        //Validamos que exista la tabla de precios y que no tenga datos. Si no existe o tiene datos, no hacemos nada
            if(context.Instructores is null || context.Instructores.Any()) return;

        //Buscamos datos del archivo JSON
        var json = GetJsonFile("instructores.json");

        //Deserializamos los datos
        var instructors = JsonConvert.DeserializeObject<List<Instructor>>(json);

        //Validamos que existan datos
        if(instructors is null || instructors?.Any() == false) return;

        //Agregamos los datos a la base de datos
        context.Instructores.AddRange(instructors!);
        await context.SaveChangesAsync(cancellationToken);

       }
       catch (Exception ex)
       {
            logger?.LogWarning(ex, "No se pudieron sembrar los instructores en la base de datos.");
       }
    }



public static async Task SeedCursosAsync(
        ApplicationDbContext context, 
        ILogger? logger,
        CancellationToken cancellationToken
        )
    {
       try
       {
        //Validamos que exista la tabla de cursos y que no tenga datos. Si no existe o tiene datos, no hacemos nada
            if(context.Cursos is null || context.Cursos.Any()) return;

        //Buscamos datos del archivo JSON
        var cursosJson = GetJsonFile("cursos.json");

        //Deserializamos los datos
       // var cursos = JsonConvert.DeserializeObject<List<Curso>>(cursosJson);

        //Obtenemos los instructores y precios para asignarlos a los cursos
        var instructores = context.Instructores!.ToFrozenDictionary(i => i.Id, i => i);
        var precios = context.Precios!.ToFrozenDictionary(p => p.Id, p => p);

            //Deserializamos manualmente debido a que necesitamos asignar las relaciones y no se pueden hacer directamente desde JSON
            var arrCursos = JArray.Parse(cursosJson!);
            var cursosDb = new List<Curso>();

            foreach(var obj in arrCursos)
            {
                var idString = obj["Id"]?.ToString();
                if(!Guid.TryParse(idString, out var cursoId))
                    cursoId = Guid.NewGuid();

                var titulo = obj["Titulo"]?.ToString();
                var descripcion = obj["Descripcion"]?.ToString();

                DateTime? fechaPublicacion = null;
                var fechaPublicacionString = obj["FechaPublicacion"]?.ToString();
                if(!string.IsNullOrWhiteSpace(fechaPublicacionString) &&
                   DateTime.TryParse(fechaPublicacionString, out var fecha))
                {
                    fechaPublicacion = fecha;
                }

                var curso = new Curso
                {
                    Id = cursoId,
                    Titulo = titulo!,
                    Descripcion = descripcion!,
                    FechaPblicacion = fechaPublicacion,
                    Calificaciones = new List<Calificacion>(),
                    Precios = new List<Precio>(),
                    CursoPrecios = new List<CursoPrecio>(),
                    Instructores = new List<Instructor>(),
                    CursoInstructores = new List<CursoInstructor>(),
                    Photos = new List<Photo>()
                };

                //Asignamos los preicios
                if(obj["Precios"] is JArray preciosArray)
                {

                    if(preciosArray != null)
                    {
                        foreach(var pId in preciosArray)
                        {
                            //Convertimos el id a String y luego a Guid
                            var idt = new Guid(pId.ToString()!);

                            //Buscamos el precio en el diccionario
                            if(precios.TryGetValue(idt, out var precio))
                            {
                                //Asignamos el precio al curso
                                curso.Precios.Add(precio);
                            }
                        }
                    }
                }

                //Asignamos los instructores
                if(obj["Instructores"] is JArray instructoresArray)
                {

                    if(instructoresArray != null)
                    {
                        foreach(var iId in instructoresArray)
                        {
                            //Convertimos el id a String y luego a Guid
                            var idt = new Guid(iId.ToString()!);

                            //Buscamos el instructor en el diccionario
                            if(instructores.TryGetValue(idt, out var instructor))
                            {
                                //Asignamos el instructor al curso
                                curso.Instructores.Add(instructor);
                            }
                        }
                    }
                }

                //Agregamos el curso a la lista final               
                cursosDb.Add(curso);
            }

        //Validamos que existan datos
        if(cursosDb?.Any() == false) return;

        //Agregamos los datos a la base de datos
        await context.Cursos.AddRangeAsync(cursosDb!);
        await context.SaveChangesAsync(cancellationToken);

       }
       catch (Exception ex)
       {
            logger?.LogWarning(ex, "No se pudieron sembrar los cursos  en la base de datos.");
       }
    }



    public static async Task SeedCalificacionesAsync(
        ApplicationDbContext context, 
        ILogger? logger,
        CancellationToken cancellationToken
        )
    {
       try
       {
        //Validamos que exista la tabla de calificaciones y que no tenga datos. Si no existe o tiene datos, no hacemos nada
            if(context.Calificaciones is null || context.Calificaciones.Any()) return;

        //Buscamos datos del archivo JSON
        var calificacionesJson = GetJsonFile("calificaciones.json");

        //Deserializamos los datos
        var calificaciones = JsonConvert.DeserializeObject<List<Calificacion>>(calificacionesJson);

        //Validamos que existan datos
        if(calificaciones is null || calificaciones.Any() == false) return;

        //Limpiar calificaciones
        foreach(var cal in calificaciones!)
        {
            cal.Curso = null;
        }


        //Agregamos los datos a la base de datos
        context.Calificaciones.AddRange(calificaciones!);
        await context.SaveChangesAsync(cancellationToken);

       }
       catch (Exception ex)
       {
            logger?.LogWarning(ex, "No se pudieron sembrar los precios en la base de datos.");
       }
    }


//Metodo para leer el archivo JSON 
    private static string GetJsonFile(string relativePath)
    {
       // var basePath = AppContext.BaseDirectory;
        var fullPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "ScholariaCampus",
            "Scholaria.Persistence", 
            "SeedData", 
            relativePath);


        var desdeBin = Path.Combine(
            AppContext.BaseDirectory,
            "SeedData", 
            relativePath);

        if(File.Exists(desdeBin))
            return File.ReadAllText(desdeBin);

        if(!File.Exists(fullPath)) 
            return File.ReadAllText(fullPath);

        return null!;

    }


}