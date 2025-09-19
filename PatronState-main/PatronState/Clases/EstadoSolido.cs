using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronState
{
    public class EstadoSolido : IEstadoMateria
    {
        public string MostrarEstado()
        {
            return "El hielito está en estado SÓLIDO. \nTiene una forma y un volumen definido.";
        }

        public void CambiarEstado(ContextoMateria contexto)
        {
            contexto.SetEstado(new EstadoLiquido());
        }
    }
}
