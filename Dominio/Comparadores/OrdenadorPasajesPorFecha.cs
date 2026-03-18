using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Comparadores
{
    public class OrdenadorPasajesPorFecha : IComparer<Pasaje>
    {
        public int Compare(Pasaje x, Pasaje y)
        {
            return x.FechaVuelo.CompareTo(y.FechaVuelo);
        }
    }

}
