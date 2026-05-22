namespace ProyectoMVC.Models
{
    public class Reparacion
    {
        public int Id { get; set; }

        public string Descripcion { get; set; }

        public string Fecha { get; set; }

        public string Hora { get; set; }

        public double Coste { get; set; }

        public string Garantia { get; set; }
    }
}
