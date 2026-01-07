namespace   Scholaria.Domain.Models;

public class CursoPrecio
{
    // Llave foránea para Curso
    public Guid? CursoId { get; set; }
    public Curso? Curso { get; set; }

    // Llave foránea para Precio
    public Guid? PrecioId { get; set; }
    public Precio? Precio { get; set; }
}