using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronState
{
    public interface IEstadoMateria
    {
        string MostrarEstado();
        void CambiarEstado(ContextoMateria contexto);
    }
}
