using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instituto.BL.BE
{
    public class AlumnoBE
    {
        public int AlumnoID { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public int? EstadoID { get; set; }

        public EstadoBE Estado { get; set; }
    }
}
