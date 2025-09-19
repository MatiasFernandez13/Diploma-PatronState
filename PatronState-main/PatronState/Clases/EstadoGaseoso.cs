using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronState
{
    public class EstadoGaseoso : IEstadoMateria
    {
        public string MostrarEstado()
        {
            return "El hielito está en estado GASEOSO.\nNo tiene forma ni volumen definido.";
        }

        public void CambiarEstado(ContextoMateria contexto)
        {
            contexto.SetEstado(new EstadoSolido());
        }
    }
}
