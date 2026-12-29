using System;
using Excel = Microsoft.Office.Interop.Excel;

internal class Program
{
    /// <summary>
    /// Конструктор
    /// </summary>
    /// <param name="args">наименование прибора для конвертации данных</param>
    [STAThread]
	private static void Main(string[] args)
	{
        string[] temp = new string[2];
        temp[0] = "265D";
        try
        {//проверка наименования прибора
            if (args[0] == "SKT")
            {
                convertSKT(args);//запускаем конвертацию с СКТ-232Б
            }
            else if (args[0] == "45D20")
            {
                convert45D20(args);//запускаем конвертацию с 45Д-20-2
            }
            else if (args[0] == "265D")
            {
                convertSKT265(args);
            }
            else
            {

            }

        } 
        catch 
        {
            if(args.Length == 0)
            {
                Console.WriteLine("Ошибка не указан параметр");
                Console.WriteLine(args.Length);
            }
            else
            {
                Console.WriteLine("Ошибка обработки файлов  - " + args[0]);
            }
            Console.ReadKey();
        }
    }

    /// <summary>Метод конвертации данных с прибора 45Д-20-2 в таблицу</summary>
    /// <param name="args">наименование прибора для конвертации данных</param>
    private static void convert45D20(string[] args)
	{
        int i = 0;

        string[] files = Directory.GetFiles(Directory.GetCurrentDirectory(), "45D20" + i.ToString() + ".txt");
        if (files.Length <= 0)
        {
            Console.WriteLine("Нет файлов для отчёта 45D20");
            Console.WriteLine("Нажмите любую клавишу . . .");
            Console.ReadKey();
            return;
        }
        string FileTxt = files[0];
        Data Converter = new Data(Directory.GetCurrentDirectory() + "\\_Reports\\Report1.xlsx");
        while (File.Exists(FileTxt))
        {
            if (!Converter.ReadFromFile(FileTxt,args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "_Reports\\*.xlsx");
            string Report = files[0];
            if (!Converter.WriteToFile(Report, args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            i++;
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "45D20" + i.ToString() + ".txt");
            if (files.Length <= 0)
            {
                break;
            }
            FileTxt = files[0];
        }
        DateTime date = DateTime.Now;
        string Date = DateTime.Today.ToString("d") + "_";
        Date += date.TimeOfDay.ToString().Replace(':', '.');
        string path = Directory.GetCurrentDirectory() + "\\_Reports\\report" + Date + ".xlsx";
        Converter.SaveFile(path);
        i = 0;
        files = Directory.GetFiles(Directory.GetCurrentDirectory(), "45D20" + i.ToString() + ".txt");
        FileTxt = files[0];
        while (File.Exists(FileTxt))
        {
            try
            {
                File.Delete(FileTxt);
                i++;
                files = Directory.GetFiles(Directory.GetCurrentDirectory(), "45D20" + i.ToString() + ".txt");
                if (files != null)
                    FileTxt = files[0];
            }
            catch { }
        }

        Console.WriteLine("Готово!");
        Console.WriteLine("Нажмите любую клавишу . . .");
        Console.ReadKey();
    }

    /// <summary> Метод ковертации данных с прибора СКТ-232Б в таблицу</summary>
    /// <param name="args">наименование прибора для конвертации данных</param>
    private static void convertSKT(string[] args)
	{
        int i = 0;

        string[] files = Directory.GetFiles(Directory.GetCurrentDirectory(), "232B" + i.ToString() + ".txt");
        if (files.Length <= 0)
        {
            Console.WriteLine("Нет файлов для отчёта 232B");
            Console.WriteLine("Нажмите любую клавишу . . .");
            Console.ReadKey();
            return;
        }
        string FileTxt = files[0];
        Data Converter = new Data(Directory.GetCurrentDirectory() + "\\_Reports\\Report.xlsx");
        while (File.Exists(FileTxt))
        {
            if (!Converter.ReadFromFile(FileTxt, args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "_Reports\\*.xlsx");
            string Report = files[0];
            if (!Converter.WriteToFile(Report, args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            i++;
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "232B" + i.ToString() + ".txt");
            if (files.Length <= 0)
            {
                break;
            }
            FileTxt = files[0];
        }
        DateTime date = DateTime.Now;
        string Date = DateTime.Today.ToString("d") + "_";
        Date += date.TimeOfDay.ToString().Replace(':', '.');
        string path = Directory.GetCurrentDirectory() + "\\_Reports\\report" + Date + ".xlsx";
        Converter.SaveFile(path);
        i = 0;
        files = Directory.GetFiles(Directory.GetCurrentDirectory(), "232B" + i.ToString() + ".txt");
        FileTxt = files[0];
        while (File.Exists(FileTxt))
        {
            try
            {
                File.Delete(FileTxt);
                i++;
                files = Directory.GetFiles(Directory.GetCurrentDirectory(), "232B" + i.ToString() + ".txt");
                if (files != null)
                    FileTxt = files[0];
            }
            catch{}
        }

        Console.WriteLine("Готово!");
        Console.WriteLine("Нажмите любую клавишу . . .");
        Console.ReadKey();
    }
    /// <summary> Метод ковертации данных с прибора СКТ-265Д в таблицу</summary>
    /// <param name="args">наименование прибора для конвертации данных</param>
    private static void convertSKT265(string[] args)
    {
        int i = 0;
        string[] files = Directory.GetFiles(Directory.GetCurrentDirectory(), "265D" + i.ToString() + ".txt");
        if (files.Length <= 0)
        {
            Console.WriteLine("Нет файлов для отчёта 265D");
            Console.WriteLine("Нажмите любую клавишу . . .");
            Console.ReadKey();
            return;
        }
        string FileTxt = files[0];
        Data Converter = new Data(Directory.GetCurrentDirectory() + "\\_Reports\\Report2.xlsx");
        while (File.Exists(FileTxt))
        {
            if (!Converter.ReadFromFile(FileTxt, args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "_Reports\\*.xlsx");
            string Report = files[0];
            if (!Converter.WriteToFile(Report, args[0]))
            {
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                return;
            }
            i++;
            files = Directory.GetFiles(Directory.GetCurrentDirectory(), "265D" + i.ToString() + ".txt");
            if (files.Length <= 0)
            {
                break;
            }
            FileTxt = files[0];
        }
        DateTime date = DateTime.Now;
        string Date = DateTime.Today.ToString("d") + "_";
        Date += date.TimeOfDay.ToString().Replace(':', '.');
        string path = Directory.GetCurrentDirectory() + "\\_Reports\\report" + Date + ".xlsx";
        Converter.SaveFile(path);
        i = 0;
        files = Directory.GetFiles(Directory.GetCurrentDirectory(), "265D" + i.ToString() + ".txt");
        FileTxt = files[0];
        while (File.Exists(FileTxt))
        {
            try
            {
                File.Delete(FileTxt);
                i++;
                files = Directory.GetFiles(Directory.GetCurrentDirectory(), "265D" + i.ToString() + ".txt");
                if (files != null)
                    FileTxt = files[0];
            }
            catch { }
        }

        Console.WriteLine("Готово!");
        Console.WriteLine("Нажмите любую клавишу . . .");
        Console.ReadKey();
    }
}