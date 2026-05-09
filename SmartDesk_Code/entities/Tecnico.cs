using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDesk_Code.entities
{
    internal class Tecnico
    {
        public int idTecnico { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Especialidad { get; set; }
        public bool disponibilidad { get; set; }
    }
}
