using Dominio.Interfaces;

namespace Dominio
{
    public class Pasaje : IValidable, IComparable<Pasaje>
    {
        private int _idPasaje;
        private static int s_ultIdPasaje = 1;
        private DateTime _fechaVuelo;
        private TipoEquipaje _tipoEquipaje;
        private Vuelo _vuelo;
        private Cliente _cliente;
        private double _precioFinal;

        public Pasaje(DateTime fechaVuelo, TipoEquipaje tipoEquipaje, Vuelo vuelo, Cliente cliente)
        {
            _idPasaje = s_ultIdPasaje++;
            _fechaVuelo = fechaVuelo;
            _tipoEquipaje = tipoEquipaje;
            _vuelo = vuelo;
            _cliente = cliente;
            _precioFinal = CalcularPrecio();
        }

        public int IdPasaje
        {
            get { return _idPasaje; }
        }

        public DateTime FechaVuelo
        {
            get { return _fechaVuelo; }
        }

        public Vuelo Vuelo
        {
            get { return _vuelo; }
        }

        public Cliente Cliente
        {
            get { return _cliente; }
        }

        public TipoEquipaje TipoEquipaje
        {
            get { return _tipoEquipaje; }
        }

        public double PrecioFinal
        {
            get { return _precioFinal; }
        }

        public void Validar()
        {
            if (_fechaVuelo < DateTime.Today) throw new Exception("La fecha del vuelo no puede ser anterior a la actual");
            if (!_vuelo.Frecuencia.Contains(_fechaVuelo.DayOfWeek)) throw new Exception("La fecha del vuelo no coincide con la frecuencia del vuelo");
            if (_precioFinal <= 0) throw new Exception("El precio final debe ser un numero positivo");
            if (_vuelo == null) throw new Exception("El vuelo no puede ser nulo");
            if (_cliente == null) throw new Exception("El usuario no puede ser nulo");
        }

        public override string ToString()
        {
            return $"ID: {_idPasaje}, Nombre: {ObtenerNombreCliente()}, Fecha: {FechaVuelo}, Vuelo: {_vuelo.NroVuelo}";
        }

        public override bool Equals(object? obj)
        {
            Pasaje p = obj as Pasaje;
            return p != null && this._cliente.DocumentoIdentidad == p._cliente.DocumentoIdentidad && this._vuelo.NroVuelo == p._vuelo.NroVuelo && this._fechaVuelo == p._fechaVuelo;
        }

        //Devuelve el nombre del cliente, si no devuelve cadena vacia
        private string ObtenerNombreCliente()
        {
            string nombreCliente = "";
            if (_cliente is Cliente cliente)
            {
                nombreCliente = cliente.Nombre;
            }
            return nombreCliente;
        }

        //calcula el precio final del pasaje sumando costo base, margen ganancia, recargo equipaje y tasas aeroportuarias
        public double CalcularPrecio()
        {
            double costoBase = _vuelo.CostoPorAsiento();
            double margenGanancia = costoBase * 0.25;
            double porcentajeRecargo = _cliente.PorcentajeRecargo(_tipoEquipaje);
            double recargoEquipaje = costoBase * (porcentajeRecargo / 100.0);
            double tasas = _vuelo.TasasAeropuertuarias();
            double precioFinal = costoBase + margenGanancia + recargoEquipaje + tasas;

            return precioFinal;
        }

        public int CompareTo(Pasaje other)
        {
            return other._precioFinal.CompareTo(this._precioFinal);
        }

    }
}