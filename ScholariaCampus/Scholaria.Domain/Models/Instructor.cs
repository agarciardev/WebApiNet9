namespace   Scholaria.Domain.Models;
public class Instructor:BaseEntity
{
    public string? Nombre { get; set; }
    public string? Apellidos { get; set; }
    public string? Grado { get; set; }

    // Navegación inversa para Cursos
    public ICollection<Curso>? Cursos { get; set; }

    // Navegación inversa para CursoInstructores
    public ICollection<CursoInstructor>? CursoInstructores { get; set; }
}