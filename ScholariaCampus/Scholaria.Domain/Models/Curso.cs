namespace Scholaria.Domain.Models;

public class Curso:BaseEntity
{
    public string? Titulo { get; set; }
    public string? Descripcion { get; set; }
    public DateTime? FechaPblicacion { get; set; }
    // Navegación inversa para Calificaciones
    public ICollection<Calificacion>? Calificaciones { get; set; }

    // Navegación inversa para Precios
    public ICollection<Precio>? Precios { get; set; }

    // Navegación inversa para CursoPrecios
    public ICollection<CursoPrecio>? CursoPrecios { get; set; }

    // Navegación inversa para Instructores
    public ICollection<Instructor>? Instructores { get; set; }

    // Navegación inversa para CursoInstructores
    public ICollection<CursoInstructor>? CursoInstructores { get; set; }

    // Navegación inversa para Photos
    public ICollection<Photo>? Photos { get; set; }
}