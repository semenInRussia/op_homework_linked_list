using System.Collections;

namespace LinkedList;

public class MyLinkedList<T> : IList<T>, IComparable, ICloneable
{
    private class Node(T value)
    {
        public T Value { get; set; } = value;
        public Node? Prev { get; set; } = null;
        public Node? Next { get; set; } = null;
    }

    private Node? head;
    private Node? tail;
    private int count;

    public MyLinkedList() { }

    public MyLinkedList(IEnumerable<T> collection)
    {
        foreach (var item in collection)
            Add(item);
    }

    public T this[int index]
    {
        get => GetNode(index).Value;
        set => GetNode(index).Value = value;
    }

    public int Count => count;

    public bool IsReadOnly => false;

    public void Add(T item)
    {
        var node = new Node(item);
        if (tail is null)
        {
            head = tail = node;
        }
        else
        {
            tail.Next = node;
            node.Prev = tail;
            tail = node;
        }
        count++;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (index == count)
        {
            Add(item);
            return;
        }

        var current = GetNode(index);
        var node = new Node(item)
        {
            Next = current,
            Prev = current.Prev
        };

        if (current.Prev is not null)
            current.Prev.Next = node;
        else
            head = node;

        current.Prev = node;
        count++;
    }

    public bool Remove(T item)
    {
        var node = FindNode(item);
        if (node is null) return false;
        Unlink(node);
        return true;
    }

    public void RemoveAt(int index)
    {
        var node = GetNode(index);
        Unlink(node);
    }

    public int IndexOf(T item)
    {
        int index = 0;
        for (var cur = head; cur is not null; cur = cur.Next, index++)
        {
            if (EqualityComparer<T>.Default.Equals(cur.Value, item))
                return index;
        }
        return -1;
    }

    public bool Contains(T item) => IndexOf(item) >= 0;

    public void CopyTo(T[] array, int index)
    {
        ArgumentNullException.ThrowIfNull(array);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (array.Length - index < count)
            throw new ArgumentException(
                "Destination array is not long enough to fit the source collection starting at the specified index.",
                nameof(index));

        for (var cur = head; cur is not null; cur = cur.Next)
            array[index++] = cur.Value;
    }

    public void Clear()
    {
        head = tail = null;
        count = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (var cur = head; cur is not null; cur = cur.Next)
            yield return cur.Value;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private Node GetNode(int index)
    {
        if (index < 0 || index >= count)
            throw new ArgumentOutOfRangeException(nameof(index));

        if (index < count / 2)
        {
            var node = head!;
            for (int i = 0; i < index; i++)
                node = node.Next!;
            return node;
        }
        else
        {
            var node = tail!;
            for (int i = count - 1; i > index; i--)
                node = node.Prev!;
            return node;
        }
    }

    private Node? FindNode(T item)
    {
        for (var cur = head; cur is not null; cur = cur.Next)
        {
            if (EqualityComparer<T>.Default.Equals(cur.Value, item))
                return cur;
        }
        return null;
    }

    private void Unlink(Node node)
    {
        if (node.Prev is not null)
            node.Prev.Next = node.Next;
        else
            head = node.Next;

        if (node.Next is not null)
            node.Next.Prev = node.Prev;
        else
            tail = node.Prev;

        count--;
    }

    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        if (obj is not MyLinkedList<T> other)
            throw new ArgumentException("Object is not a MyLinkedList<T>", nameof(obj));

        return count.CompareTo(other.count);
    }

    public object Clone() => new MyLinkedList<T>(this);

    public void Sort(IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        if (count <= 1) return;

        head = MergeSort(head!, comparer);

        tail = head;
        while (tail!.Next is not null)
            tail = tail.Next;
    }

    private Node MergeSort(Node node, IComparer<T> comparer)
    {
        if (node.Next is null) return node;

        var mid = GetMid(node);
        var right = mid.Next;
        mid.Next = null;
        right?.Prev = null;

        var left = MergeSort(node, comparer);
        var rightSorted = MergeSort(right!, comparer);

        return Merge(left, rightSorted, comparer);
    }

    private static Node GetMid(Node node)
    {
        Node? slow = node;
        Node? fast = node.Next;

        while (fast is not null && fast.Next is not null)
        {
            slow = slow!.Next;
            fast = fast.Next.Next;
        }
        return slow!;
    }

    private static Node Merge(Node left, Node right, IComparer<T> comparer)
    {
        var dummy = new Node(default!);
        var tail = dummy;

        while (left is not null && right is not null)
        {
            if (comparer.Compare(left.Value, right.Value) <= 0)
            {
                tail.Next = left;
                left.Prev = tail;
                left = left.Next!;
            }
            else
            {
                tail.Next = right;
                right.Prev = tail;
                right = right.Next!;
            }
            tail = tail.Next!;
        }

        tail.Next = left ?? right;
        tail.Next?.Prev = tail;

        var result = dummy.Next!;
        result.Prev = null;
        return result;
    }
}
