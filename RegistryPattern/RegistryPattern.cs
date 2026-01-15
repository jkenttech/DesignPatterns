public class RegistryPattern
{
  public Dictionary<string, Action> exporter = new();
  
  public RegistryPattern(){
    RegisterExporter("json", ExportJson);
    RegisterExporter("pdf", ExportPdf);
  }

  public void RegisterExporter(string format, Action function) => exporter.Add(format, function);
  public void ExportJson() => Console.WriteLine("Exporting json");
  public void ExportPdf() => Console.WriteLine("Exporting pdf");

  public void Export(string fileType){
    try{
      exporter[fileType]();
    } catch(Exception error){
      Console.ForegroundColor = ConsoleColor.Red;
      Console.Error.WriteLine(error);
      Console.ResetColor();
      Console.WriteLine($"Filetype '{fileType}' not registered");
    }
  }
}

public class Program{
  static void Main(string[] args){
    RegistryPattern registry = new();
    Array.ForEach(args, fileType => registry.Export(fileType));
  }
}
