namespace Scholaria.Domain.Models;

public class Photo : BaseEntity
{
    public string? Url { get; set; }
    public string? Descripcion { get; set; }
    public Guid? CursoId { get; set; }
    public Curso? Curso { get; set; }
}