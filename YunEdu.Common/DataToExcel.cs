using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using COM.Excel;
using Excel;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;

namespace YunEdu.Common
{
	// Token: 0x0200001F RID: 31
	public class DataToExcel
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000B4CC File Offset: 0x0000A4CC
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000B4C2 File Offset: 0x0000A4C2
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

		// Token: 0x060000EE RID: 238 RVA: 0x0000B4E4 File Offset: 0x0000A4E4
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

		// Token: 0x060000EF RID: 239 RVA: 0x0000B5F4 File Offset: 0x0000A5F4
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
					DataColumn dataColumn2 = (DataColumn)obj3;
					num2++;
					bool flag = dataColumn2.DataType == Type.GetType("System.DateTime");
					if (flag)
					{
						application.Cells[num, num2] = Convert.ToDateTime(dataRow[dataColumn2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						worksheet.get_Range(application.Cells[num, num2], application.Cells[num, num2]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
					}
					else
					{
						bool flag2 = dataColumn2.DataType == Type.GetType("System.String");
						if (flag2)
						{
							application.Cells[num, num2] = "'" + dataRow[dataColumn2.ColumnName].ToString();
							worksheet.get_Range(application.Cells[num, num2], application.Cells[num, num2]).HorizontalAlignment = XlVAlign.xlVAlignCenter;
						}
						else
						{
							application.Cells[num, num2] = dataRow[dataColumn2.ColumnName].ToString();
						}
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
			bool flag3 = worksheet != null;
			if (flag3)
			{
				Marshal.ReleaseComObject(worksheet);
				worksheet = null;
			}
			bool flag4 = workbook != null;
			if (flag4)
			{
				Marshal.ReleaseComObject(workbook);
				workbook = null;
			}
			bool flag5 = application != null;
			if (flag5)
			{
				Marshal.ReleaseComObject(application);
				application = null;
			}
			GC.Collect();
			return text;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000BEA8 File Offset: 0x0000AEA8
		public void KillExcelProcess()
		{
			Process[] processesByName = Process.GetProcessesByName("Excel");
			foreach (Process process in processesByName)
			{
				DateTime startTime = process.StartTime;
				bool flag = startTime > this.beforeTime && startTime < this.afterTime;
				if (flag)
				{
					process.Kill();
				}
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000BF10 File Offset: 0x0000AF10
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
					bool flag = enumerator2.Key.ToString().Trim() == text5;
					if (flag)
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
					bool flag2 = dataColumn2.DataType == Type.GetType("System.DateTime");
					if (flag2)
					{
						object obj5 = Convert.ToDateTime(dataRow[dataColumn2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
					else
					{
						object obj6 = dataRow[dataColumn2.ColumnName].ToString();
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj6, ref num4);
					}
				}
			}
			int num7 = cExcelFile.CloseFile();
			return text;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000C24C File Offset: 0x0000B24C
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
					bool flag = enumerator2.Key.ToString().Trim() == text5;
					if (flag)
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
					bool flag2 = dataColumn2.DataType == Type.GetType("System.DateTime");
					if (flag2)
					{
						object obj5 = Convert.ToDateTime(dataRow[dataColumn2.ColumnName].ToString()).ToString("yyyy-MM-dd");
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj5, ref num4);
					}
					else
					{
						object obj6 = dataRow[dataColumn2.ColumnName].ToString();
						cExcelFile.WriteValue(ref valueTypes, ref cellFont, ref cellAlignment, ref cellHiddenLocked, ref num5, ref num6, ref obj6, ref num4);
					}
				}
			}
			int num7 = cExcelFile.CloseFile();
			return text;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000C570 File Offset: 0x0000B570
		private void ClearFile(string FilePath)
		{
			string[] files = Directory.GetFiles(FilePath);
			bool flag = files.Length > 10;
			if (flag)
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

		// Token: 0x060000F4 RID: 244 RVA: 0x0000C5C8 File Offset: 0x0000B5C8
		private void excel_(string fileautoname, string filepath, string sql_qian, string sql_hou, string sql_ChineseToEnglish)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000C5CC File Offset: 0x0000B5CC
		public string yesorno(string name, string sql)
		{
			return "";
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000C5E4 File Offset: 0x0000B5E4
		public static void ExportEasy(System.Data.DataTable dtSource, string strFieldName, string strFileName, string rootPath)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			bool flag = strFieldName.Equals("");
			if (flag)
			{
				foreach (object obj in dtSource.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					hssfrow.CreateCell(dataColumn.Ordinal).SetCellValue(dataColumn.ColumnName);
				}
			}
			else
			{
				int num = 0;
				foreach (string cellValue in strFieldName.Split(new char[]
				{
					','
				}))
				{
					hssfrow.CreateCell(num).SetCellValue(cellValue);
					num++;
				}
			}
			for (int j = 0; j < dtSource.Rows.Count; j++)
			{
				hssfrow = (HSSFRow)hssfsheet.CreateRow(j + 1);
				for (int k = 0; k < dtSource.Columns.Count; k++)
				{
					hssfrow.CreateCell(k).SetCellValue(dtSource.Rows[j][k].ToString());
				}
			}
			string text = rootPath;
			foreach (string text2 in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				bool flag2 = !text2.Equals("") && !text2.Contains(".") && !text2.Contains(":");
				if (flag2)
				{
					text = text + "\\" + text2;
					bool flag3 = !Directory.Exists(text.Replace("\\\\", "\\"));
					if (flag3)
					{
						Directory.CreateDirectory(text);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000C874 File Offset: 0x0000B874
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
			bool flag = rowEnumerator.MoveNext();
			if (flag)
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					bool flag2 = hssfcell != null;
					if (flag2)
					{
						dataTable.Columns.Add(hssfcell.ToString().Trim());
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < (int)hssfrow2.LastCellNum; j++)
					{
						try
						{
							HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
							bool flag3 = hssfcell2 == null;
							if (flag3)
							{
								dataRow[j] = null;
							}
							else
							{
								try
								{
									switch (hssfcell2.CellType)
									{
									case CellType.NUMERIC:
									{
										bool flag4 = DateUtil.IsCellDateFormatted(hssfcell2);
										if (flag4)
										{
											dataRow[j] = hssfcell2.DateCellValue;
										}
										else
										{
											dataRow[j] = hssfcell2.NumericCellValue;
										}
										goto IL_1AC;
									}
									case CellType.STRING:
										dataRow[j] = hssfcell2.StringCellValue.Trim();
										goto IL_1AC;
									case CellType.BOOLEAN:
										dataRow[j] = hssfcell2.BooleanCellValue;
										goto IL_1AC;
									}
									dataRow[j] = hssfcell2.ToString();
									IL_1AC:;
								}
								catch
								{
									CellType cachedFormulaResultType = hssfcell2.CachedFormulaResultType;
									CellType cellType = cachedFormulaResultType;
									if (cellType != CellType.NUMERIC)
									{
										if (cellType != CellType.BLANK)
										{
											if (cellType != CellType.ERROR)
											{
												dataRow[j] = hssfcell2.ToString();
											}
											else
											{
												dataRow[j] = ErrorEval.GetText((int)hssfcell2.ErrorCellValue);
											}
										}
										else
										{
											dataRow[j] = hssfcell2.BooleanCellValue;
										}
									}
									else
									{
										bool flag5 = DateUtil.IsCellDateFormatted(hssfcell2);
										if (flag5)
										{
											dataRow[j] = hssfcell2.DateCellValue.ToString("yyyy-MM-dd hh:MM:ss");
										}
										else
										{
											dataRow[j] = hssfcell2.NumericCellValue;
										}
									}
								}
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

		// Token: 0x060000F8 RID: 248 RVA: 0x0000CB88 File Offset: 0x0000BB88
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
			bool flag = hssfsheet.LastRowNum > 0;
			if (flag)
			{
				int num = 0;
				while (rowEnumerator.MoveNext())
				{
					num++;
					bool flag2 = num == 1;
					if (flag2)
					{
						HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
						DataRow dataRow = dataTable.NewRow();
						for (int i = 0; i <= (int)hssfrow.LastCellNum; i++)
						{
							HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
							bool flag3 = hssfcell == null;
							if (flag3)
							{
								dataRow[0] = null;
							}
							else
							{
								dataTable.Columns.Add(hssfcell.ToString());
							}
						}
					}
					else
					{
						HSSFRow hssfrow2 = (HSSFRow)rowEnumerator.Current;
						DataRow dataRow2 = dataTable.NewRow();
						bool flag4 = true;
						try
						{
							for (int j = 0; j < dataTable.Columns.Count; j++)
							{
								HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
								bool flag5 = hssfcell2 == null;
								if (flag5)
								{
									dataRow2[j] = null;
								}
								else
								{
									flag4 = false;
									dataRow2[j] = hssfcell2.ToString();
								}
							}
						}
						catch (Exception ex)
						{
							throw;
						}
						bool flag6 = !flag4;
						if (flag6)
						{
							dataTable.Rows.Add(dataRow2);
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

		// Token: 0x04000036 RID: 54
		private int titleColorindex = 15;

		// Token: 0x04000037 RID: 55
		private DateTime beforeTime;

		// Token: 0x04000038 RID: 56
		private DateTime afterTime;
	}
}
