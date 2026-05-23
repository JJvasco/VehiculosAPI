namespace VehiculosAPI.DTOs
{
    public class VehiculoDto
    {
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public int Modelo { get; set; }
        public bool Activo { get; set; }
    }
}