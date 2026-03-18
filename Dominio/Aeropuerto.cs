using Dominio.Interfaces;

namespace Dominio
{
    public class Aeropuerto : IValidable
    {
        private string _codigoIATA;
        private string _ciudad;
        private double _costoOperacion;
        private double _costoTasas;


        public Aeropuerto(string codigoIATA, string ciudad, double costoOperacion, double costoTasas)
        {
            _codigoIATA = codigoIATA;
            _ciudad = ciudad;
            _costoOperacion = costoOperacion;
            _costoTasas = costoTasas;
        }


        public string CodigoIATA
        {
            get { return _codigoIATA; }
        }

        public double CostoOperacion
        {
            get { return _costoOperacion; }
        }

        public double CostoTasas
        {
            get { return _costoTasas; }
        }

        public string Ciudad
        {
            get { return _ciudad; }
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(_codigoIATA) || _codigoIATA.Length != 3) throw new Exception("El codigo no puede ser vacio y debe tener 3 caracteres");
            if (string.IsNullOrEmpty(_ciudad)) throw new Exception("La ciudad no puede ser vacia");
            if (_costoOperacion <= 0) throw new Exception("El costo de operacion debe ser mayor a cero");
            if (_costoTasas <= 0) throw new Exception("El costo de tasas debe ser mayor a cero");
        }

        public override bool Equals(Object? obj)
        {
            Aeropuerto a = obj as Aeropuerto;
            return a != null && a._codigoIATA.ToUpper() == this.CodigoIATA.ToUpper();
        }

    }

}


