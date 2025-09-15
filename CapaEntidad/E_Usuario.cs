using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class E_Usuario
    {
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string UsuarioLogin { get; set; }
        public string Contraseña { get; set; }
        public string RolUsuario { get; set; } //cliente o administrador


    }
}
