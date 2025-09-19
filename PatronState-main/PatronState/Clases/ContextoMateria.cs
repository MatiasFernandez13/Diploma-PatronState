using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatronState
{
    public class ContextoMateria
    {
        public IEstadoMateria Estado;

        public ContextoMateria(IEstadoMateria estadoInicial)
        {
            Estado = estadoInicial;
        }

        public void SetEstado(IEstadoMateria nuevoEstado)
        {
            Estado = nuevoEstado;
        }

        public string MostrarEstado()
        {
            return Estado.MostrarEstado();
        }

        public void CambiarEstado()
        {
            Estado.CambiarEstado(this);
        }
    }
}
