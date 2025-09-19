using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronState
{
    public class EstadoLiquido : IEstadoMateria
    {
        public string MostrarEstado()
        {
            return "El hielito está en estado LÍQUIDO. \nTiene volumen definido, pero no forma.";
        }

        public void CambiarEstado(ContextoMateria contexto)
        {
            contexto.SetEstado(new EstadoGaseoso());
        }
    }
}
