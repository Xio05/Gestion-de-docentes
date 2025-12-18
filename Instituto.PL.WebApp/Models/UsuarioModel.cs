using Instituto.BL.BC;
using Instituto.BL.BE;

namespace Instituto.PL.WebApp.Models
{
    public class UsuarioModel
    {
        private UsuarioBC usuarioBC = new UsuarioBC();
        
        public UsuarioBE Login(string correo, string password)
        {
            return usuarioBC.Login(correo, password);
        }

        public bool CrearUsuario(string correo, string password)
        {
            return usuarioBC.CrearUsuario(correo, password);
        }
    }
}