using System;
using System.Collections;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000238 RID: 568
	public class HSSFOptimiser
	{
		// Token: 0x060014B5 RID: 5301 RVA: 0x00037DA4 File Offset: 0x00035FA4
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
				Sheet sheetAt = workbook.GetSheetAt(num6);
				IEnumerator rowEnumerator = sheetAt.GetRowEnumerator();
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow = (HSSFRow)obj;
					IEnumerator cellEnumerator = hssfrow.GetCellEnumerator();
					while (cellEnumerator.MoveNext())
					{
						object obj2 = cellEnumerator.Current;
						Cell cell = (HSSFCell)obj2;
						if (cell.CellType == CellType.STRING)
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

		// Token: 0x060014B6 RID: 5302 RVA: 0x00037FF0 File Offset: 0x000361F0
		public static void OptimiseCellStyles(HSSFWorkbook workbook)
		{
			short[] array = new short[workbook.Workbook.NumExFormats];
			bool[] array2 = new bool[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (short)i;
				array2[i] = false;
			}
			ExtendedFormatRecord[] array3 = new ExtendedFormatRecord[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array3[j] = workbook.Workbook.GetExFormatAt(j);
			}
			for (int k = 21; k < array.Length; k++)
			{
				int num = -1;
				int num2 = 0;
				while (num2 < k && num == -1)
				{
					ExtendedFormatRecord exFormatAt = workbook.Workbook.GetExFormatAt(num2);
					if (exFormatAt.Equals(array3[k]))
					{
						num = num2;
					}
					num2++;
				}
				if (num != -1)
				{
					array[k] = (short)num;
					array2[k] = true;
				}
			}
			for (int l = 21; l < array.Length; l++)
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
			for (int n = 21; n < array.Length; n++)
			{
				if (array2[n])
				{
					workbook.Workbook.RemoveExFormatRecord(array3[n]);
				}
			}
			for (int num5 = 0; num5 < workbook.NumberOfSheets; num5++)
			{
				HSSFSheet hssfsheet = (HSSFSheet)workbook.GetSheetAt(num5);
				IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow = (HSSFRow)obj;
					IEnumerator cellEnumerator = hssfrow.GetCellEnumerator();
					while (cellEnumerator.MoveNext())
					{
						object obj2 = cellEnumerator.Current;
						Cell cell = (HSSFCell)obj2;
						short xfindex = ((HSSFCell)cell).CellValueRecord.XFIndex;
						CellStyle cellStyleAt = workbook.GetCellStyleAt(array[(int)xfindex]);
						cell.CellStyle = cellStyleAt;
					}
				}
			}
		}
	}
}
