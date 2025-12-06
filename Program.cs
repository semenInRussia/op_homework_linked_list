using LinkedList;

var std = Tests.Test(new List<int>());
var mine = Tests.Test(new MyLinkedList<int>());
Console.WriteLine("Тесты идентичны: " + (std == mine)); // → true

Console.WriteLine("\n--- Демонстрация интерфейсов ---");

var a = new MyLinkedList<int> { 1, 2, 3 };
var b = new MyLinkedList<int> { 4, 5 };
Console.WriteLine($"a.CompareTo(b) = {a.CompareTo(b)}"); // 1

var clone = (MyLinkedList<int>)a.Clone();
clone.Add(999);
Console.WriteLine($"orig count={a.Count} clone count={clone.Count}"); // 3 and 4
Console.WriteLine("Клоны независимы — ссылки на узлы не пересекаются");

var unsorted = new MyLinkedList<int> { 5, 3, 8, 1, 9 };
unsorted.Sort();
Console.WriteLine("Sort() по возрастанию: " + string.Join(", ", unsorted));

unsorted.Sort(Comparer<int>.Create((x, y) => y.CompareTo(x)));
Console.WriteLine("Sort(reverse): " + string.Join(", ", unsorted));
