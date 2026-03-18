using System.Threading;
using Dominio.Comparadores;

namespace Dominio
{
    public class Sistema
    {
        private static Sistema s_instancia;
        private List<Usuario> _usuarios = new List<Usuario>();
        private List<Aeronave> _aeronaves = new List<Aeronave>();
        private List<Aeropuerto> _aeropuertos = new List<Aeropuerto>();
        private List<Vuelo> _vuelos = new List<Vuelo>();
        private List<Pasaje> _pasajes = new List<Pasaje>();
        private List<Ruta> _rutas = new List<Ruta>();

        public static Sistema Instancia
        {
            get
            {
                if (s_instancia == null) s_instancia = new Sistema();
                return s_instancia;
            }
        }

        public List<Usuario> Usuarios
        {
            get { return _usuarios; }
        }

        public List<Vuelo> Vuelos
        {
            get { return _vuelos; }
        }

        public List<Ruta> Rutas
        {
            get { return _rutas; }
        }

        public List<Aeropuerto> Aeropuertos
        {
            get { return _aeropuertos; }
        }

        public Sistema()
        {
            //Invocacion de metodos de precarga
            PrecargarUsuarios();
            PrecargarAeronave();
            PrecargarAeropuertos();
            PrecargarRutas();
            PrecargarVuelos();
            PrecargarPasajes();
        }

        //Agrega un usuario a la lista despues de validar que no sea nulo y que pase la validacion
        public void AgregarUsuario(Usuario u)
        {
            if (u == null) throw new Exception("El usuario no puede ser nulo");
            u.Validar();
            if (_usuarios.Contains(u)) throw new Exception("El usuario con ese correo ya existe");
            _usuarios.Add(u);
        }

        private void PrecargarUsuarios()
        {
            AgregarUsuario(new ClientePremium("NateDiaz@gmail.com", "ndiaz", "49595623", "Nathan Diaz", "Estadounidense"));
            AgregarUsuario(new ClientePremium("ConorMcGregor@gmail.com", "cmcgregor", "48211456", "Conor McGregor", "Irlandés"));
            AgregarUsuario(new ClientePremium("GeorgesStPierre@gmail.com", "gspierre", "41002345", "Georges St-Pierre", "Canadiense"));
            AgregarUsuario(new ClientePremium("RondaRousey@gmail.com", "rrousey", "46789012", "Ronda Rousey", "Estadounidense"));
            AgregarUsuario(new ClientePremium("IsraelAdesanya@gmail.com", "iadesanya", "49987654", "Israel Adesanya", "Nigeriano"));

            AgregarUsuario(new ClienteOcasional("AndersonSilva@gmail.com", "asilva", "43532443", "Anderson Silva", "Brasilero"));
            AgregarUsuario(new ClienteOcasional("KhabibNurmagomedov@gmail.com", "knurmagomedov", "45678901", "Khabib Nurmagomedov", "Ruso"));
            AgregarUsuario(new ClienteOcasional("HenryCejudo@gmail.com", "hcejudo", "44112233", "Henry Cejudo", "Estadounidense"));
            AgregarUsuario(new ClienteOcasional("JoseAldo@gmail.com", "josealdo", "43219876", "José Aldo", "Brasilero"));
            AgregarUsuario(new ClienteOcasional("ValentinaShevchenko@gmail.com", "vshevchenko", "47771234", "Valentina Shevchenko", "Kirguiso-peruana"));

            AgregarUsuario(new Administrador("DanaWhite@ufc.com", "dwhite", "dana"));
            AgregarUsuario(new Administrador("JoeRogan@ufc.com", "jrogan", "joe"));
        }

        //Agrega un aeronave a la lista despues de validar que no sea nula y que pase la validacion
        public void AgregarAeronave(Aeronave a)
        {
            if (a == null) throw new Exception("La aeronave no puede ser nula");
            a.Validar();
            _aeronaves.Add(a);
        }

        private void PrecargarAeronave()
        {
            AgregarAeronave(new Aeronave("Boeing", "737 MAX 8", 178, 6570, 47.0));
            AgregarAeronave(new Aeronave("Airbus", "A320neo", 180, 6300, 45.0));
            AgregarAeronave(new Aeronave("Embraer", "E195 E2", 132, 4815, 38.0));
            AgregarAeronave(new Aeronave("Bombardier", "CRJ900", 90, 2956, 33.5));
        }

        //Agrega un aeropuerto a la lista despues de validar que no sea nulo y que pase la validacion
        public void AgregarAeropuerto(Aeropuerto a)
        {
            if (a == null) throw new Exception("El aeropuerto no puede ser nulo");
            a.Validar();
            if (_aeropuertos.Contains(a)) throw new Exception("Ya existe un aeropuerto con ese codigo IATA");
            _aeropuertos.Add(a);
        }

        private void PrecargarAeropuertos()
        {
            AgregarAeropuerto(new Aeropuerto("EZE", "Buenos Aires", 3500.0, 1200.0));
            AgregarAeropuerto(new Aeropuerto("JFK", "Nueva York", 5000.0, 1500.0));
            AgregarAeropuerto(new Aeropuerto("LAX", "Los Ángeles", 4800.0, 1400.0));
            AgregarAeropuerto(new Aeropuerto("GRU", "San Pablo", 4200.0, 1350.0));
            AgregarAeropuerto(new Aeropuerto("CDG", "París", 4900.0, 1450.0));
            AgregarAeropuerto(new Aeropuerto("MAD", "Madrid", 4700.0, 1300.0));
            AgregarAeropuerto(new Aeropuerto("FRA", "Fráncfort", 4600.0, 1250.0));
            AgregarAeropuerto(new Aeropuerto("LHR", "Londres", 5100.0, 1550.0));
            AgregarAeropuerto(new Aeropuerto("BCN", "Barcelona", 4400.0, 1200.0));
            AgregarAeropuerto(new Aeropuerto("MEX", "Ciudad de México", 4000.0, 1100.0));
            AgregarAeropuerto(new Aeropuerto("SCL", "Santiago de Chile", 3900.0, 1050.0));
            AgregarAeropuerto(new Aeropuerto("BOG", "Bogotá", 3950.0, 1080.0));
            AgregarAeropuerto(new Aeropuerto("MIA", "Miami", 4700.0, 1350.0));
            AgregarAeropuerto(new Aeropuerto("DFW", "Dallas", 4550.0, 1250.0));
            AgregarAeropuerto(new Aeropuerto("AMS", "Ámsterdam", 4800.0, 1400.0));
            AgregarAeropuerto(new Aeropuerto("YYZ", "Toronto", 4600.0, 1280.0));
            AgregarAeropuerto(new Aeropuerto("FCO", "Roma", 4450.0, 1220.0));
            AgregarAeropuerto(new Aeropuerto("SYD", "Sídney", 5200.0, 1600.0));
            AgregarAeropuerto(new Aeropuerto("NRT", "Tokio", 5300.0, 1700.0));
            AgregarAeropuerto(new Aeropuerto("JNB", "Johannesburgo", 4100.0, 1150.0));
            AgregarAeropuerto(new Aeropuerto("LIM", "Lima", 3900.0, 1100.0));
            AgregarAeropuerto(new Aeropuerto("PTY", "Panamá", 3800.0, 1000.0));
            AgregarAeropuerto(new Aeropuerto("DUB", "Dublín", 4100.0, 1150.0));
            AgregarAeropuerto(new Aeropuerto("ZRH", "Zúrich", 4300.0, 1180.0));
            AgregarAeropuerto(new Aeropuerto("LIS", "Lisboa", 4000.0, 1100.0));
            AgregarAeropuerto(new Aeropuerto("SFO", "San Francisco", 4900.0, 1450.0));
        }

        //Busca un aeropuerto por su codigo IATA y lo retorna o retorna null si no se encuentra
        public Aeropuerto BuscarAeropuertoPorCodigo(string codigo)
        {
            Aeropuerto buscado = null;
            int i = 0;

            while (buscado == null && i < _aeropuertos.Count)
            {
                if (_aeropuertos[i].CodigoIATA.ToUpper().Equals(codigo.ToUpper()))
                {
                    buscado = _aeropuertos[i];
                }
                i++;
            }

            return buscado;
        }

        //Agrega una ruta a la lista despues de validar que no sea nula y que pase la validacion
        public void AgregarRuta(Ruta r)
        {
            if (r == null) throw new Exception("La ruta no puede ser nula");
            r.Validar();
            if (_rutas.Contains(r)) throw new Exception("Ya existe la ruta entre esos dos aeropuertos");
            _rutas.Add(r);
        }

        private void PrecargarRutas()
        {
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("EZE"), BuscarAeropuertoPorCodigo("JFK"), 5500.5));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LAX"), BuscarAeropuertoPorCodigo("MIA"), 3760.0));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("GRU"), BuscarAeropuertoPorCodigo("CDG"), 5000.8));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MAD"), BuscarAeropuertoPorCodigo("FCO"), 1360.2));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("SCL"), BuscarAeropuertoPorCodigo("BOG"), 4240.3));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("EZE"), BuscarAeropuertoPorCodigo("LIM"), 3140.9));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("JFK"), BuscarAeropuertoPorCodigo("LHR"), 5567.2));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MIA"), BuscarAeropuertoPorCodigo("GRU"), 5311.1));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("CDG"), BuscarAeropuertoPorCodigo("FRA"), 479.4));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("FCO"), BuscarAeropuertoPorCodigo("LHR"), 1439.6));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("BOG"), BuscarAeropuertoPorCodigo("PTY"), 754.0));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LIM"), BuscarAeropuertoPorCodigo("SCL"), 2465.8));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("EZE"), BuscarAeropuertoPorCodigo("GRU"), 1685.0));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MAD"), BuscarAeropuertoPorCodigo("LIS"), 625.5));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("JFK"), BuscarAeropuertoPorCodigo("SFO"), 4670.9));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MIA"), BuscarAeropuertoPorCodigo("LAX"), 3762.2));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("CDG"), BuscarAeropuertoPorCodigo("AMS"), 429.3));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("FRA"), BuscarAeropuertoPorCodigo("ZRH"), 305.4));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LHR"), BuscarAeropuertoPorCodigo("DUB"), 448.7));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("PTY"), BuscarAeropuertoPorCodigo("MEX"), 2403.6));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LIM"), BuscarAeropuertoPorCodigo("MEX"), 4243.9));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("SCL"), BuscarAeropuertoPorCodigo("EZE"), 1140.5));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LAX"), BuscarAeropuertoPorCodigo("JFK"), 3970.2));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MIA"), BuscarAeropuertoPorCodigo("EZE"), 6211.3));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("CDG"), BuscarAeropuertoPorCodigo("MAD"), 1053.0));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("AMS"), BuscarAeropuertoPorCodigo("FRA"), 441.8));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("LHR"), BuscarAeropuertoPorCodigo("ZRH"), 776.1));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("MEX"), BuscarAeropuertoPorCodigo("GRU"), 6315.4));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("DUB"), BuscarAeropuertoPorCodigo("LIS"), 1456.3));
            AgregarRuta(new Ruta(BuscarAeropuertoPorCodigo("SCL"), BuscarAeropuertoPorCodigo("MEX"), 6160.4));
        }

        //Busca una aeronave por su modelo y la retorna o retorna null si no se encuentra
        public Aeronave BuscarAeronavePorModelo(string modelo)
        {
            Aeronave buscada = null;
            int i = 0;

            while (buscada == null && i < _aeronaves.Count)
            {
                if (_aeronaves[i].Modelo.Trim().ToUpper() == modelo.Trim().ToUpper())
                {
                    buscada = _aeronaves[i];
                }
                i++;
            }

            return buscada;
        }

        //Busca una ruta por su ID y la retorna o retorna null si no se encuentra
        public Ruta BuscarRutaPorId(int id)
        {
            Ruta buscada = null;
            int i = 0;

            while (buscada == null && i < _rutas.Count)
            {
                if (_rutas[i].IdRuta == id)
                {
                    buscada = _rutas[i];
                }
                i++;
            }

            return buscada;
        }

        //Agrega un vuelo a la lista despues de validar que no sea nulo y que pase la validacion
        public void AgregarVuelo(Vuelo v)
        {
            if (v == null) throw new Exception("El vuelo no puede ser nulo");
            v.Validar();

            if (_vuelos.Contains(v))
            {
                throw new Exception("Ya existe un vuelo con el mismo numero, misma aeronave, misma ruta y frecuencia");
            }

            _vuelos.Add(v);
        }



        private void PrecargarVuelos()
        {
            AgregarVuelo(new Vuelo("AR101", BuscarRutaPorId(1), BuscarAeronavePorModelo("A320neo"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("LA203", BuscarRutaPorId(2), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("AA308", BuscarRutaPorId(3), BuscarAeronavePorModelo("A320neo"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("DL450", BuscarRutaPorId(4), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("UX789", BuscarRutaPorId(5), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Thursday, DayOfWeek.Sunday }));
            AgregarVuelo(new Vuelo("AC123", BuscarRutaPorId(6), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("BR456", BuscarRutaPorId(7), BuscarAeronavePorModelo("A320neo"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("AF789", BuscarRutaPorId(8), BuscarAeronavePorModelo("737 MAX 8"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("LH321", BuscarRutaPorId(9), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("IB654", BuscarRutaPorId(10), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Sunday }));
            AgregarVuelo(new Vuelo("QF987", BuscarRutaPorId(11), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("NZ432", BuscarRutaPorId(12), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Friday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("VS654", BuscarRutaPorId(13), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday }));
            AgregarVuelo(new Vuelo("EK123", BuscarRutaPorId(14), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Thursday, DayOfWeek.Sunday }));
            AgregarVuelo(new Vuelo("CX456", BuscarRutaPorId(15), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("NH789", BuscarRutaPorId(16), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("SA101", BuscarRutaPorId(17), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("TG202", BuscarRutaPorId(18), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("PK303", BuscarRutaPorId(19), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("MU404", BuscarRutaPorId(20), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("KA505", BuscarRutaPorId(21), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("UA606", BuscarRutaPorId(22), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("AA707", BuscarRutaPorId(23), BuscarAeronavePorModelo("E195 E2"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Sunday }));
            AgregarVuelo(new Vuelo("MS808", BuscarRutaPorId(24), BuscarAeronavePorModelo("737 MAX 8"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("EY909", BuscarRutaPorId(25), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("AI101", BuscarRutaPorId(26), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Saturday }));
            AgregarVuelo(new Vuelo("KL202", BuscarRutaPorId(27), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
            AgregarVuelo(new Vuelo("LX303", BuscarRutaPorId(28), BuscarAeronavePorModelo("737 MAX 8"), new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday }));
            AgregarVuelo(new Vuelo("AF404", BuscarRutaPorId(29), BuscarAeronavePorModelo("CRJ900"), new List<DayOfWeek> { DayOfWeek.Wednesday, DayOfWeek.Sunday }));
            AgregarVuelo(new Vuelo("NH999", BuscarRutaPorId(30), BuscarAeronavePorModelo("737 MAX 8"), new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Friday }));
        }

        //Busca un vuelo por su numero y lo retorna o retorna null si no se encuentra.
        public Vuelo BuscarVueloPorNumero(string nroVuelo)
        {
            Vuelo vueloBuscado = null;
            int i = 0;

            if (string.IsNullOrWhiteSpace(nroVuelo)) throw new Exception("El número de vuelo no puede ser vacío");


            while (vueloBuscado == null && i < _vuelos.Count)
            {
                if (_vuelos[i].NroVuelo.ToUpper().Trim() == nroVuelo.ToUpper().Trim())
                {
                    vueloBuscado = _vuelos[i];
                }
                i++;
            }

            return vueloBuscado;
        }

        // Busca un cliente por su correo en la lista de usuarios, castea y lo retorna en caso de ser cliente o retorna null si no se encuentra
        public Cliente BuscarClientePorCorreo(string correo)
        {
            Cliente usuarioBuscado = null;
            int i = 0;

            while (usuarioBuscado == null && i < _usuarios.Count)
            {
                if (_usuarios[i] is Cliente cliente)
                {
                    if (_usuarios[i].CorreoElectronico.ToUpper() == correo.ToUpper())
                    {
                        usuarioBuscado = cliente;
                    }
                }
                i++;
            }

            return usuarioBuscado;
        }

        //Agrega un pasaje a la lista despues de validar que no sea nulo y que pase la validacion
        public void AgregarPasaje(Pasaje p)
        {
            if (p == null) throw new Exception("El pasaje no puede ser nulo");
            p.Validar();
            _pasajes.Add(p);
        }




        private void PrecargarPasajes()
        {
            AgregarPasaje(new Pasaje(new DateTime(2026, 6, 1), TipoEquipaje.LIGHT, BuscarVueloPorNumero("AR101"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 9), TipoEquipaje.BODEGA, BuscarVueloPorNumero("LA203"), BuscarClientePorCorreo("ConorMcGregor@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 6, 5), TipoEquipaje.CABINA, BuscarVueloPorNumero("AA308"), BuscarClientePorCorreo("KhabibNurmagomedov@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 8, 5), TipoEquipaje.LIGHT, BuscarVueloPorNumero("DL450"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 9, 6), TipoEquipaje.BODEGA, BuscarVueloPorNumero("UX789"), BuscarClientePorCorreo("NateDiaz@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 10, 6), TipoEquipaje.CABINA, BuscarVueloPorNumero("AC123"), BuscarClientePorCorreo("GeorgesStPierre@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 11, 20), TipoEquipaje.LIGHT, BuscarVueloPorNumero("BR456"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 4), TipoEquipaje.BODEGA, BuscarVueloPorNumero("AF789"), BuscarClientePorCorreo("ValentinaShevchenko@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 8), TipoEquipaje.CABINA, BuscarVueloPorNumero("LH321"), BuscarClientePorCorreo("ValentinaShevchenko@gmail.com"))); 
            AgregarPasaje(new Pasaje(new DateTime(2026, 8, 10), TipoEquipaje.LIGHT, BuscarVueloPorNumero("IB654"), BuscarClientePorCorreo("HenryCejudo@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 9, 8), TipoEquipaje.BODEGA, BuscarVueloPorNumero("QF987"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 10, 2), TipoEquipaje.CABINA, BuscarVueloPorNumero("NZ432"), BuscarClientePorCorreo("IsraelAdesanya@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 11, 2), TipoEquipaje.LIGHT, BuscarVueloPorNumero("VS654"), BuscarClientePorCorreo("GeorgesStPierre@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 12, 3), TipoEquipaje.BODEGA, BuscarVueloPorNumero("EK123"), BuscarClientePorCorreo("NateDiaz@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 6, 1), TipoEquipaje.CABINA, BuscarVueloPorNumero("CX456"), BuscarClientePorCorreo("KhabibNurmagomedov@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 9), TipoEquipaje.LIGHT, BuscarVueloPorNumero("NH789"), BuscarClientePorCorreo("HenryCejudo@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 8, 5), TipoEquipaje.BODEGA, BuscarVueloPorNumero("SA101"), BuscarClientePorCorreo("ValentinaShevchenko@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 9, 4), TipoEquipaje.CABINA, BuscarVueloPorNumero("TG202"), BuscarClientePorCorreo("NateDiaz@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 10, 6), TipoEquipaje.LIGHT, BuscarVueloPorNumero("PK303"), BuscarClientePorCorreo("RondaRousey@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 11, 4), TipoEquipaje.BODEGA, BuscarVueloPorNumero("MU404"), BuscarClientePorCorreo("ConorMcGregor@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 12, 7), TipoEquipaje.CABINA, BuscarVueloPorNumero("KA505"), BuscarClientePorCorreo("GeorgesStPierre@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 6, 2), TipoEquipaje.LIGHT, BuscarVueloPorNumero("UA606"), BuscarClientePorCorreo("HenryCejudo@gmail.com")));  
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 8), TipoEquipaje.BODEGA, BuscarVueloPorNumero("AA707"), BuscarClientePorCorreo("ConorMcGregor@gmail.com")));  
            AgregarPasaje(new Pasaje(new DateTime(2026, 8, 3), TipoEquipaje.CABINA, BuscarVueloPorNumero("MS808"), BuscarClientePorCorreo("KhabibNurmagomedov@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 9, 8), TipoEquipaje.LIGHT, BuscarVueloPorNumero("EY909"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 10, 7), TipoEquipaje.BODEGA, BuscarVueloPorNumero("AI101"), BuscarClientePorCorreo("HenryCejudo@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 11, 2), TipoEquipaje.CABINA, BuscarVueloPorNumero("KL202"), BuscarClientePorCorreo("ValentinaShevchenko@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 12, 1), TipoEquipaje.LIGHT, BuscarVueloPorNumero("LX303"), BuscarClientePorCorreo("GeorgesStPierre@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 6, 3), TipoEquipaje.LIGHT, BuscarVueloPorNumero("AF404"), BuscarClientePorCorreo("AndersonSilva@gmail.com")));
            AgregarPasaje(new Pasaje(new DateTime(2026, 7, 6), TipoEquipaje.BODEGA, BuscarVueloPorNumero("NH999"), BuscarClientePorCorreo("ConorMcGregor@gmail.com")));  
        }


        //Retorna una lista de usuarios que son instancias de la clase Cliente
        public List<Usuario> ListaDeClientes()
        {
            List<Usuario> clientes = new List<Usuario>();
            foreach (Usuario u in _usuarios)
            {
                if (u is Cliente) clientes.Add(u);
            }
            return clientes;
        }

        //Retorna una lista de vuelos que salen o llegan a un aeropuerto identificado por su codigo IATA
        public List<Vuelo> ListarVuelosAPartirDeUnCodigo(string pCodigoIATA)
        {
            List<Vuelo> vuelos = new List<Vuelo>();
            foreach (Vuelo v in _vuelos)
            {
                if (v.Ruta.AeropuertoSalida.CodigoIATA.ToUpper().Equals(pCodigoIATA.ToUpper()) || v.Ruta.AeropuertoLlegada.CodigoIATA.ToUpper().Equals(pCodigoIATA.ToUpper()))
                    vuelos.Add(v);
            }
            return vuelos;
        }

        //Agrega un cliente ocasional al sistema tras validar que no sea nulo y que no exista ya un cliente con el mismo correo o documento
        public void AgregarClienteOcasional(ClienteOcasional c)
        {
            if (c == null) throw new Exception("El cliente no puede ser nulo");
            c.Validar();

            if (_usuarios.Contains(c))
                throw new Exception("Ya existe un cliente con ese correo o documento");

            _usuarios.Add(c);
        }

        //Devuelve una lista de pasajes vendidos entre dos fechas especificas
        public List<Pasaje> ListarPasajesEntreDosFechas(DateTime desde, DateTime hasta)
        {
            List<Pasaje> pasajes = new List<Pasaje>();
            foreach (Pasaje p in _pasajes)
            {
                if (p.FechaVuelo >= desde && p.FechaVuelo <= hasta)
                    pasajes.Add(p);
            }
            return pasajes;
        }

        //Retorna un objeto usuario o null si no se encuentra
        public Usuario BuscarUsuarioLogin(string correo, string contrasenia)
        {
            Usuario buscado = null;
            int i = 0;
            while (buscado == null && i < _usuarios.Count)
            {
                if (_usuarios[i].CorreoElectronico.ToLower() == correo.ToLower() && _usuarios[i].Contrasenia == contrasenia) 
                buscado = _usuarios[i];
                i++;
            }

            return buscado;
        }

        //Lista de vuelos
        public List<Vuelo> ListadoVuelos()
        {
            return _vuelos;
        }

        //Valida disponibilidad y duplicados, crea y agrega un nuevo pasaje
        public void ComprarPasaje(DateTime fechaVuelo, TipoEquipaje tipoEquipaje, string nroVuelo, Cliente cliente)
        {
            Vuelo vuelo = BuscarVueloPorNumero(nroVuelo);
            if (vuelo == null) throw new Exception("Vuelo no encontrado");

            Pasaje nuevoPasaje = new Pasaje(fechaVuelo, tipoEquipaje, vuelo, cliente);

            if (_pasajes.Contains(nuevoPasaje)) throw new Exception("Ya tenes un pasaje para este vuelo en esa fecha");

            //Contar vendidos para ese vuelo y fecha
            int vendidos = 0;
            foreach (Pasaje p in _pasajes)
            {
                if (p.Vuelo.Equals(vuelo) && p.FechaVuelo == fechaVuelo)
                    vendidos++;
            }

            if (vendidos >= vuelo.Aeronave.CantAsientos) throw new Exception("No hay lugares disponibles");

            nuevoPasaje.Validar();
            _pasajes.Add(nuevoPasaje);
        }

        //Devuelve una lista de vuelos filtrados por codigo IATA de aeropuerto de salida y/o llegada
        public List<Vuelo> ListarVuelosPorAeropuerto(string aeropuertoSalida, string aeropuertoLlegada)
        {
            List<Vuelo> vuelos = new List<Vuelo>();

            foreach (Vuelo v in _vuelos)
            {
                bool coincideSalida = string.IsNullOrEmpty(aeropuertoSalida) || v.Ruta.AeropuertoSalida.CodigoIATA.ToUpper().Equals(aeropuertoSalida.ToUpper());
                bool coincideLlegada = string.IsNullOrEmpty(aeropuertoLlegada) || v.Ruta.AeropuertoLlegada.CodigoIATA.ToUpper().Equals(aeropuertoLlegada.ToUpper());

                if (!string.IsNullOrEmpty(aeropuertoSalida) && !string.IsNullOrEmpty(aeropuertoLlegada))
                {
                    if (coincideSalida && coincideLlegada)
                        vuelos.Add(v);
                }
                else if (!string.IsNullOrEmpty(aeropuertoSalida) && coincideSalida)
                {
                    vuelos.Add(v);
                }
                else if (!string.IsNullOrEmpty(aeropuertoLlegada) && coincideLlegada)
                {
                    vuelos.Add(v);
                }
            }

            return vuelos;
        }

        //Devuelve una lista ordenada de pasajes pertenecientes a un cliente especifico
        public List<Pasaje> PasajesPorCliente(Cliente cliente)
        {
            List<Pasaje> resultado = new List<Pasaje>();

            foreach (Pasaje p in _pasajes)
            {
                if (p.Cliente.Equals(cliente))
                {
                    resultado.Add(p);
                }
            }

            resultado.Sort();
            return resultado;
        }

        //Devuelve una copia de la lista de pasajes ordenada por fecha
        public List<Pasaje> PasajesOrdenadosPorFecha()
        {
            List<Pasaje> copia = new List<Pasaje>(_pasajes);
            copia.Sort(new OrdenadorPasajesPorFecha());
            return copia;
        }

        //Devuelve una lista de clientes ordenada por nro documento
        public List<Cliente> ClientesOrdenadosPorDocumento()
        {
            List<Cliente> buscados = new List<Cliente>();

            foreach (Usuario u in _usuarios)
            {
                if (u is Cliente c)
                {
                    buscados.Add(c);
                }
            }

            buscados.Sort();

            return buscados;
        }

        //Modifica los puntos de un cliente premium segun su correo
        public void ModificarClientePremium(string correo, int nuevosPuntos)
        {
            Usuario usuario = BuscarClientePorCorreo(correo);
            ClientePremium clientePremium = usuario as ClientePremium;
            if (clientePremium == null) throw new Exception("Cliente premium no encontrado");

            clientePremium.ActualizarPuntos(nuevosPuntos);
        }

        //Modifica la elegibilidad para regalo de un cliente ocasional segun su correo

        public void ModificarClienteOcasional(string correo, bool esElegible)
        {
            Usuario usuario = BuscarClientePorCorreo(correo);
            ClienteOcasional clienteOcasional = usuario as ClienteOcasional;
            if (clienteOcasional == null) throw new Exception("Cliente ocasional no encontrado");

            clienteOcasional.CambiarElegibilidad(esElegible);
        }



    }

}



