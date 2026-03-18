using Dominio.Interfaces;

namespace Dominio
{
    public class ClientePremium : Cliente
    {
        private int _puntos;

        public ClientePremium(string correoElectronico, string contrasenia, string documentoIdentidad, string nombre, string nacionalidad, int puntos = 0) : base (correoElectronico, contrasenia, documentoIdentidad, nombre, nacionalidad)
        {
           
        }

        public int Puntos
        {
            get { return _puntos; }
        }

        public override void Validar()
        {
            base.Validar();
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Puntos: {_puntos}";
        }

        //Calcula el porcentaje de recargo segun tipo de equipaje. 20% BODEGA, 10% otros 
        public override int PorcentajeRecargo(TipoEquipaje tipoEquipaje)
        {
            return tipoEquipaje == TipoEquipaje.BODEGA ? 20 : 10;
        }

        //Actualiza el valor de puntos acumulados del cliente premium con el nuevo valor recibido
        public void ActualizarPuntos(int puntos)
        {
            _puntos = puntos;
        }

        public override string Rol()
        {
            return "ClientePremium";
        }

    }

}


