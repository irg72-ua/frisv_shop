using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.Excepciones
{
    public class UsuarioNoEncontradoException : Exception
    {
        public UsuarioNoEncontradoException(string email) : base($"No existe ningún usuario registrado con el email '{email}'.")
        {
            
        }
    }
    
    
}
