using System.IO;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using Microsoft.Office.Interop.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Diagnostics;

public class Data
{
    /// <value>Сила тока</value>
    float I;
    /// <value>Максимальное напряжение</value>
    float Umax;
    /// <value>Электомагнитная ассиметрия</value>
    float Assimetry;
    /// <value>Неравенство ротора</value>
    float Rotor;
    /// <value>Неравентсво статора</value>
    float Stator;
    /// <value>Неравенство сопротивления</value>
    float Resistance;
    /// <value>Квадратура</value>
    float Quadrature;
    /// <value>Наименование изделия</value>
    string NumberDevice;
    /// <value>Максимальное погрешность выходного напряжение</value>
    float Uexit;
    /// <value>Компенсационное напряжение</value>
    float Ucomp;
    /// <value>Класс изделия</value>
    float Class;
    /// <value>Выходное напряжение при угле 40градусов</value>
    float U40;
	float UMax1;
	float UMax2;
	float UMin;
    /// <value>Параметр процесса эксель</value>
    Excel.Application xlApp;
    /// <value>Параметр эксель книги</value>
    Excel.Workbook xlWorkbook;
    /// <value>Параметр эксель страницы</value>
    Excel._Worksheet xlWorksheet;
    /// <value>Параметр диапазона ячеек таблицы эксель</value>
    Excel.Range xlRange;
    /// <value>Список измерений на разных схемах включения</value>
    List<int> Corners = new List<int>();
    List<int> Res = new List<int>();
    /// <summary>Метод считывания данных с файла</summary>
    /// <param name="filename">наименование файла</param>
	/// <param name="deviceName">наименование прибора</param>
	/// <returns>код завершения программы</returns>
    public bool ReadFromFile(string filename,string deviceName)
	{
		if (!File.Exists(filename))
		{
			Console.WriteLine("Object not exist!");
			return false;
		}
		string[] str = File.ReadAllLines(filename);
		string temp = "";
		for (int i = 0; i < str[0].Length - 1; i++)
		{
			while(str[0][i] != '\'')
			{
                temp += str[0][i];
                i++;
            }
			if (str[0][i] == '\'')
			{
                Corners.Add(int.Parse(temp));
                temp = "";
				i++;
            }
			while(str[0][i] != ';')
			{
				if (str[0][i] != ',' && str[0][i] != ' ')
					temp += str[0][i];
				i++;
			}
            if (str[0][i] == ';')
			{
                Res.Add(int.Parse(temp));
                temp = "";
            }
		}
		for (int i = 0; i < str.Length; i++)
		{
			string tmp = "";
			for (int j = 0; j < str[i].Length; j++)
			{
				if (str[i][j] == '.')
				{
					tmp += ',';
				}
				else
					tmp += str[i][j];
			}
			if (tmp.Length > 1)
				str[i] = tmp;
		}
		try
		{
			if (deviceName == "SKT")
			{
				I = float.Parse(str[1]);
				Umax = float.Parse(str[2]);
				Assimetry = float.Parse(str[3]);
				Rotor = float.Parse(str[4]);
				Stator = float.Parse(str[5]);
				Resistance = float.Parse(str[6]);
				Quadrature = float.Parse(str[7]);
				NumberDevice = str[8];
			}
			if(deviceName == "45D20")
			{
                I = float.Parse(str[1]);
                Umax = float.Parse(str[2]);
                Uexit = float.Parse(str[3]);
                Ucomp = float.Parse(str[4]);
                U40 = float.Parse(str[5]);
                Class = float.Parse(str[6]);
                NumberDevice = str[7];
            }
			if(deviceName == "265D")
			{
                
                UMin = float.Parse(str[1]);
				UMax1 = float.Parse(str[2]);
				UMax2 = float.Parse(str[3]);
				Quadrature = float.Parse(str[4]);
                I = float.Parse(str[5]);
                NumberDevice = str[6];
            }
		} 
		catch 
		{
            Console.WriteLine("Ошибка чтения данных. Проверьте правильность заполнения данных.");
            return false;
        }
        return true;
	}
    /// <summary>Конструктор с открытием файла для записи</summary>
    /// <param name="fileRead">наименование файла для открытия и записи</param>
    public Data(string fileRead)
	{
		xlApp = new Excel.Application();
		xlApp.Visible = false;
		xlApp.DisplayAlerts = false;
		xlApp.ScreenUpdating = false;
		xlWorkbook = xlApp.Workbooks.Open(fileRead);
		xlWorksheet = xlWorkbook.Sheets[1];
		xlRange = xlWorksheet.UsedRange;

        I = 0;
        Umax = 0;
        Assimetry = 0;
        Rotor = 0;
        Stator = 0;
        Resistance = 0;
        Quadrature = 0;
        NumberDevice = "";

        Uexit = 0;
        Ucomp = 0;
        Class = 0;
        U40 = 0;
    }
    /// <summary>Метод создания новой таблицы</summary>
    /// <param name="filepath">путь для создания файла</param>
    public static void CreateFile(string filepath)
	{
		// Create a spreadsheet document by supplying the filepath.
		// By default, AutoSave = true, Editable = true, and Type = xlsx.
		SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filepath, SpreadsheetDocumentType.Workbook);

		// Add a WorkbookPart to the document.
		WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
		workbookPart.Workbook = new DocumentFormat.OpenXml.Spreadsheet.Workbook();

		// Add a WorksheetPart to the WorkbookPart.
		WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
		worksheetPart.Worksheet = new DocumentFormat.OpenXml.Spreadsheet.Worksheet(new SheetData());

		// Add Sheets to the Workbook.
		DocumentFormat.OpenXml.Spreadsheet.Sheets sheets = workbookPart.Workbook.AppendChild(new DocumentFormat.OpenXml.Spreadsheet.Sheets());

		// Append a new worksheet and associate it with the workbook.
		Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "report" };
		sheets.Append(sheet);

		workbookPart.Workbook.Save();

		// Dispose the document.
		spreadsheetDocument.Dispose();
	}
    /// <summary>Метод сохранения файла</summary>
    /// <param name="fileWrite">название файла для сохранения</param>
    public void SaveFile(string fileWrite)
	{
        xlWorkbook.SaveAs(fileWrite);
        //cleanup
        GC.Collect();
        GC.WaitForPendingFinalizers();
        //release com objects to fully kill excel process from running in the background
        Marshal.ReleaseComObject(xlRange);
        Marshal.ReleaseComObject(xlWorksheet);

        //close and release
        xlWorkbook.Close();
        Marshal.ReleaseComObject(xlWorkbook);

        //quit and release
        xlApp.Quit();
        Marshal.ReleaseComObject(xlApp);

        System.Diagnostics.Process[] process = System.Diagnostics.Process.GetProcessesByName("Excel");
        foreach (System.Diagnostics.Process p in process)
        {
            if (!string.IsNullOrEmpty(p.ProcessName))
            {
                try
                {
                    p.Kill();
                }
                catch { }
            }
        }
    }
    /// <summary>Метод записи данных в файл</summary>
    /// <param name="fileRead">файл для записи</param>
    /// <param name="deviceName">наименование прибора</param>
	/// <returns>код завершения программы</returns>
    public bool WriteToFile(string fileRead,string deviceName)
	{
		xlApp.ScreenUpdating = false;
		if (deviceName == "45D20")
		{
			int k = 11;

			if (!File.Exists(fileRead))
			{
				Console.WriteLine("Excel not exist!");
				return false;
			}

			while (xlRange.Cells[k, 10] != null && xlRange.Cells[k, 10].Value2 != null)
			{
				k++;
				if (k > 41 && k < 46) k = 46;
			}

			if (k > 63)
			{
				Console.WriteLine("Документ переполнен . . .");
				return false;
			}
			if (k > 45)
			{
				xlWorksheet.Cells[k, 1] = k - 14;
			}
			else
			{
				xlWorksheet.Cells[k, 1] = k - 10;
			}
			xlWorksheet.Cells[k, 2] = NumberDevice;
            xlWorksheet.Cells[k, 3] = "СТУ";
            xlWorksheet.Cells[k, 10] = I;
			xlWorksheet.Cells[k, 11] = Umax;
			int t = 12;
			foreach (var Corns in Corners)
			{
				xlWorksheet.Cells[k, t] = Corns;
				t++;
			}

			xlWorksheet.Cells[k, 28] = Uexit;
            xlWorksheet.Cells[k, 29] = Ucomp;
            xlWorksheet.Cells[k, 32] = Class;
            xlWorksheet.Cells[k, 33] = U40/1000;
            xlWorksheet.Cells[k, 34] = "СТУ";

            xlApp.Visible = false;
			xlApp.UserControl = false;
			Corners.Clear();
			return true;
		}
		if (deviceName == "SKT")
		{
			int k = 10;
			bool clas = false;
			if (Assimetry > 10 || Quadrature > 150 || Rotor > 10 || Stator > 10 || Resistance > 10) clas = true;

			if (!File.Exists(fileRead))
			{
				Console.WriteLine("Excel not exist!");
				return false;
			}
            while (xlRange.Cells[k, 3] != null && xlRange.Cells[k, 3].Value2 != null)
            {
                k++;
            }

            if (k > 31)
			{
				Console.WriteLine("Документ переполнен . . .");
				return false;
			}
			
			xlWorksheet.Cells[k, 3] = NumberDevice;
            xlWorksheet.Cells[k + 27, 3] = NumberDevice;
            xlWorksheet.Cells[k, 4] = I;
			xlWorksheet.Cells[k, 5] = Umax;
			int t = 6;
			foreach (var Corns in Corners)
			{
				xlWorksheet.Cells[k, t] = Corns;
				t++;
			}

			if (clas)
			{
                xlWorksheet.Cells[k, 2] = 2;
				xlWorksheet.Cells[k + 27, 2] = 2;
                xlWorksheet.Cells[k, 20] = Assimetry;
                xlWorksheet.Cells[k, 27] = Quadrature;
            }
            else
			{
                xlWorksheet.Cells[k, 2] = 1;
				xlWorksheet.Cells[k + 27, 2] = 1;
                xlWorksheet.Cells[k, 19] = Assimetry;
                xlWorksheet.Cells[k, 26] = Quadrature;
            }
            xlWorksheet.Cells[k, 21] = Rotor;
			xlWorksheet.Cells[k, 23] = Stator;
			xlWorksheet.Cells[k, 25] = Resistance;
            xlWorksheet.Cells[k, 28] = "СТУ";


            xlApp.Visible = false;
			xlApp.UserControl = false;
			Corners.Clear();
			return true;
		}
		if (deviceName == "265D")
		{
			int k = 11;
			bool clas = false;
			if (UMin > 5 || Quadrature > 100) clas = true;

			if (!File.Exists(fileRead))
			{
				Console.WriteLine("Excel not exist!");
				return false;
			}

			while (xlRange.Cells[k, 1] != null && xlRange.Cells[k, 1].Value2 != null)
			{
				k++;
				if (k > 41 && k < 46) k += 4;

            }
            if (k > 63)
			{
				Console.WriteLine("Документ переполнен . . .");
				return false;
			}
			if (k > 45)
			{
				xlWorksheet.Cells[k, 1] = k - 14;
			}
			else
			{
				xlWorksheet.Cells[k, 1] = k - 10;
			}

			xlWorksheet.Cells[k, 2] = NumberDevice;
			xlWorksheet.Cells[k, 26] = I;
			if (clas)
			{
				xlWorksheet.Cells[k, 13] = UMin;
                xlWorksheet.Cells[k, 25] = Quadrature;
            }
			else
			{
                xlWorksheet.Cells[k, 12] = UMin;
                xlWorksheet.Cells[k, 24] = Quadrature;
            }
            int t = 14;
			for (int i = 0; i < Corners.Count; i++)
			{
                xlWorksheet.Cells[k, t] = Corners[i] + "\' " + Res[i];
                t++;
            }
            xlWorksheet.Cells[k, 22] = UMax1;
            xlWorksheet.Cells[k, 23] = UMax2;
            xlApp.Visible = false;
            xlApp.UserControl = false;
            Corners.Clear();
			Res.Clear();
            return true;
        }
        return false;
	}
	~Data()
	{
        
    }
}