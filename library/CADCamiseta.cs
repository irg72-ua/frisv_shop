using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    public class CADCamiseta
    {
        public bool Create(ENCamiseta e);
        public bool Delete(ENCamiseta e);
        public bool Update(ENCamiseta e);
        public bool Read(ENCamiseta e);
        public bool AddToCart(ENCamiseta e);
        public bool DeleteFromCart(ENCamiseta e);
    }
}
