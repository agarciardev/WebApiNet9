namespace Scholaria.Domain.Models;
public class Calificacion:BaseEntity
{
    public string? Alumno { get; set; }
    public int? Puntaje { get; set; }
    public string? Comentario { get; set; }
    // Llave foránea para Curso
    public Guid CursoId { get; set; }
    public Curso? Curso { get; set; }
}