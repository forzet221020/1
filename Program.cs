using System;

public class ArrayQueue
{
    private string?[] _items;
    private int _head;
    private int _tail;
    private int _count;
    private int _capacity;

    public ArrayQueue(int capacity)
    {
        _capacity = capacity;
        _items = new string[capacity];
        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public bool IsFull() => _count == _capacity;
    public bool IsEmpty() => _count == 0;

    public bool Enqueue(string item)
    {
        if (IsFull()) return false;
        _items[_tail] = item;
        _tail = (_tail + 1) % _capacity;
        _count++;
        return true;
    }

    public string Dequeue()
    {
        if (IsEmpty()) throw new InvalidOperationException("Queue is empty");
        string item = _items[_head]!;
        _items[_head] = null;
        _head = (_head + 1) % _capacity;
        _count--;
        return item;
    }

    public void Display()
    {
        if (IsEmpty())
        {
            Console.WriteLine("Empty");
            return;
        }

        int current = _head;
        for (int i = 0; i < _count; i++)
        {
            Console.Write(_items[current] + " ");
            current = (current + 1) % _capacity;
        }
        Console.WriteLine();
    }
}

public class Program
{
    public static void Main()
    {
        var queue = new ArrayQueue(5);

        queue.Enqueue("one");
        queue.Enqueue("two");
        queue.Enqueue("three");
        Console.WriteLine("Queue after enqueue:");
        queue.Display();

        Console.WriteLine("Dequeue: " + queue.Dequeue());
        Console.WriteLine("Queue after dequeue:");
        queue.Display();

        queue.Enqueue("four");
        queue.Enqueue("five");
        queue.Enqueue("six");
        Console.WriteLine("Queue after enqueue more items:");
        queue.Display();

        while (!queue.IsEmpty())
        {
            Console.WriteLine("Dequeue: " + queue.Dequeue());
        }

        Console.WriteLine("Final queue:");
        queue.Display();
    }
}