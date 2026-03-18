using Dominio.Interfaces;

namespace Dominio
{
    public class Administrador : Usuario, IValidable
    {
        private string _apodo;

        public Administrador(string correoElectronico, string contrasenia, string apodo) :base (correoElectronico, contrasenia)
        {
            _apodo = apodo;
        }

        public override void Validar()
        {
            base.Validar();
            if (string.IsNullOrEmpty(_apodo)) throw new Exception("El apodo no puede ser vacio");
        }

        //Actualiza los puntos de un cliente premium con el valor dado
        public void ModificarPuntosClientePremium(ClientePremium cliente, int nuevosPuntos)
        {
            cliente.ActualizarPuntos(nuevosPuntos);
        }

        //Modifica el estado de elegibilidad para regalo de un cliente ocasional
        public void CambiarElegibilidadClienteOcasional(ClienteOcasional cliente, bool esElegible)
        {
            cliente.CambiarElegibilidad(esElegible);
        }


        public override string Rol()
        {
            return "Administrador";
        }
    }

}


