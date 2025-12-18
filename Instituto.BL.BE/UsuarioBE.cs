namespace Instituto.BL.BE
{
    public class UsuarioBE
    {
        public int UsuarioID { get; set; }
        public string UsuarioCorreo { get; set; }
        public string UsuarioPassword { get; set; }
        public int? EstadoID { get; set; }
        public int? RolID { get; set; }
        public EstadoBE Estado { get; set; }
        public RolBE Rol { get; set; }
    }
}