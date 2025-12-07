using System.Text;

namespace LinkedList;

class Tests
{
  private static string CaptureOutput(Action action)
  {
    var sb = new StringBuilder();
    var writer = new StringWriter(sb);
    var original = Console.Out;

    try
    {
      Console.SetOut(writer);
      action();
    }
    finally
    {
      Console.SetOut(original);
    }

    return sb.ToString();
  }

  public static string Test<T>(IList<T> list, Func<int, T> f)
  {
    return CaptureOutput(() =>
    {
      list.Add(f(10));
      list.Add(f(20));
      list.Add(f(30));
      list.Insert(1, f(99));
      list.Remove(f(20));
      list.RemoveAt(0);
      list.Insert(0, f(555));
      list[1] = f(777);

      var arr = new T[10];
      list.CopyTo(arr, 3);

      Console.WriteLine("Count: " + list.Count);
      Console.WriteLine("Contains 99: " + list.Contains(f(99)));
      Console.WriteLine("IndexOf 777: " + list.IndexOf(f(777)));

      Console.Write("Elements: ");
      foreach (var x in list) Console.Write(x + " ");
      Console.WriteLine();
      Console.WriteLine("Join: " + string.Join(", ", list));
      Console.WriteLine("CopyTo check (arr[3..]): " + string.Join(" ", arr[3..(3 + list.Count)]));

      list.Clear();
      Console.WriteLine("After Clear Count: " + list.Count);
      list.Add(f(1));
      list.Add(f(2));
      list.Add(f(3));

      Console.WriteLine("\n--- Проверка исключений ---");
      try { list[3] = f(69); Console.WriteLine("ОШИБКА: index == Count не бросил"); }
      catch (ArgumentOutOfRangeException) { Console.WriteLine("OK: index == Count -> ArgumentOutOfRangeException"); }

      try { list[-1] = f(69); Console.WriteLine("ОШИБКА: отрицательный индекс не бросил"); }
      catch (ArgumentOutOfRangeException) { Console.WriteLine("OK: отрицательный индекс -> ArgumentOutOfRangeException"); }

      try { list.RemoveAt(10); Console.WriteLine("ОШИБКА: RemoveAt за пределами не бросил"); }
      catch (ArgumentOutOfRangeException) { Console.WriteLine("OK: RemoveAt за пределами -> ArgumentOutOfRangeException"); }
    });
  }
}
