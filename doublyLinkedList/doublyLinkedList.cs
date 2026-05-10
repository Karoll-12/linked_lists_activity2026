using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text;

namespace doublyList;

public class doublyLinkedList<T>

{
    private Node<T>? _head;
    private Node<T>? _tail;

    public void InsertAtBeginning(T data)
    {
        var newNode = new Node<T>(data);

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Next = _head;

            _head.Previous = newNode;

            _head = newNode;
        }
    }

    public void InsertAtEnding(T data)
    {
        var newNode = new Node<T>(data);

        if (_tail == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            _tail.Next = newNode;

            newNode.Previous = _tail;

            _tail = newNode;
        }
    }

    public void InsertOrdered(T data)
    {
        // Lista vacía
        if (_head == null)
        {
            InsertAtBeginning(data);
            return;
        }

        // Insertar al inicio
        if (Comparer<T>.Default.Compare(data, _head.Data!) < 0)
        {
            InsertAtBeginning(data);
            return;
        }

        var current = _head;

        while (current.Next != null &&
               Comparer<T>.Default.Compare(current.Next.Data!, data) < 0)
        {
            current = current.Next;
        }

        // Insertar al final
        if (current.Next == null)
        {
            InsertAtEnding(data);
        }
        else
        {
            var newNode = new Node<T>(data);

            newNode.Next = current.Next;

            newNode.Previous = current;

            current.Next.Previous = newNode;

            current.Next = newNode;
        }
    }

    public override string ToString()
    {
        var current = _head;

        string result = "";

        while (current != null)
        {
            result += $"{current.Data} -> ";

            current = current.Next;
        }

        result += "null";

        return result;
    }

    public string ToStringReverse()
    {
        var current = _tail;

        string result = "";

        while (current != null)
        {
            result += $"{current.Data} -> ";

            current = current.Previous;
        }

        result += "null";

        return result;
    }

    public bool Contains(T data)
    {
        var current = _head;

        while (current != null)
        {
            if (current.Data!.Equals(data))
            {
                return true;
            }

            current = current.Next;
        }

        return false;
    }

    public void Remove(T data)
    {
        var current = _head;

        while (current != null)
        {
            if (current.Data!.Equals(data))
            {
                // cabeza
                if (current == _head)
                {
                    _head = _head.Next;

                    if (_head != null)
                    {
                        _head.Previous = null;
                    }
                }

                // cola
                else if (current == _tail)
                {
                    _tail = _tail.Previous;

                    if (_tail != null)
                    {
                        _tail.Next = null;
                    }
                }

                // medio
                else
                {
                    current.Previous!.Next = current.Next;

                    current.Next!.Previous = current.Previous;
                }

                return;
            }

            current = current.Next;
        }
    }

    public void RemoveAll(T data)
    {
        while (Contains(data))
        {
            Remove(data);
        }
    }

    public void Reverse()
    {
        Node<T>? current = _head;

        Node<T>? temp = null;

        while (current != null)
        {
            temp = current.Previous;

            current.Previous = current.Next;

            current.Next = temp;

            current = current.Previous;
        }

        temp = _head;

        _head = _tail;

        _tail = temp;
    }

    public void ShowModes()
    {
        var current = _head;

        int max = 0;

        // Buscar frecuencia máxima
        while (current != null)
        {
            int count = 0;

            var aux = _head;

            while (aux != null)
            {
                if (aux.Data!.Equals(current.Data))
                {
                    count++;
                }

                aux = aux.Next;
            }

            if (count > max)
            {
                max = count;
            }

            current = current.Next;
        }

        Console.WriteLine("Moda(s):");

        current = _head;

        List<T> printed = new List<T>();

        while (current != null)
        {
            int count = 0;

            var aux = _head;

            while (aux != null)
            {
                if (aux.Data!.Equals(current.Data))
                {
                    count++;
                }

                aux = aux.Next;
            }

            if (count == max && !printed.Contains(current.Data!))
            {
                Console.WriteLine(current.Data);

                printed.Add(current.Data!);
            }

            current = current.Next;
        }
    }

    public void ShowGraph()
    {
        var current = _head;

        List<T> printed = new List<T>();

        while (current != null)
        {
            // Evitar repetir
            if (!printed.Contains(current.Data!))
            {
                int count = 0;

                var aux = _head;

                while (aux != null)
                {
                    if (aux.Data!.Equals(current.Data))
                    {
                        count++;
                    }

                    aux = aux.Next;
                }

                Console.Write(current.Data + " ");

                for (int i = 0; i < count; i++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();

                printed.Add(current.Data!);
            }

            current = current.Next;
        }
    }
}