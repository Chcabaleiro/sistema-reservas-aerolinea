using Dominio.Interfaces;

namespace Dominio
{
    public class ClienteOcasional : Cliente
    {
        private static Random _random = new Random(); //Inicializa una instancia de la clase Random para generar numeros aleatorios
        private bool _elegibleRegaloCabina;

        public ClienteOcasional(string correoElectronico, string contrasenia, string documentoIdentidad, string nombre, string nacionalidad) : base (correoElectronico, contrasenia, documentoIdentidad, nombre, nacionalidad)
        {
          _elegibleRegaloCabina = _random.Next(0, 2) == 1; //Asigna un valor aleatorio (true o false)
        }

        public bool ElegibleRegaloCabina
        {
            get { return _elegibleRegaloCabina; }
        }

        public override void Validar()
        {
            base.Validar();
            if (_documentoIdentidad.Length < 8) throw new Exception("El documento de identidad debe contener al menos 8 caracteres");
            foreach (char caracter in _documentoIdentidad)
            {
                if (!char.IsLetter(caracter) && !char.IsDigit(caracter)) throw new Exception("El documento de identidad debe ser alfanumerico");
            }
        }

        public override string ToString()
        {
            return $"{base.ToString()} - Elegible para regalo: {ObtenerElegibilidadRegalo()}";
        }

        //Retorna "Si" si el cliente es elegible para regalo en cabina o "No" caso contrario
        private string ObtenerElegibilidadRegalo()
        {
            if (_elegibleRegaloCabina)
            {
                return "Si";
            }
            else
            {
                return "No";
            }
        }

        public override bool Equals(object? obj)
        {
            ClienteOcasional c = obj as ClienteOcasional;
            return c != null && (c._correoElectronico.ToUpper() == this._correoElectronico.ToUpper() || c._documentoIdentidad == this._documentoIdentidad);
        }

        //Devuelve un recargo del 5% si el equipaje es BODEGA
        public override int PorcentajeRecargo(TipoEquipaje tipoEquipaje)
        {
            return tipoEquipaje == TipoEquipaje.BODEGA ? 5 : 0;
        }

        //Actualiza elegibilidad para el regalo dependiendo el valor recibido
        public void CambiarElegibilidad(bool esElegible)
        {
            _elegibleRegaloCabina = esElegible;
        }

        public override string Rol()
        {
            return "ClienteOcasional";
        }

    }

}


