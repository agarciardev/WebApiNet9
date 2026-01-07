namespace Scholaria.Domain.Models;

public class CursoInstructor
{
    // Llave foránea para Curso
    public Guid? CursoId { get; set; }
    public Curso? Curso { get; set; }

    // Llave foránea para Instructor
    public Guid? InstructorId { get; set; }
    public Instructor? Instructor { get; set; }
}