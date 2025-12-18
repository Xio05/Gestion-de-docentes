using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instituto.BL.BE
{
    public class CursoBE
    {
        public int cursoID {  get; set; }
        public string cursoNombre { get; set; }
        public int cursoCreditos { get; set; }
        public DocenteBE docenteBE { get; set; }
        public EstadoBE estadoBE { get; set; }
    }
}
