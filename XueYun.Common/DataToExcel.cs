using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using COM.Excel;
using Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace XueYun.Common
{
	// Token: 0x02000018 RID: 24
	public class DataToExcel
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000381B File Offset: 0x00001A1B
		public int TitleColorIndex
		{
			get
			{
				return this.titleColorindex;
			}
			set
			{
				this.titleColorindex = value;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003840 File Offset: 0x00001A40
		public void CreateExcel()
		{
			Application application = new ApplicationClass();
			application.Application.Workbooks.Add(true);
			application.Cells[1, 1] = "第1行第1列";
			application.Cells[1, 2] = "第1行第2列";
			application.Cells[2, 1] = "第2行第1列";
			application.Cells[2, 2] = "第2行第2列";
			application.Cells[3, 1] = "第3行第1列";
			application.Cells[3, 2] = "第3行第2列";
			application.ActiveWorkbook.SaveAs("./tt.xls", XlFileFormat.xlExcel9795, null, null, false, false, XlSaveAsAccessMode.xlNoChange, null, null, null, null, null);
			application.Visible = true;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003950 File Offset: 0x00001B50
		public string OutputExcel(System.Data.DataTable dt, string strTitle, string FilePath)
		{
			this.beforeTime = DateTime.Now;
			int num = 4;
			int num2 = 1;
			Application application = new ApplicationClass();
			_Workbook workbook = application.Workbooks.Add(true);
			_Worksheet worksheet = (_Worksheet)workbook.ActiveSheet;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				num2++;
				application.Cells[4, num2] = dataColumn.ColumnName;
				worksheet.get_Range(application.Cells[4, num2], application.Cells[4, num2]).Font.Bold = true;
				worksheet.get_Range(application.Cells[4, num2], application.Cells[4, num2]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
				worksheet.get_Range(application.Cells[4, num2], application.Cells[4, num2]).Select();
				worksheet.get_Range(application.Cells[4, num2], application.Cells[4, num2]).Interior.ColorIndex = this.titleColorindex;
			}
			foreach (object obj2 in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				num++;
				num2 = 1;
				foreach (object obj3 in dt.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj3;
					num2++;
					if (dataColumn.DataType == Type.GetType("System.DateTime"))
					{
						application.Cells[num, num2] = Convert.ToDateTime(dataRow[dataColumn.ColumnName].ToString()).ToString("yyyy-MM-dd");
						worksheet.get_Range(application.Cells[num, num2], application.Cells[num, num2]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
					}
					else if (dataColumn.DataType == Type.GetType("System.String"))
					{
						application.Cells[num, num2] = "'" + dataRow[dataColumn.ColumnName].ToString();
						worksheet.get_Range(application.Cells[num, num2], application.Cells[num, num2]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
					}
					else
					{
						application.Cells[num, num2] = dataRow[dataColumn.ColumnName].ToString();
					}
				}
			}
			int num3 = num + 1;
			int num4 = 2;
			application.Cells[num3, 2] = "合计";
			worksheet.get_Range(application.Cells[num3, 2], application.Cells[num3, 2]).HorizontalAlignment = XlHAlign.xlHAlignCenter;
			worksheet.get_Range(application.Cells[num3, num4], application.Cells[num3, num2]).Select();
			application.Cells[2, 2] = strTitle;
			worksheet.get_Range(application.Cells[2, 2], application.Cells[2, 2]).Font.Bold = true;
			worksheet.get_Range(application.Cells[2, 2], application.Cells[2, 2]).Font.Size = 22;
			worksheet.get_Range(application.Cells[4, 2], application.Cells[num3, num2]).Select();
			worksheet.get_Range(application.Cells[4, 2], application.Cells[num3, num2]).Columns.AutoFit();
			worksheet.get_Range(application.Cells[2, 2], application.Cells[2, num2]).Select();
			worksheet.get_Range(application.Cells[2, 2], application.Cells[2, num2]).HorizontalAlignment = XlHAlign.xlHAlignCenterAcrossSelection;
			worksheet.get_Range(application.Cells[4, 2], application.Cells[num3, num2]).Borders.LineStyle = 1;
			worksheet.get_Range(application.Cells[4, 2], application.Cells[num3, 2]).Borders[XlBordersIndex.xlEdgeLeft].Weight = XlBorderWeight.xlThick;
			worksheet.get_Range(application.Cells[4, 2], application.Cells[4, num2]).Borders[XlBordersIndex.xlEdgeTop].Weight = XlBorderWeight.xlThick;
			worksheet.get_Range(application.Cells[4, num2], application.Cells[num3, num2]).Borders[XlBordersIndex.xlEdgeRight].Weight = XlBorderWeight.xlThick;
			worksheet.get_Range(application.Cells[num3, 2], application.Cells[num3, num2]).Borders[XlBordersIndex.xlEdgeBottom].Weight = XlBorderWeight.xlThick;
			this.afterTime = DateTime.Now;
			this.ClearFile(FilePath);
			string text = DateTime.Now.ToString("yyyyMMddHHmmssff") + ".xls";
			application.ActiveWorkbook.SaveAs(FilePath + text, XlFileFormat.xlExcel9795, null, null, false, false, XlSaveAsAccessMode.xlNoChange, null, null, null, null, null);
			workbook.Close(null, null, null);
			application.Workbooks.Close();
			application.Quit();
			if (worksheet != null)
			{
				Marshal.ReleaseComObject(worksheet);
				worksheet = null;
			}
			if (workbook != null)
			{
				Marshal.ReleaseComObject(workbook);
				workbook = null;
			}
			if (application != null)
			{
				Marshal.ReleaseComObject(application);
				application = null;
			}
			GC.Collect();
			return text;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000422C File Offset: 0x0000242C
		public void KillExcelProcess()
		{
			Process[] processesByName = Process.GetProcessesByName("Excel");
			foreach (Process process in processesByName)
			{
				DateTime startTime = process.StartTime;
				if (startTime > this.beforeTime && startTime < this.afterTime)
				{
					process.Kill();
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000042A0 File Offset: 0x000024A0
		public string DataExcel(System.Data.DataTable dt, string strTitle, string FilePath, Hashtable nameList)
		{
			cExcelFile cExcelFile = new cExcelFile();
			this.ClearFile(FilePath);
			string text = DateTime.Now.ToString("yyyyMMddHHmmssff") + ".xls";
			cExcelFile.CreateFile(FilePath + text);
			cExcelFile.PrintGridLines = false;
			cExcelFile.MarginTypes marginTypes = cExcelFile.MarginTypes.xlsTopMargin;
			cExcelFile.MarginTypes marginTypes2 = cExcelFile.MarginTypes.xlsLeftMargin;
			cExcelFile.MarginTypes marginTypes3 = cExcelFile.MarginTypes.xlsRightMargin;
			cExcelFile.MarginTypes marginTypes4 = cExcelFile.MarginTypes.xlsBottomMargin;
			double num = 1.5;
			cExcelFile.SetMargin(ref marginTypes, ref num);
			cExcelFile.SetMargin(ref marginTypes2, ref num);
			cExcelFile.SetMargin(ref marginTypes3, ref num);
			cExcelFile.SetMargin(ref marginTypes4, ref num);
			cExcelFile.FontFormatting fontFormatting = cExcelFile.FontFormatting.xlsNoFormat;
			string text2 = "宋体";
			short num2 = 9;
			cExcelFile.SetFont(ref text2, ref num2, ref fontFormatting);
			byte b = 1;
			byte b2 = 12;
			short num3 = 12;
			cExcelFile.SetColumnWidth(ref b, ref b2, ref num3);
			string text3 = "页眉";
			string text4 = "页脚";
			cExcelFile.SetHeader(ref text3);
			cExcelFile.SetFooter(ref text4);
			cExcelFile.ValueTypes valueTypes = cExcelFile.ValueTypes.xlsText;
			cExcelFile.CellFont cellFont = cExcelFile.CellFont.xlsFont0;
			cExcelFile.CellAlignment cellAlignment = cExcelFile.CellAlignment.xlsCentreAlign;
			cExcelFile.CellHiddenLocked cellHiddenLocked = cExcelFile.CellHiddenLocked.xlsNormal;
			int num4 = 1;
			int num5 = 1;
			int num6 = 0;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				num6++;
				string text5 = dataColumn.ColumnName.Trim();
				object obj2 = text5;
				IDictionaryEnumerator enumerator2 = nameList.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Key.ToString().Trim() == text5)
					{
						obj2 = enumerator2.Value;
					}
				}
				cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj2, ref num4);
			}
			foreach (object obj3 in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj3;
				num5++;
				num6 = 0;
				foreach (object obj4 in dt.Columns)
				{
					DataColumn dataColumn2 = (DataColumn)obj4;
					num6++;
					if (dataColumn2.DataType == Type.GetType("System.DateTime"))
					{
						object obj5 = Convert.ToDateTime(dataRow[dataColumn2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
					else
					{
						object obj5 = dataRow[dataColumn2.ColumnName].ToString();
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
				}
			}
			int num7 = cExcelFile.CloseFile();
			return text;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004608 File Offset: 0x00002808
		public string DataExcelCustom(System.Data.DataTable dt, string strTitle, string FilePath, Hashtable nameList)
		{
			cExcelFile cExcelFile = new cExcelFile();
			string text = strTitle + ".xls";
			cExcelFile.CreateFile(FilePath + text);
			cExcelFile.PrintGridLines = false;
			cExcelFile.MarginTypes marginTypes = cExcelFile.MarginTypes.xlsTopMargin;
			cExcelFile.MarginTypes marginTypes2 = cExcelFile.MarginTypes.xlsLeftMargin;
			cExcelFile.MarginTypes marginTypes3 = cExcelFile.MarginTypes.xlsRightMargin;
			cExcelFile.MarginTypes marginTypes4 = cExcelFile.MarginTypes.xlsBottomMargin;
			double num = 1.5;
			cExcelFile.SetMargin(ref marginTypes, ref num);
			cExcelFile.SetMargin(ref marginTypes2, ref num);
			cExcelFile.SetMargin(ref marginTypes3, ref num);
			cExcelFile.SetMargin(ref marginTypes4, ref num);
			cExcelFile.FontFormatting fontFormatting = cExcelFile.FontFormatting.xlsNoFormat;
			string text2 = "宋体";
			short num2 = 9;
			cExcelFile.SetFont(ref text2, ref num2, ref fontFormatting);
			byte b = 1;
			byte b2 = 12;
			short num3 = 12;
			cExcelFile.SetColumnWidth(ref b, ref b2, ref num3);
			string text3 = "页眉";
			string text4 = "页脚";
			cExcelFile.SetHeader(ref text3);
			cExcelFile.SetFooter(ref text4);
			cExcelFile.ValueTypes valueTypes = cExcelFile.ValueTypes.xlsText;
			cExcelFile.CellFont cellFont = cExcelFile.CellFont.xlsFont0;
			cExcelFile.CellAlignment cellAlignment = cExcelFile.CellAlignment.xlsCentreAlign;
			cExcelFile.CellHiddenLocked cellHiddenLocked = cExcelFile.CellHiddenLocked.xlsNormal;
			int num4 = 1;
			int num5 = 1;
			int num6 = 0;
			foreach (object obj in dt.Columns)
			{
				DataColumn dataColumn = (DataColumn)obj;
				num6++;
				string text5 = dataColumn.ColumnName.Trim();
				object obj2 = text5;
				IDictionaryEnumerator enumerator2 = nameList.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Key.ToString().Trim() == text5)
					{
						obj2 = enumerator2.Value;
					}
				}
				cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj2, ref num4);
			}
			foreach (object obj3 in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj3;
				num5++;
				num6 = 0;
				foreach (object obj4 in dt.Columns)
				{
					DataColumn dataColumn2 = (DataColumn)obj4;
					num6++;
					if (dataColumn2.DataType == Type.GetType("System.DateTime"))
					{
						object obj5 = Convert.ToDateTime(dataRow[dataColumn2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
					else
					{
						object obj5 = dataRow[dataColumn2.ColumnName].ToString();
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
				}
			}
			int num7 = cExcelFile.CloseFile();
			return text;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00004954 File Offset: 0x00002B54
		private void ClearFile(string FilePath)
		{
			string[] files = Directory.GetFiles(FilePath);
			if (files.Length > 10)
			{
				for (int i = 0; i < 10; i++)
				{
					try
					{
						File.Delete(files[i]);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000049B0 File Offset: 0x00002BB0
		private void excel_(string fileautoname, string filepath, string sql_qian, string sql_hou, string sql_ChineseToEnglish)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000049B4 File Offset: 0x00002BB4
		public string yesorno(string name, string sql)
		{
			return "";
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000049CC File Offset: 0x00002BCC
		public static void ExportEasy(System.Data.DataTable dtSource, string strFieldName, string strFileName, string rootPath)
		{
			string a = Path.GetExtension(strFileName).ToLower();
			IWorkbook workbook;
			if (a == ".xlsx")
			{
				workbook = new XSSFWorkbook();
			}
			else if (a == ".xls")
			{
				workbook = new HSSFWorkbook();
			}
			else
			{
				workbook = null;
			}
			if (workbook != null)
			{
				IDataFormat dataFormat = workbook.CreateDataFormat();
				ICellStyle cellStyle = workbook.CreateCellStyle();
				cellStyle.DataFormat = dataFormat.GetFormat("@");
				ISheet sheet = string.IsNullOrEmpty(dtSource.TableName) ? workbook.CreateSheet("Sheet1") : workbook.CreateSheet(dtSource.TableName);
				IRow row = sheet.CreateRow(0);
				for (int i = 0; i < dtSource.Columns.Count; i++)
				{
					ICell cell = row.CreateCell(i);
					cell.SetCellValue(dtSource.Columns[i].ColumnName);
				}
				for (int i = 0; i < dtSource.Rows.Count; i++)
				{
					IRow row2 = sheet.CreateRow(i + 1);
					for (int j = 0; j < dtSource.Columns.Count; j++)
					{
						ICell cell = row2.CreateCell(j);
						cell.CellStyle = cellStyle;
						cell.SetCellType(CellType.STRING);
						cell.SetCellValue(dtSource.Rows[i][j].ToString());
					}
				}
				string text = rootPath;
				foreach (string text2 in strFileName.Split(new char[]
				{
					'/'
				}))
				{
					if (!text2.Equals("") && !text2.Contains(".") && !text2.Contains(":"))
					{
						text = text + "\\" + text2;
						if (!Directory.Exists(text.Replace("\\\\", "\\")))
						{
							Directory.CreateDirectory(text);
						}
					}
				}
				using (new MemoryStream())
				{
					using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
					{
						workbook.Write(fileStream);
					}
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004C9C File Offset: 0x00002E9C
		public static System.Data.DataTable GetExcelData(string Path)
		{
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(Path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			System.Data.DataTable dataTable = new System.Data.DataTable();
			if (rowEnumerator.MoveNext())
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					if (hssfcell != null)
					{
						if (!dataTable.Columns.Contains(hssfcell.ToString().Trim()))
						{
							dataTable.Columns.Add(hssfcell.ToString().Trim(), Type.GetType("System.String"));
						}
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int i = 0; i < (int)hssfrow2.LastCellNum; i++)
					{
						try
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow2.GetCell(i);
							if (hssfcell == null)
							{
								dataRow[i] = null;
							}
							else
							{
								dataRow[i] = hssfcell.ToString();
							}
						}
						catch
						{
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004E60 File Offset: 0x00003060
		public static System.Data.DataTable ExcelToTable(string file)
		{
			System.Data.DataTable dataTable = new System.Data.DataTable();
			string a = Path.GetExtension(file).ToLower();
			using (FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read))
			{
				IWorkbook workbook;
				if (a == ".xlsx")
				{
					workbook = new XSSFWorkbook(fileStream);
				}
				else if (a == ".xls")
				{
					workbook = new HSSFWorkbook(fileStream);
				}
				else
				{
					workbook = null;
				}
				if (workbook == null)
				{
					return null;
				}
				ISheet sheetAt = workbook.GetSheetAt(0);
				IRow row = sheetAt.GetRow(sheetAt.FirstRowNum);
				List<int> list = new List<int>();
				for (int i = 0; i < (int)row.LastCellNum; i++)
				{
					object valueType = DataToExcel.GetValueType(row.GetCell(i));
					if (valueType == null || valueType.ToString() == string.Empty)
					{
						dataTable.Columns.Add(new DataColumn("Columns" + i.ToString(), Type.GetType("System.String")));
					}
					else if (!dataTable.Columns.Contains(valueType.ToString()))
					{
						dataTable.Columns.Add(new DataColumn(valueType.ToString(), Type.GetType("System.String")));
					}
					else
					{
						dataTable.Columns.Add(new DataColumn(valueType.ToString() + ".", Type.GetType("System.String")));
					}
					list.Add(i);
				}
				for (int i = sheetAt.FirstRowNum + 1; i <= sheetAt.LastRowNum; i++)
				{
					DataRow dataRow = dataTable.NewRow();
					bool flag = false;
					foreach (int num in list)
					{
						if (sheetAt.GetRow(i) != null)
						{
							dataRow[num] = DataToExcel.GetValueType(sheetAt.GetRow(i).GetCell(num));
							if (dataRow[num] != null && dataRow[num].ToString() != string.Empty)
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			return dataTable;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005148 File Offset: 0x00003348
		private static object GetValueType(ICell cell)
		{
			object result;
			if (cell == null)
			{
				result = null;
			}
			else
			{
				cell.SetCellType(CellType.STRING);
				result = cell.StringCellValue;
			}
			return result;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005178 File Offset: 0x00003378
		public static System.Data.DataTable getExcelData(string fileName, out int errCode)
		{
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			System.Data.DataTable dataTable = new System.Data.DataTable();
			errCode = 0;
			if (hssfsheet.LastRowNum > 0)
			{
				int num = 0;
				while (rowEnumerator.MoveNext())
				{
					num++;
					if (num == 1)
					{
						HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
						DataRow dataRow = dataTable.NewRow();
						for (int i = 0; i <= (int)hssfrow.LastCellNum; i++)
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
							if (hssfcell == null)
							{
								dataRow[0] = null;
							}
							else
							{
								dataTable.Columns.Add(hssfcell.ToString(), typeof(string));
							}
						}
					}
					else
					{
						HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
						DataRow dataRow = dataTable.NewRow();
						bool flag = true;
						try
						{
							for (int i = 0; i < dataTable.Columns.Count; i++)
							{
								HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
								if (hssfcell == null)
								{
									dataRow[i] = null;
								}
								else
								{
									flag = false;
									dataRow[i] = hssfcell.ToString();
								}
							}
						}
						catch (Exception ex)
						{
							throw;
						}
						if (!flag)
						{
							dataTable.Rows.Add(dataRow);
						}
					}
				}
			}
			else
			{
				errCode = 11;
			}
			return dataTable;
		}

		// Token: 0x04000076 RID: 118
		private int titleColorindex = 15;

		// Token: 0x04000077 RID: 119
		private DateTime beforeTime;

		// Token: 0x04000078 RID: 120
		private DateTime afterTime;
	}
}
