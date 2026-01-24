class Program
{
  public static void Main(string[] args)
  {
    DelegateExample dg = new();
  }
}

class DelegateExample
{
  public delegate void Callback(string message);

  public static void DelegateMethod(string message)
  {
    Console.WriteLine(message);
  }

  public DelegateExample()
  {
    Callback callback = DelegateMethod;
    callback("Hello World");
  }
}
