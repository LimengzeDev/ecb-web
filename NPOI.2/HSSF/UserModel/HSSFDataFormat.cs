using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200031E RID: 798
	[Serializable]
	public class HSSFDataFormat : DataFormat
	{
		// Token: 0x06001D7B RID: 7547 RVA: 0x000541D4 File Offset: 0x000523D4
		public HSSFDataFormat(InternalWorkbook workbook)
		{
			this.workbook = workbook;
			foreach (object obj in workbook.Formats)
			{
				FormatRecord formatRecord = (FormatRecord)obj;
				int num = this.formats.Count;
				while (this.formats.Count <= (int)formatRecord.GetIndexCode())
				{
					this.formats.Add(null);
					num++;
				}
				this.formats[(int)formatRecord.GetIndexCode()] = formatRecord.GetFormatString();
			}
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x00054268 File Offset: 0x00052468
		private static List<string> CreateBuiltinFormats()
		{
			List<string> list = new List<string>();
			list.Insert(0, "General");
			list.Insert(1, "0");
			list.Insert(2, "0.00");
			list.Insert(3, "#,##0");
			list.Insert(4, "#,##0.00");
			list.Insert(5, "($#,##0_);($#,##0)");
			list.Insert(6, "($#,##0_);[Red]($#,##0)");
			list.Insert(7, "($#,##0.00);($#,##0.00)");
			list.Insert(8, "($#,##0.00_);[Red]($#,##0.00)");
			list.Insert(9, "0%");
			list.Insert(10, "0.00%");
			list.Insert(11, "0.00E+00");
			list.Insert(12, "# ?/?");
			list.Insert(13, "# ??/??");
			list.Insert(14, "m/d/yy");
			list.Insert(15, "d-mmm-yy");
			list.Insert(16, "d-mmm");
			list.Insert(17, "mmm-yy");
			list.Insert(18, "h:mm AM/PM");
			list.Insert(19, "h:mm:ss AM/PM");
			list.Insert(20, "h:mm");
			list.Insert(21, "h:mm:ss");
			list.Insert(22, "m/d/yy h:mm");
			list.Insert(23, "0x17");
			list.Insert(24, "0x18");
			list.Insert(25, "0x19");
			list.Insert(26, "0x1a");
			list.Insert(27, "0x1b");
			list.Insert(28, "0x1c");
			list.Insert(29, "0x1d");
			list.Insert(30, "0x1e");
			list.Insert(31, "0x1f");
			list.Insert(32, "0x20");
			list.Insert(33, "0x21");
			list.Insert(34, "0x22");
			list.Insert(35, "0x23");
			list.Insert(36, "0x24");
			list.Insert(37, "(#,##0_);(#,##0)");
			list.Insert(38, "(#,##0_);[Red](#,##0)");
			list.Insert(39, "(#,##0.00_);(#,##0.00)");
			list.Insert(40, "(#,##0.00_);[Red](#,##0.00)");
			list.Insert(41, "_(*#,##0_);_(*(#,##0);_(* \"-\"_);_(@_)");
			list.Insert(42, "_($*#,##0_);_($*(#,##0);_($* \"-\"_);_(@_)");
			list.Insert(43, "_(*#,##0.00_);_(*(#,##0.00);_(*\"-\"??_);_(@_)");
			list.Insert(44, "_($*#,##0.00_);_($*(#,##0.00);_($*\"-\"??_);_(@_)");
			list.Insert(45, "mm:ss");
			list.Insert(46, "[h]:mm:ss");
			list.Insert(47, "mm:ss.0");
			list.Insert(48, "##0.0E+0");
			list.Insert(49, "@");
			return list;
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000544FD File Offset: 0x000526FD
		public static List<string> GetBuiltinFormats()
		{
			return HSSFDataFormat.builtinFormats;
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00054504 File Offset: 0x00052704
		public static short GetBuiltinFormat(string format)
		{
			if (format.ToUpper().Equals("TEXT"))
			{
				format = "@";
			}
			short result = -1;
			for (short num = 0; num <= 49; num += 1)
			{
				string text = HSSFDataFormat.builtinFormats[(int)num];
				if (text != null && text.Equals(format))
				{
					result = num;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x00054558 File Offset: 0x00052758
		public short GetFormat(string format)
		{
			if (format.ToUpper().Equals("TEXT"))
			{
				format = "@";
			}
			IEnumerator enumerator;
			int num;
			if (!this.movedBuiltins)
			{
				enumerator = HSSFDataFormat.builtinFormats.GetEnumerator();
				num = 0;
				while (enumerator.MoveNext())
				{
					num++;
					int num2 = this.formats.Count;
					while (this.formats.Count < num + 1)
					{
						this.formats.Add(null);
						num2++;
					}
					this.formats[num] = (enumerator.Current as string);
				}
				this.movedBuiltins = true;
			}
			enumerator = this.formats.GetEnumerator();
			num = 0;
			while (enumerator.MoveNext())
			{
				if (format.Equals(enumerator.Current))
				{
					return (short)num;
				}
				num++;
			}
			num = (int)this.workbook.GetFormat(format, true);
			int num3 = this.formats.Count;
			while (this.formats.Count < num + 1)
			{
				this.formats.Add(null);
				num3++;
			}
			this.formats[num] = format;
			return (short)num;
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00054670 File Offset: 0x00052870
		public string GetFormat(short index)
		{
			if (this.movedBuiltins)
			{
				return this.formats[(int)index];
			}
			if (HSSFDataFormat.builtinFormats.Count <= (int)index || HSSFDataFormat.builtinFormats[(int)index] == null)
			{
				return this.formats[(int)index];
			}
			return HSSFDataFormat.builtinFormats[(int)index];
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x000546C4 File Offset: 0x000528C4
		public static string GetBuiltinFormat(short index)
		{
			return HSSFDataFormat.builtinFormats[(int)index];
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06001D82 RID: 7554 RVA: 0x000546D1 File Offset: 0x000528D1
		public static int NumberOfBuiltinBuiltinFormats
		{
			get
			{
				return HSSFDataFormat.builtinFormats.Count;
			}
		}

		// Token: 0x04000DFE RID: 3582
		private static List<string> builtinFormats = HSSFDataFormat.CreateBuiltinFormats();

		// Token: 0x04000DFF RID: 3583
		private List<string> formats = new List<string>();

		// Token: 0x04000E00 RID: 3584
		private InternalWorkbook workbook;

		// Token: 0x04000E01 RID: 3585
		private bool movedBuiltins;
	}
}
