using System.Reflection;
using LinkedList;

internal class Program
{
  private class MutableInt
  {
    public int Value;
  }

  private static void Main(string[] args)
  {
    static int id(int x) => x;

    var std = Tests.Test(new List<int>(), id);
    var mine = Tests.Test(new MyLinkedList<int>(), id);
    Console.WriteLine("Тесты идентичны: " + (std == mine));

    Console.WriteLine(mine);

    Console.WriteLine("\n--- Демонстрация интерфейсов ---");

    var a = new MyLinkedList<int> { 1, 2, 3 };
    var b = new MyLinkedList<int> { 4, 5 };
    Console.WriteLine($"a.CompareTo(b) = {a.CompareTo(b)}"); // 1
    Console.WriteLine($"b.CompareTo(a) = {b.CompareTo(a)}"); // -1
    Console.WriteLine($"a.CompareTo(null) = {a.CompareTo(null)}"); // 1

    var clone = (MyLinkedList<int>)a.Clone();
    clone.Add(999);
    Console.WriteLine($"orig count={a.Count} clone count={clone.Count}");

    var mutable = new MutableInt { Value = 42 };
    var listRef = new MyLinkedList<MutableInt> { mutable };
    var cloneRef = (MyLinkedList<MutableInt>)listRef.Clone();
    cloneRef[0].Value = 999;
    Console.WriteLine($"После изменения клона: orig[0].Value = {listRef[0].Value}");

    var unsorted = new MyLinkedList<int> { 5, 3, 8, 1, 9 };
    unsorted.Sort();
    Console.WriteLine("Sort() по возрастанию: " + string.Join(", ", unsorted));

    unsorted.Sort(Comparer<int>.Create((x, y) => y.CompareTo(x)));
    Console.WriteLine("Sort(reverse): " + string.Join(", ", unsorted));

    var unsorted_lists = new MyLinkedList<MyLinkedList<int>>
    {
      new () {1, 2, 3},
      new () {2, 3},
    };
    unsorted_lists.Sort();
    var sorted_lists = new MyLinkedList<MyLinkedList<int>>
    {
      new () {2, 3},
      new () {1, 2, 3},
    };
    if (unsorted_lists != sorted_lists)
    {
      Console.WriteLine("Списки списков не сортируются");
      Environment.Exit(1);
    }
  }
}
