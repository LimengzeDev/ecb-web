using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000372 RID: 882
	public class HSSFOptimiser
	{
		// Token: 0x060022B8 RID: 8888 RVA: 0x00072E24 File Offset: 0x00071024
		public static void OptimiseFonts(HSSFWorkbook workbook)
		{
			short[] array = new short[workbook.Workbook.NumberOfFontRecords + 1];
			bool[] array2 = new bool[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (short)i;
				array2[i] = false;
			}
			FontRecord[] array3 = new FontRecord[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				if (j != 4)
				{
					array3[j] = workbook.Workbook.GetFontRecordAt(j);
				}
			}
			for (int k = 5; k < array.Length; k++)
			{
				int num = -1;
				int num2 = 0;
				while (num2 < k && num == -1)
				{
					if (num2 != 4)
					{
						FontRecord fontRecordAt = workbook.Workbook.GetFontRecordAt(num2);
						if (fontRecordAt.SameProperties(array3[k]))
						{
							num = num2;
						}
					}
					num2++;
				}
				if (num != -1)
				{
					array[k] = (short)num;
					array2[k] = true;
				}
			}
			for (int l = 5; l < array.Length; l++)
			{
				short num3 = array[l];
				short num4 = num3;
				for (int m = 0; m < (int)num3; m++)
				{
					if (array2[m])
					{
						num4 -= 1;
					}
				}
				array[l] = num4;
			}
			for (int n = 5; n < array.Length; n++)
			{
				if (array2[n])
				{
					workbook.Workbook.RemoveFontRecord(array3[n]);
				}
			}
			workbook.ResetFontCache();
			for (int num5 = 0; num5 < workbook.Workbook.NumExFormats; num5++)
			{
				ExtendedFormatRecord exFormatAt = workbook.Workbook.GetExFormatAt(num5);
				exFormatAt.FontIndex = array[(int)exFormatAt.FontIndex];
			}
			ArrayList arrayList = new ArrayList();
			for (int num6 = 0; num6 < workbook.NumberOfSheets; num6++)
			{
				ISheet sheetAt = workbook.GetSheetAt(num6);
				foreach (object obj in sheetAt)
				{
					IRow row = (IRow)obj;
					foreach (ICell cell in row)
					{
						if (cell.CellType == CellType.String)
						{
							HSSFRichTextString hssfrichTextString = (HSSFRichTextString)cell.RichStringCellValue;
							UnicodeString rawUnicodeString = hssfrichTextString.RawUnicodeString;
							if (!arrayList.Contains(rawUnicodeString))
							{
								short num7 = 5;
								while ((int)num7 < array.Length)
								{
									if (num7 != array[(int)num7])
									{
										rawUnicodeString.SwapFontUse(num7, array[(int)num7]);
									}
									num7 += 1;
								}
								arrayList.Add(rawUnicodeString);
							}
						}
					}
				}
			}
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000730AC File Offset: 0x000712AC
		public static void OptimiseCellStyles(HSSFWorkbook workbook)
		{
			short[] array = new short[workbook.Workbook.NumExFormats];
			bool[] array2 = new bool[array.Length];
			bool[] array3 = new bool[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = false;
				array[i] = (short)i;
				array3[i] = false;
			}
			ExtendedFormatRecord[] array4 = new ExtendedFormatRecord[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array4[j] = workbook.Workbook.GetExFormatAt(j);
			}
			for (int k = 21; k < array.Length; k++)
			{
				int num = -1;
				int num2 = 0;
				while (num2 < k && num == -1)
				{
					ExtendedFormatRecord exFormatAt = workbook.Workbook.GetExFormatAt(num2);
					if (exFormatAt.Equals(array4[k]))
					{
						num = num2;
					}
					num2++;
				}
				if (num != -1)
				{
					array[k] = (short)num;
					array3[k] = true;
				}
				if (num != -1)
				{
					array2[num] = true;
				}
			}
			for (int l = 0; l < workbook.NumberOfSheets; l++)
			{
				HSSFSheet hssfsheet = (HSSFSheet)workbook.GetSheetAt(l);
				foreach (object obj in hssfsheet)
				{
					IRow row = (IRow)obj;
					foreach (ICell cell in row)
					{
						HSSFCell hssfcell = (HSSFCell)cell;
						short xfindex = hssfcell.CellValueRecord.XFIndex;
						array2[(int)xfindex] = true;
					}
				}
			}
			for (int m = 21; m < array2.Length; m++)
			{
				if (!array2[m])
				{
					array3[m] = true;
					array[m] = 0;
				}
			}
			for (int n = 21; n < array.Length; n++)
			{
				short num3 = array[n];
				short num4 = num3;
				for (int num5 = 0; num5 < (int)num3; num5++)
				{
					if (array3[num5])
					{
						num4 -= 1;
					}
				}
				array[n] = num4;
			}
			int num6 = array.Length;
			int num7 = 0;
			for (int num8 = 21; num8 < num6; num8++)
			{
				if (array3[num8 + num7])
				{
					workbook.Workbook.RemoveExFormatRecord(num8);
					num8--;
					num6--;
					num7++;
				}
			}
			for (int num9 = 0; num9 < workbook.NumberOfSheets; num9++)
			{
				HSSFSheet hssfsheet2 = (HSSFSheet)workbook.GetSheetAt(num9);
				foreach (object obj2 in hssfsheet2)
				{
					IRow row2 = (IRow)obj2;
					foreach (ICell cell2 in row2)
					{
						short xfindex2 = ((HSSFCell)cell2).CellValueRecord.XFIndex;
						ICellStyle cellStyleAt = workbook.GetCellStyleAt(array[(int)xfindex2]);
						cell2.CellStyle = cellStyleAt;
					}
				}
			}
		}
	}
}
