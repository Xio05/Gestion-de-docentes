namespace Instituto.BL.BE
{
    public class DocenteBE
    {
        public int DocenteID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Especialidad { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public int? EstadoID { get; set; }
        public EstadoBE Estado { get; set; }
        public string CursosAsignados { get; set; }
    }
}
