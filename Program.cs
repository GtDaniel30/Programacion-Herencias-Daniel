using System.Security.Cryptography.X509Certificates;

internal class Program
{
    static Robot[] fabrica = new Robot[10];
    static Random rnd = new Random();

    static string GenerarNombre()
    {
        string nombre;
        bool repetido;

        do
        {
            repetido = false;
            nombre = "" +
                     (char)rnd.Next(65, 91) +
                     (char)rnd.Next(65, 91) +
                     rnd.Next(100, 1000);

            for (int i = 0; i < fabrica.Length; i++)
            {
                if (fabrica[i] != null && fabrica[i].ObtenerNombre() == nombre)
                {
                    repetido = true;
                }
            }

        } while (repetido);

        return nombre;
    }


    private static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.WriteLine("\n--- FABRICA DE ROBOTS ---");
            Console.WriteLine("1. Crear robot");
            Console.WriteLine("2. Reestablecer robot");
            Console.WriteLine("3. Ver robot en posición");
            Console.WriteLine("4. Eliminar robot");
            Console.WriteLine("5. Listar robots");
            Console.WriteLine("0. Salir");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: CrearRobot(); break;
                case 2: ReestablecerRobot(); break;
                case 3: VerRobot(); break;
                case 4: EliminarRobot(); break;
                case 5: ListarRobots(); break;
            }

        } while (opcion != 0);


    }

class Robot
{
    protected string nombre;
    protected string modelo;

    public string ObtenerNombre()
    {
        return nombre;
    }

    public string ObtenerModelo()
    {
        return modelo;
    }

    public void AsignarNombre(string nuevoNombre)
    {
        nombre = nuevoNombre;
    }

}

    class R2D2 : Robot
    {
        int energia;

        public R2D2()
        {
            modelo = "R2D2";
            energia = 100;
        }

        public void ActivarRadar()
        {
            Console.WriteLine("Radar activado");
        }

        public void Rodar()
        {
            Console.WriteLine("R2D2 está rodando");
        }
    }

    class C3PO : Robot
    {
        int idiomas;

        public C3PO()
        {
            modelo = "C3PO";
            idiomas = 6;
        }

        public void AñadirIdioma()
        {
            idiomas++;
        }

        public void Saludar()
        {
            Console.WriteLine("Saludos, humano");
        }
    }

    class BB8 : Robot
    {
        int blindaje;

        public BB8()
        {
            modelo = "BB8";
            blindaje = 50;
        }

        public void ActivarArmas()
        {
            Console.WriteLine("Armas activadas");
        }

        public void Disparar()
        {
            Console.WriteLine("Disparando");
        }
    }

    static void CrearRobot()
    {
        for (int i = 0; i < fabrica.Length; i++)
        {
            if (fabrica[i] == null)
            {
                int tipo = rnd.Next(3);
                Robot r;

                if (tipo == 0) r = new R2D2();
                else if (tipo == 1) r = new C3PO();
                else r = new BB8();

                r.AsignarNombre(GenerarNombre());
                fabrica[i] = r;

                Console.WriteLine("Robot creado en posición " + i);
                return;
            }
        }

        Console.WriteLine("Fábrica llena");
    }


    static void ReestablecerRobot()
    {
        Console.WriteLine("Posición:");
        int pos = int.Parse(Console.ReadLine());

        if (pos >= 0 && pos < fabrica.Length && fabrica[pos] != null)
        {
            fabrica[pos].AsignarNombre(GenerarNombre());
            Console.WriteLine("Robot reestablecido");
        }
        else
        {
            Console.WriteLine("Posición inválida");
        }
    }

    static void VerRobot()
    {
        Console.WriteLine("Posición:");
        int pos = int.Parse(Console.ReadLine());

        if (pos >= 0 && pos < fabrica.Length && fabrica[pos] != null)
        {
            Console.WriteLine("Nombre: " + fabrica[pos].ObtenerNombre());
            Console.WriteLine("Modelo: " + fabrica[pos].ObtenerModelo());
        }
        else
        {
            Console.WriteLine("No hay robot");
        }
    }

    static void EliminarRobot()
    {
        Console.WriteLine("Posición:");
        int pos = int.Parse(Console.ReadLine());

        if (pos >= 0 && pos < fabrica.Length)
        {
            fabrica[pos] = null;
            Console.WriteLine("Robot eliminado");
        }
    }

    static void ListarRobots()
    {
        for (int i = 0; i < fabrica.Length; i++)
        {
            if (fabrica[i] != null)
            {
                Console.WriteLine(i + ": " +
                    fabrica[i].ObtenerNombre() + " - " +
                    fabrica[i].ObtenerModelo());
            }
            else
            {
                Console.WriteLine(i + ": vacío");
            }
        }
    }

}