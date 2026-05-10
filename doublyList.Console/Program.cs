using doublyList;

var list = new doublyLinkedList<string>();

int option;

do
{
    Console.WriteLine();
    Console.WriteLine("===== MENÚ =====");

    Console.WriteLine("1. Adicionar");
    Console.WriteLine("2. Mostrar hacia adelante");
    Console.WriteLine("3. Mostrar hacia atrás");
    Console.WriteLine("4. Ordenar descendentemente");
    Console.WriteLine("5. Mostrar moda(s)");
    Console.WriteLine("6. Mostrar gráfico");
    Console.WriteLine("7. Existe");
    Console.WriteLine("8. Eliminar una ocurrencia");
    Console.WriteLine("9. Eliminar todas las ocurrencias");
    Console.WriteLine("0. Salir");

    Console.Write("Seleccione una opción: ");

    option = int.Parse(Console.ReadLine()!);

    switch (option)
    {
        // =====================================
        // ADICIONAR
        // =====================================
        case 1:

            Console.Write("Ingrese dato: ");

            string data = Console.ReadLine()!;

            list.InsertOrdered(data);

            break;

        // =====================================
        // MOSTRAR ADELANTE
        // =====================================
        case 2:

            Console.WriteLine();
            Console.WriteLine(list.ToString());

            break;

        // =====================================
        // MOSTRAR ATRÁS
        // =====================================
        case 3:

            Console.WriteLine();
            Console.WriteLine(list.ToStringReverse());

            break;

        // =====================================
        // ORDENAR DESCENDENTE
        // =====================================
        case 4:

            list.Reverse();

            Console.WriteLine("Lista invertida");

            break;

        // =====================================
        // MODAS
        // =====================================
        case 5:

            list.ShowModes();

            break;

        // =====================================
        // GRÁFICO
        // =====================================
        case 6:

            list.ShowGraph();

            break;

        // =====================================
        // EXISTE
        // =====================================
        case 7:

            Console.Write("Buscar dato: ");

            string search = Console.ReadLine()!;

            if (list.Contains(search))
            {
                Console.WriteLine("Sí existe");
            }
            else
            {
                Console.WriteLine("No existe");
            }

            break;

        // =====================================
        // ELIMINAR UNA OCURRENCIA
        // =====================================
        case 8:

            Console.Write("Eliminar dato: ");

            string remove = Console.ReadLine()!;

            list.Remove(remove);

            Console.WriteLine("Dato eliminado");

            break;

        // =====================================
        // ELIMINAR TODAS
        // =====================================
        case 9:

            Console.Write("Eliminar dato: ");

            string removeAll = Console.ReadLine()!;

            list.RemoveAll(removeAll);

            Console.WriteLine("Todas las ocurrencias eliminadas");

            break;

        // =====================================
        // SALIR
        // =====================================
        case 0:

            Console.WriteLine("Fin del programa");

            break;

        default:

            Console.WriteLine("Opción inválida");

            break;
    }

} while (option != 0);