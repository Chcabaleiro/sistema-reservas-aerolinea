using Dominio.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public abstract class Usuario : IValidable
    {
        protected string _correoElectronico;
        protected string _contrasenia;

        public string CorreoElectronico
        {
            get { return _correoElectronico; }
        }

         
        public string Contrasenia
        {
            get { return _contrasenia; }

        }

        public Usuario(string correoElectronico, string contrasenia)
        {
            _correoElectronico = correoElectronico;
            _contrasenia = contrasenia;
        }

        public virtual void Validar()
        {
            if (string.IsNullOrEmpty(_correoElectronico)) throw new Exception("El correo electronico no puede ser vacio");
            if (string.IsNullOrEmpty(_contrasenia)) throw new Exception("La contraseña no puede ser vacia");
        }

        public override string ToString()
        {
            return $"Email: {_correoElectronico}";
        }

        public abstract string Rol();


    }

}


