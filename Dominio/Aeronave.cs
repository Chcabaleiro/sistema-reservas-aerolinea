using Dominio.Interfaces;

namespace Dominio
{
    public class Aeronave : IValidable
    {
        private string _fabricante;
        private string _modelo;
        private int _cantAsientos;
        private double _alcanceKm;
        private double _costoOperacionPorKm;

        public Aeronave(string fabricante, string modelo, int cantAsientos, double alcanceKm, double costoOperacionPorKm)
        {
            _fabricante = fabricante;
            _modelo = modelo;
            _cantAsientos = cantAsientos;
            _alcanceKm = alcanceKm;
            _costoOperacionPorKm = costoOperacionPorKm;
        }

        public string Modelo
        {
            get { return _modelo; }
        }

        public string Fabricante
        {
            get { return _fabricante; }
        }

        public double AlcanceKm
        {
            get { return _alcanceKm; }
        }

        public double CostoOperacionPorKm
        {
            get { return _costoOperacionPorKm; }
        }

        public int CantAsientos
        {
            get { return _cantAsientos; }
        }

        public void Validar()
        {
            if (string.IsNullOrEmpty(_fabricante)) throw new Exception("El fabricante no puede ser vacio");
            if (string.IsNullOrEmpty(_modelo)) throw new Exception("El modelo no puede ser vacio");
            if (_cantAsientos <= 0) throw new Exception("La cantidad de asientos debe ser mayor a cero");
            if (_alcanceKm <= 0) throw new Exception("El alcance en kilometros debe ser mayor a cero");
            if (_costoOperacionPorKm <= 0) throw new Exception("El costo de operacion por kilometros debe ser mayor a cero");
        }

        public override bool Equals(object? obj)
        {
            Aeronave a = obj as Aeronave;
            return a != null && a.Modelo.Trim().ToUpper() == this.Modelo.Trim().ToUpper();
        }

    }

}


