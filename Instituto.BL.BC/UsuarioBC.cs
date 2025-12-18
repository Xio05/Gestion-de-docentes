using Instituto.BL.BE;
using Instituto.DL.DALC;

namespace Instituto.BL.BC
{
    public class UsuarioBC
    {
        private UsuarioDALC usuarioDALC = new UsuarioDALC();
        
        public UsuarioBE Login(string correo, string password)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
                return null;
                
            return usuarioDALC.Login(correo, password);
        }

        public bool CrearUsuario(string correo, string password)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(password))
                return false;
                
            return usuarioDALC.CrearUsuario(correo, password);
        }
    }
}