namespace VehiculosAPI.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public int Modelo { get; set; }
        public bool Activo { get; set; }
    }
}
