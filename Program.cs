using System;

class Program
{
    static void Main()
    {
        string[] descripcion = new string[100];
        decimal[] monto = new decimal[100];

        int cantidad = 0;
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("      REGISTRO DE GASTOS");
            Console.WriteLine("================================");
            Console.WriteLine("1. Agregar gasto");
            Console.WriteLine("2. Listar gastos");
            Console.WriteLine("3. Buscar gasto");
            Console.WriteLine("4. Salir");
            Console.WriteLine("================================");

            Console.Write("Seleccione una opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    // AGREGAR GASTO

                    Console.Write("\nIngrese la descripción: ");
                    string nuevaDescripcion = Console.ReadLine();

                    Console.Write("Ingrese el monto: Q");
                    decimal nuevoMonto = Convert.ToDecimal(Console.ReadLine());

                    if (string.IsNullOrWhiteSpace(nuevaDescripcion) ||
                        nuevoMonto <= 0)
                    {
                        Console.WriteLine("\nDatos inválidos.");
                    }
                    else
                    {
                        descripcion[cantidad] = nuevaDescripcion;
                        monto[cantidad] = nuevoMonto;

                        cantidad++;

                        Console.WriteLine("\nGasto agregado correctamente.");
                    }

                    Console.ReadKey();
                    break;

                case 2:
                    // LISTAR GASTOS

                    Console.WriteLine("\n--- LISTA DE GASTOS ---");

                    if (cantidad == 0)
                    {
                        Console.WriteLine("No hay gastos.");
                    }
                    else
                    {
                        decimal total = 0;

                        Console.WriteLine("\n#   Descripción        Monto");

                        for (int i = 0; i < cantidad; i++)
                        {
                            Console.WriteLine(
                                (i + 1) + "   " +
                                descripcion[i] + "        Q" +
                                monto[i].ToString("0.00"));

                            total = total + monto[i];
                        }

                        Console.WriteLine("\nTotal gastado: Q" +
                                          total.ToString("0.00"));
                    }

                    Console.ReadKey();
                    break;

                case 3:
                    // BUSCAR GASTO

                    Console.Write("\nIngrese la descripción a buscar: ");
                    string busqueda = Console.ReadLine();

                    bool encontrado = false;

                    for (int i = 0; i < cantidad; i++)
                    {
                        if (descripcion[i].ToLower()
                            .Contains(busqueda.ToLower()))
                        {
                            Console.WriteLine(
                                "Encontrado: " +
                                descripcion[i] +
                                " (Q" +
                                monto[i].ToString("0.00") +
                                ")");

                            encontrado = true;
                        }
                    }

                    if (!encontrado)
                    {
                        Console.WriteLine("Sin coincidencias.");
                    }

                    Console.ReadKey();
                    break;

                case 4:
                    // SALIR

                    Console.WriteLine("\nPrograma finalizado.");
                    break;

                default:
                    Console.WriteLine("\nOpción inválida.");
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 4);
    }
}