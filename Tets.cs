using System.Text;

namespace LinkedList;

class Tests
{
  public static string Test<T>(IList<T> list) where T : notnull
  {
    var sb = new StringBuilder();
    using var writer = new StringWriter(sb);
    var original = Console.Out;
    Console.SetOut(writer);

    list.Add((T)(object)10);
    list.Add((T)(object)20);
    list.Add((T)(object)30);
    list.Insert(1, (T)(object)99);
    list.Remove((T)(object)20);
    list[0] = (T)(object)555;

    Console.WriteLine("Count: " + list.Count);
    Console.WriteLine("Contains 99: " + list.Contains((T)(object)99));
    Console.WriteLine("IndexOf 99: " + list.IndexOf((T)(object)99));
    Console.Write("Elements: ");
    foreach (var x in list) Console.Write(x + " ");
    Console.WriteLine();
    Console.WriteLine("Join: " + string.Join(", ", list));

    Console.SetOut(original);
    return sb.ToString();
  }
}
