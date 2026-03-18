using Dominio;
using Dominio.Interfaces;

namespace Dominio
{
    public class Ruta : IValidable
    {
        private int _idRuta;
        private static int s_ultIdRuta = 1;
        private Aeropuerto _aeropuertoSalida;
        private Aeropuerto _aeropuertoLlegada;
        private double _distancia;

        public Ruta(Aeropuerto aeropuertoSalida, Aeropuerto aeropuertoLlegada, double distancia)
        {
            _idRuta = s_ultIdRuta++;
            _aeropuertoSalida = aeropuertoSalida;
            _aeropuertoLlegada = aeropuertoLlegada;
            _distancia = distancia;
        }

        public int IdRuta
        {
            get { return _idRuta; }
        }

        public double Distancia
        {
            get { return _distancia; }
        }

        public Aeropuerto AeropuertoLlegada
        {
            get { return _aeropuertoLlegada;}
        }

        public Aeropuerto AeropuertoSalida
        {
            get { return _aeropuertoSalida; }
        }

        public void Validar()
        {
            if (_aeropuertoSalida == null) throw new Exception("El aeropuerto de salida no puede ser nulo");
            if (_aeropuertoLlegada == null) throw new Exception("El aeropuerto de llegada no puede ser nulo");
            if (_aeropuertoSalida == _aeropuertoLlegada) throw new Exception("El aeropuerto de salida y llegada deben ser distintos");
            if (_distancia <= 0) throw new Exception("La distancia deben ser mayor a 0");
        }


        public override bool Equals(object? obj)
        {
            Ruta r = obj as Ruta;
            return r != null && r.IdRuta == this.IdRuta && r._aeropuertoSalida.CodigoIATA == this._aeropuertoSalida.CodigoIATA && r._aeropuertoLlegada.CodigoIATA == this._aeropuertoLlegada.CodigoIATA;
        }
    }
}



