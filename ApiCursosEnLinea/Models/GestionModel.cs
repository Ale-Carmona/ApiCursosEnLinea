namespace ApiCursosEnLinea.Models
{
    public class GestionModel
    {
        public int Id { get; set; }
        public string? NombreCurso { get; set; }
        public string? Instructor { get; set; }
        public int DuracionHoras { get; set; }
        public string? Nivel { get; set; }
        public decimal Costo { get; set; }
        public int CupoDisponible { get; set; }
    }
}
