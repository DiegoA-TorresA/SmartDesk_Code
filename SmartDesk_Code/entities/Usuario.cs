using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartDesk_Code.entities
{
    internal class Usuario
    {
        public int idUsuario { get; set; }
        public string Codigo { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Rol { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
    }
}
