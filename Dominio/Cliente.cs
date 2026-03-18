using Dominio.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public abstract class Cliente : Usuario, IComparable<Cliente>
    {
        protected string _documentoIdentidad;
        protected string _nombre;
        protected string _nacionalidad;

        public Cliente(string correoElectronico, string contrasenia, string documentoIdentidad, string nombre, string nacionalidad) : base( correoElectronico, contrasenia)
        {
            _documentoIdentidad = documentoIdentidad;
            _nombre = nombre;
            _nacionalidad = nacionalidad;
        }

        public string DocumentoIdentidad
        {
            get { return _documentoIdentidad; }
        }

        public string Nombre
        {
            get { return _nombre; }
        }

        public string Nacionalidad
        {
            get { return _nacionalidad; }
        }

        public override void Validar()
        {
            base.Validar();
            if (string.IsNullOrEmpty(_documentoIdentidad)) throw new Exception("El documento de identidad no puede ser vacio");
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("El nombre no puede ser vacio");
            if (string.IsNullOrEmpty(_nacionalidad)) throw new Exception("La nacionalidad no puede ser vacia");
        }

        public override string ToString()
        {
            return $"Nombre: {_nombre} - {base.ToString()} - Nacionalidad: {_nacionalidad}";
        }

        public override bool Equals(object? obj)
        {
            Cliente c = obj as Cliente;
            return c != null && c._documentoIdentidad == this._documentoIdentidad;
        }

        //metodo abstracto que calcula el porcentaje de recargo dependiendo el tipo de equipaje.
        public abstract int PorcentajeRecargo(TipoEquipaje tipoEquipaje);


        public override string Rol()
        {
            return "Cliente";
        }

        public int CompareTo(Cliente other)
        {
            return this.DocumentoIdentidad.CompareTo(other.DocumentoIdentidad);
        }

    }

}


