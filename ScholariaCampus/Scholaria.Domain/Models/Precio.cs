namespace Scholaria.Domain.Models;
public class Precio:BaseEntity
{
    public string? Nombre { get; set; }
    public decimal PrecioActual { get; set; }
    public decimal PrecioPromocion { get; set; }

    // Navegación inversa para Cursos
    public ICollection<Curso>? Cursos { get; set; }

    // Navegación inversa para CursoPrecios
    public ICollection<CursoPrecio>? CursoPrecios { get; set; }
}