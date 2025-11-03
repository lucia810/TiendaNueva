namespace TiendaNueva.Models;

public class Cliente
{
    public string Nombre { get; set; }
    public string Apellidos { get; set; }
    public string Ciudad { get; set; }
    public string Correo { get; set; }
    public string Comentarios { get; set; }
    public bool EsVIP { get; set; }

    public string Reseña { get; set; }
    public int Estrellas { get; set; }

    public string NombreCompleto => $"{Nombre} {Apellidos}";

    // ✅ Propiedad calculada para mostrar estrellas como texto
    public string EstrellasTexto => new string('★', Estrellas) + new string('☆', 5 - Estrellas);
}
