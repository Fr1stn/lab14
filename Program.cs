Console.Write("Введите путь к файлу: ");
string path = Console.ReadLine();  //C:\File\File.txt    C:\File\Null.txt
if (string.IsNullOrWhiteSpace(path))
{
    Console.WriteLine("Путь не может быть пустым!");
    return;
}
else if (!File.Exists(path))
{
    Console.WriteLine("Файл не найден!");
    return;
}
string filetext = File.ReadAllText(path);
Console.WriteLine();
Console.WriteLine($"Вывод текста из файла: {filetext}");
Console.WriteLine();
try
{
    string newpath = @"C:\Repositories\lab14\lab14\New File.txt";
    File.WriteAllText(newpath, filetext);
    Console.WriteLine();
    Console.WriteLine("Файл был успешно создан. Текст был записан в новый файл.");
}
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}

