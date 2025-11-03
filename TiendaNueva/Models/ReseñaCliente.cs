namespace TiendaNueva.Models;

    public class ReseñaCliente()
    {
        public string Autor { get; set; }
        public string Texto { get; set; }
        public int Estrellas { get; set; }
        public string ClienteCorreo { get; set; } // Para enlazar con el cliente
    }
