using System;
using System.Collections.Generic;

namespace SimuladorNavegador
{
    // Clase que representa una página web
    public class PaginaWeb
    {
        public string Url { get; set; }
        public DateTime HoraVisita { get; set; }

        public PaginaWeb(string url)
        {
            Url = url;
            HoraVisita = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{HoraVisita:HH:mm:ss}] - {Url}";
        }
    }

    // Clase que administra el navegador y su historial
    public class NavegadorWeb
    {
        private string _paginaActual;
        private Stack<PaginaWeb> _historialRetroceso;

        public NavegadorWeb()
        {
            _paginaActual = "Inicio (Página en blanco)";
            _historialRetroceso = new Stack<PaginaWeb>();
        }

        // Acción: Visitar una nueva página web
        public void VisitarPagina(string nuevaUrl)
        {
            if (!string.IsNullOrEmpty(_paginaActual) && _paginaActual != "Inicio (Página en blanco)")
            {
                // Guardamos la página que dejamos en el historial de retroceso
                _historialRetroceso.Push(new PaginaWeb(_paginaActual));
            }
            _paginaActual = nuevaUrl;
            Console.WriteLine($"\n[Navegando] Has ingresado a: {_paginaActual}");
        }

        // Acción: Presionar el botón "Retroceder"
        public void Retroceder()
        {
            if (_historialRetroceso.Count > 0)
            {
                PaginaWeb paginaAnterior = _historialRetroceso.Pop();
                Console.WriteLine($"\n[Acción] Retrocediendo de '{_paginaActual}' a '{paginaAnterior.Url}'");
                _paginaActual = paginaAnterior.Url;
            }
            else
            {
                Console.WriteLine("\n[Advertencia] No hay páginas en el historial para retroceder.");
            }
        }

        // Reportería: Consultar y visualizar el estado actual y el historial
        public void MostrarEstado()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine($"PÁGINA ACTUAL: {_paginaActual}");
            Console.WriteLine("========================================");
            Console.WriteLine("HISTORIAL DE RETROCESO (Pila - Top es la más reciente):");

            if (_historialRetroceso.Count == 0)
            {
                Console.WriteLine("  [El historial está vacío]");
            }
            else
            {
                foreach (var pagina in _historialRetroceso)
                {
                    Console.WriteLine($"  <- {pagina}");
                }
            }
            Console.WriteLine("========================================\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            NavegadorWeb miNavegador = new NavegadorWeb();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("--- SIMULADOR DE BOTÓN RETROCEDER ---");
                Console.WriteLine("1. Visitar una nueva página web");
                Console.WriteLine("2. Presionar botón 'Retroceder'");
                Console.WriteLine("3. Ver historial y estado actual (Reportería)");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese la URL de la página (ej. google.com): ");
                        string url = Console.ReadLine();
                        miNavegador.VisitarPagina(url);
                        break;
                    case "2":
                        miNavegador.Retroceder();
                        break;
                    case "3":
                        miNavegador.MostrarEstado();
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
