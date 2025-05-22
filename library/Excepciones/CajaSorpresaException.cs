using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.Excepciones
{
    public class CajaSorpresaException : Exception
    {
        public CajaSorpresaException(string mensaje) : base(mensaje)
        {
        }
    }
}
