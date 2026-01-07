namespace   Scholaria.Domain.Models;

/// <summary>
/// Representa una entidad base con un identificador único  
///</summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
}