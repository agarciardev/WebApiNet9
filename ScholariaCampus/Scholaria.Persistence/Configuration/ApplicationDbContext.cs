using Bogus;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Scholaria.Domain.Models;
using Scholaria.Persistence.Models;

namespace Scholaria.Persistence.Configuration;

public class ApplicationDbContext:IdentityDbContext<AppUser>
{
    //Definimos los DbSet para cada una de las entidades

    public DbSet<Curso>? Cursos { get; set; }
    public DbSet<Instructor>? Instructores { get; set; }
    public DbSet<CursoInstructor>? CursoInstructores { get; set; }
    public DbSet<Precio>? Precios { get; set; }
    public DbSet<CursoPrecio>? CursoPrecios { get; set; }
    public DbSet<Calificacion>? Calificaciones { get; set; }
    public DbSet<Photo>? Photos { get; set; }


    public ApplicationDbContext(){}

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=scholaria.db")
            .EnableDetailedErrors()
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .UseAsyncSeeding(async (context, status, cancellationToken) =>
            {

                var dbContext = (ApplicationDbContext)context; //Convertimos el contexto genérico a nuestro contexto específico
                var logger = context.GetService<ILogger<ApplicationDbContext>>(); //Obtenemos el logger
                
              try
              {
                //Llamamos al método de siembra de datos
                await SeedDatabase.SeedPreciosAsync(dbContext, logger, cancellationToken); 

                await SeedDatabase.SeedInstructoresAsync(dbContext, logger, cancellationToken);

                await SeedDatabase.SeedCursosAsync(dbContext, logger, cancellationToken);

                await SeedDatabase.SeedCalificacionesAsync(dbContext, logger, cancellationToken);
              }
              catch(Exception ex)
              {
                logger?.LogError(ex, "Error during async seeding.");
              }
            }); //HABILITAR SEMBRADO ASINCRONO
       // base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Add your model configuration here
        modelBuilder.Entity<Curso>().ToTable("cursos");
        modelBuilder.Entity<Instructor>().ToTable("Iinstructores");
        modelBuilder.Entity<CursoInstructor>().ToTable("curso_instructores");
        modelBuilder.Entity<Precio>().ToTable("precios").HasKey(p => p.Id);
        modelBuilder.Entity<CursoPrecio>().ToTable("curso_precios");
        modelBuilder.Entity<Calificacion>().ToTable("calificaciones");
        modelBuilder.Entity<Photo>().ToTable("imagenes");

        //Definimos cantidad de decimales para el precio
        modelBuilder.Entity<Precio>()
            .Property(p => p.PrecioActual)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Precio>()
            .Property(p => p.PrecioPromocion)
            .HasPrecision(10, 2);

        //Los strings siempre se autogeneran como nvarchar(max) en SQL Server
        //Deben mapearse para definir un tamaño maximo
        modelBuilder.Entity<Curso>()
            .Property(c => c.Titulo)
            .HasMaxLength(200)
            .IsRequired();
        
        modelBuilder.Entity<Instructor>()
            .Property(i => i.Nombre)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Instructor>()
            .Property(i => i.Apellidos)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();
        
        modelBuilder.Entity<Instructor>()
            .Property(i => i.Grado)
            .HasColumnType("varchar")
            .HasMaxLength(50);
        
        modelBuilder.Entity<Calificacion>()
            .Property(cal => cal.Comentario)
            .HasColumnType("varchar")
            .HasMaxLength(500);

        //Definimos las relaciones 1 a Muchos entre las entidades
        modelBuilder.Entity<Curso>()
            .HasMany(c => c.Photos)
            .WithOne(c => c.Curso)
            .HasForeignKey(p => p.CursoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade); //Delete en casacada 

        modelBuilder.Entity<Curso>()
            .HasMany(c => c.Calificaciones)
            .WithOne(cal => cal.Curso)
            .HasForeignKey(cal => cal.CursoId)
            .OnDelete(DeleteBehavior.Restrict); //Se elimina la llave primaria pero no las calificaciones
        
        //Relación muchos a muchos entre Curso e Instructor
        modelBuilder.Entity<Curso>()
            .HasMany(c => c.Precios)
            .WithMany(p => p.Cursos)
            .UsingEntity<CursoPrecio>(
                j => j
                    .HasOne(cp => cp.Precio)
                    .WithMany(p => p.CursoPrecios)
                    .HasForeignKey(cp => cp.PrecioId),
                j => j
                    .HasOne(cp => cp.Curso)
                    .WithMany(c => c.CursoPrecios)
                    .HasForeignKey(cp => cp.CursoId),
                j =>
                {
                    j.ToTable("curso_precios");
                    j.HasKey(t => new { t.CursoId, t.PrecioId });
                }
            );

        modelBuilder.Entity<Curso>()
            .HasMany(c => c.Instructores)
            .WithMany(i => i.Cursos)
            .UsingEntity<CursoInstructor>(
                j => j
                    .HasOne(ci => ci.Instructor)
                    .WithMany(i => i.CursoInstructores)
                    .HasForeignKey(ci => ci.InstructorId),
                j => j
                    .HasOne(ci => ci.Curso)
                    .WithMany(c => c.CursoInstructores)
                    .HasForeignKey(ci => ci.CursoId),
                j =>
                {
                    j.ToTable("curso_instructores");
                    j.HasKey(t => new { t.CursoId, t.InstructorId });
                }
            );

            //cargar datos de prueba Iniciales
            // modelBuilder.Entity<Curso>().HasData(GetDataMaster().Item1);
            // modelBuilder.Entity<Precio>().HasData(GetDataMaster().Item2);   
            // modelBuilder.Entity<Instructor>().HasData(GetDataMaster().Item3);

    }

    public Tuple<Curso[], Precio[], Instructor[]> GetDataMaster()
    {
        var cursos = new List<Curso>();
        var precios = new List<Precio>();

        var faker = new Faker();

            //Generar datos falsos para Cursos de forma dinamica usando Bogus y una iteración manual
        for (int i = 0; i < 15; i++)
        {
            var cursoId = Guid.NewGuid();
            cursos.Add(new Curso
            {     
                Id = cursoId,
                Titulo = faker.Commerce.ProductName(),
                Descripcion = faker.Commerce.ProductDescription(),
                FechaPblicacion = faker.Date.Past()
            });
        }

        var precioId = Guid.NewGuid();
        var precio = new Precio
        {
            Id = precioId,
            PrecioActual = 49.99m,
            PrecioPromocion = 19.99m
        };
        precios.Add(precio);

        //Generar datos falsos para Instructores de forma dinamica usando Bogus
        var fakerInstructor = new Faker<Instructor>()
            .RuleFor(i => i.Id, f => Guid.NewGuid())
            .RuleFor(i => i.Nombre, f => f.Name.FirstName())
            .RuleFor(i => i.Apellidos, f => f.Name.LastName())
            .RuleFor(i => i.Grado, f => f.Name.JobTitle());

        var instructores = fakerInstructor.Generate(10);;

        return Tuple.Create(cursos.ToArray(), precios.ToArray(), instructores.ToArray());
    }
}