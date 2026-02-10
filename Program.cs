using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementoCreativo
{
    internal class Program
    {
        private static int contadorId = 0;

        private int id;
        private string nombre;
        private DateTime fechaCreacion;
        private string estadoActual;

        private double tamanoMB;
        private string formato;
        private string resolucion;

        private string categoria;
        private int tiempoEstimadoHoras;
        private string nivelComplejidad;

        public int Id { get { return id; } }
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public DateTime FechaCreacion { get { return fechaCreacion; } }
        public string EstadoActual { get { return estadoActual; } set { estadoActual = value; } }

        public double TamanoMB { get { return tamanoMB; } set { tamanoMB = value; } }
        public string Formato { get { return formato; } set { formato = value; } }
        public string Resolucion { get { return resolucion; } set { resolucion = value; } }

        public string Categoria { get { return categoria; } set { categoria = value; } }
        public int TiempoEstimadoHoras { get { return tiempoEstimadoHoras; } set { tiempoEstimadoHoras = value; } }
        public string NivelComplejidad { get { return nivelComplejidad; } set { nivelComplejidad = value; } }
        public Program(string nombre, string categoria, string formato, double tamanoMB,string resolucion, int tiempo, string complejidad)
        {
            contadorId++;
            this.id = contadorId;
            this.fechaCreacion = DateTime.Now;
            this.estadoActual = "En Proceso";

            this.nombre = nombre;
            this.categoria = categoria;
            this.formato = formato.ToUpper();
            this.tamanoMB = tamanoMB;
            this.resolucion = resolucion;
            this.tiempoEstimadoHoras = tiempo;
            this.nivelComplejidad = complejidad;
        }
        // este es 1
        public string CalcularTamanoOptimizado()
        {
            double factor;

            if (formato == "MP4" || formato == "AVI" || formato == "MOV")
                factor = 0.70;
            else if (formato == "PNG" || formato == "JPG" || formato == "PSD" || formato == "JPEG")
                factor = 0.50;
            else if (formato == "FBX" || formato == "OBJ" || formato == "BLEND")
                factor = 0.80;
            else
                factor = 0.60;

            double optimizado = tamanoMB * factor;
            return "Tamaño original: " + tamanoMB + " MB | Optimizado: " + optimizado + " MB";
        }
        // este es 2
        public void GenerarReporteProduccion()
        {
            Console.WriteLine("REPORTE DE PRODUCCIÓN");
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Nombre: " + nombre);
            Console.WriteLine("Fecha creación: " + fechaCreacion);
            Console.WriteLine("Estado: " + estadoActual);

            Console.WriteLine("Técnica");
            Console.WriteLine("Formato: " + formato);
            Console.WriteLine("Resolución: " + resolucion);
            Console.WriteLine("Tamaño: " + tamanoMB + " MB");
            Console.WriteLine(CalcularTamanoOptimizado());

            Console.WriteLine("--- Creativa ---");
            Console.WriteLine("Categoría: " + categoria);
            Console.WriteLine("Complejidad: " + nivelComplejidad);
            Console.WriteLine("Tiempo estimado: " + tiempoEstimadoHoras + " horas");

            int factorComplejidad = 1;
            if (nivelComplejidad == "Intermedio") factorComplejidad = 2;
            if (nivelComplejidad == "Avanzado") factorComplejidad = 3;

            double costo = tiempoEstimadoHoras * factorComplejidad * 50;
            Console.WriteLine("Costo estimado: $" + costo);

            Console.WriteLine("Equipo sugerido:");
            if (categoria == "Animación 2D") Console.WriteLine("- Diseñador- Animador 2D- Editor");
            else if (categoria == "Animación 3D") Console.WriteLine("- Modelador 3D- Animador 3D- Render");
            else if (categoria == "Diseño Gráfico") Console.WriteLine("- Diseñador- Director de arte");
            else if (categoria == "UI/UX") Console.WriteLine("- UX- UI- Tester");
            else if (categoria == "VFX") Console.WriteLine("- FX Artist- Compositor");
            else Console.WriteLine("- Equipo básico");
        }
    }
    class program
    {
        static void Main()
        {
            Program elemento = null;
            int opcion = 0;
            do
            {
                Console.WriteLine("=== Menú ===");
                Console.WriteLine("1) Crear nuevo elemento creativo");
                Console.WriteLine("2) Ver reporte de producción");
                Console.WriteLine("3) Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                Console.WriteLine();
                if (opcion == 1)
                {
                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Categoría (Animación 2D / Animación 3D / Diseño Gráfico / UI/UX / VFX): ");
                    string categoria = Console.ReadLine();

                    Console.Write("Formato (MP4, PNG, FBX, PSD, etc): ");
                    string formato = Console.ReadLine();

                    Console.Write("Tamaño en MB: ");
                    double tamano = double.Parse(Console.ReadLine());

                    Console.Write("Resolución (ej: 1920x1080): ");
                    string resolucion = Console.ReadLine();

                    Console.Write("Tiempo estimado (1 a 200): ");
                    int tiempo = int.Parse(Console.ReadLine());

                    Console.Write("Complejidad (Basico / Intermedio / Avanzado): ");
                    string complejidad = Console.ReadLine();
                    if (tamano <= 0)
                    {
                        Console.WriteLine("El tamaño debe ser mayor a 0 MB.");
                        continue;
                    }

                    if (tiempo < 1 || tiempo > 200)
                    {
                        Console.WriteLine("El tiempo debe estar entre 1 y 200 horas.");
                        continue;
                    }
                    string[] partes = resolucion.ToLower().Split('x');
                    if (partes.Length != 2)
                    {
                        Console.WriteLine("Resolución inválida (usa ancho x alto).");
                        continue;
                    }

                    int ancho, alto;
                    bool okAncho = int.TryParse(partes[0], out ancho);
                    bool okAlto = int.TryParse(partes[1], out alto);

                    if (!okAncho || !okAlto || ancho <= 0 || alto <= 0)
                    {
                        Console.WriteLine("Resolución inválida (números positivos).");
                        continue;
                    }
                    elemento = new Program(nombre, categoria, formato, tamano, resolucion, tiempo, complejidad);
                    Console.WriteLine(" Elemento creado con éxito.");
                }
                else if (opcion == 2)
                {
                    if (elemento == null)
                        Console.WriteLine("Primero crea un elemento (opción 1).");
                    else
                        elemento.GenerarReporteProduccion();
                }
            } while (opcion != 3);
            Console.WriteLine("Saliendo...");
        }
    }
}


