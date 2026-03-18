using Dominio.Interfaces;

namespace Dominio
{
    public class Vuelo : IValidable
    {
        private string _nroVuelo;
        private Ruta _ruta;
        private Aeronave _aeronave;
        private List<DayOfWeek> _frecuencia;

        public Vuelo(string nroVuelo, Ruta ruta, Aeronave aeronave, List<DayOfWeek> frecuencia)
        {
            _nroVuelo = nroVuelo;
            _ruta = ruta;
            _aeronave = aeronave;
            _frecuencia = frecuencia;
        }

        public List<DayOfWeek> Frecuencia
            {
                get { return _frecuencia; }
            }

        public string NroVuelo
            {
                get { return _nroVuelo; }
            }

        public Aeronave Aeronave
            {
                get { return _aeronave; }
            }

        public Ruta Ruta
            {
                get { return _ruta; }
            }


        public void Validar()
        {
            if (string.IsNullOrEmpty(_nroVuelo)) throw new Exception("El numero de vuelo no puede estar vacío");
            bool formatoValido = _nroVuelo.Length >= 3 && _nroVuelo.Length <= 6 && char.IsLetter(_nroVuelo[0]) && char.IsLetter(_nroVuelo[1]) && _nroVuelo.Substring(2).All(char.IsDigit);
            if (!formatoValido) throw new Exception("El número de vuelo debe contener 2 letras seguidas de entre 1 y 4 números");
            if (_ruta == null) throw new Exception("La ruta no puede ser nula");
            if (_aeronave == null) throw new Exception("La aeronave no puede ser nula");
            if (_aeronave.AlcanceKm < _ruta.Distancia) throw new Exception("La aeronave no tiene el alcance suficiente para cubrir la ruta");
            if (_frecuencia == null || _frecuencia.Count == 0) throw new Exception("La frecuencia no puede estar vacía");
        }

        public override string ToString()
        {
            return $"Número de vuelo: {_nroVuelo} | Modelo aeronave: {_aeronave.Modelo} | Ruta: {_ruta.AeropuertoSalida.CodigoIATA} - {_ruta.AeropuertoLlegada.CodigoIATA} | Frecuencia: {ConcatenarFrecuencia()}";
        }


        public override bool Equals(object? obj)
        {
            Vuelo v = obj as Vuelo;

            return v != null && this._nroVuelo == v._nroVuelo && this._aeronave != null && v._aeronave != null && this._aeronave.Modelo == v._aeronave.Modelo && this._ruta != null && 
                   v._ruta != null && this._ruta.IdRuta == v._ruta.IdRuta && this._ruta.AeropuertoSalida.CodigoIATA == v._ruta.AeropuertoSalida.CodigoIATA && 
                   this._ruta.AeropuertoLlegada.CodigoIATA == v._ruta.AeropuertoLlegada.CodigoIATA && this._frecuencia != null && v._frecuencia != null && CoincideFrecuencia(this._frecuencia, v._frecuencia);
        }

        //Compara dos listas, verifica si tienen la misma cantidad y contienen los mismos dias. f1 - frecuencia 1, f2 - frecuencia 2
        private bool CoincideFrecuencia(List<DayOfWeek> f1, List<DayOfWeek> f2)
        {
            if (f1.Count != f2.Count)
                return false;

            foreach (DayOfWeek d in f1)
            {
                if (!f2.Contains(d))
                    return false;
            }

            return true;
        }

        //Devuelve la frecuencia de dias del vuelo como una cadena separada por comas
        private string ConcatenarFrecuencia()
        {
            string dias = "";
            int contador = 0;
            foreach (DayOfWeek d in _frecuencia)
            {
                dias += d.ToString();
                contador++;
                if (contador < _frecuencia.Count)
                {
                    dias += ", ";
                }
            }
            return dias;
        }

        //Calcula el costo por asiento de un vuelo incluyendo operacion por km y en aeropuertos
        public double CostoPorAsiento()
        {
            return (_aeronave.CostoOperacionPorKm * _ruta.Distancia + CostoOperacionEnAeropuertos()) / _aeronave.CantAsientos;
        }

        //Devuelve el costo total de operacion en ambos aeropuertos de la ruta

        public double CostoOperacionEnAeropuertos()
        {
            return _ruta.AeropuertoSalida.CostoOperacion + _ruta.AeropuertoLlegada.CostoOperacion;
        }

        //Devuelve el total de tasas aeroportuarias en ambos aeropuertos
        public double TasasAeropuertuarias()
        {
            return _ruta.AeropuertoSalida.CostoTasas + _ruta.AeropuertoLlegada.CostoTasas;
        }

    }
}
