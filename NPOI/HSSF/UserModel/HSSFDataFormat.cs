using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.HSSF.Model;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000359 RID: 857
	[Serializable]
	public class HSSFDataFormat : IDataFormat
	{
		// Token: 0x0600216E RID: 8558 RVA: 0x00070EB8 File Offset: 0x0006F0B8
		public HSSFDataFormat(InternalWorkbook workbook)
		{
			this.workbook = workbook;
			foreach (object obj in workbook.Formats)
			{
				FormatRecord formatRecord = (FormatRecord)obj;
				int num = this.formats.Count;
				while (this.formats.Count <= formatRecord.IndexCode)
				{
					this.formats.Add(null);
					num++;
				}
				this.formats[formatRecord.IndexCode] = formatRecord.FormatString;
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x00070F4C File Offset: 0x0006F14C
		public static List<string> GetBuiltinFormats()
		{
			return HSSFDataFormat.builtinFormats;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x00070F54 File Offset: 0x0006F154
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

		// Token: 0x06002171 RID: 8561 RVA: 0x00070FA8 File Offset: 0x0006F1A8
		public short GetFormat(string pFormat)
		{
			string text;
			if (pFormat.ToUpper().Equals("TEXT"))
			{
				text = "@";
			}
			else
			{
				text = pFormat;
			}
			IEnumerator enumerator;
			int num;
			if (!this.movedBuiltins)
			{
				enumerator = HSSFDataFormat.builtinFormats.GetEnumerator();
				num = 0;
				while (enumerator.MoveNext())
				{
					int num2 = this.formats.Count;
					while (this.formats.Count < num + 1)
					{
						this.formats.Add(null);
						num2++;
					}
					this.formats[num] = (enumerator.Current as string);
					num++;
				}
				this.movedBuiltins = true;
			}
			enumerator = this.formats.GetEnumerator();
			num = 0;
			while (enumerator.MoveNext())
			{
				if (text.Equals(enumerator.Current))
				{
					return (short)num;
				}
				num++;
			}
			num = (int)this.workbook.GetFormat(text, true);
			int num3 = this.formats.Count;
			while (this.formats.Count < num + 1)
			{
				this.formats.Add(null);
				num3++;
			}
			this.formats[num] = text;
			return (short)num;
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x000710C8 File Offset: 0x0006F2C8
		public string GetFormat(short index)
		{
			if (this.movedBuiltins)
			{
				return this.formats[(int)index];
			}
			if (index == -1)
			{
				return null;
			}
			string text = (this.formats.Count > (int)index) ? this.formats[(int)index] : null;
			if (HSSFDataFormat.builtinFormats.Count <= (int)index || HSSFDataFormat.builtinFormats[(int)index] == null)
			{
				return text;
			}
			if (text != null)
			{
				return text;
			}
			return HSSFDataFormat.builtinFormats[(int)index];
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0007113A File Offset: 0x0006F33A
		public static string GetBuiltinFormat(short index)
		{
			return HSSFDataFormat.builtinFormats[(int)index];
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x00071147 File Offset: 0x0006F347
		public static int NumberOfBuiltinBuiltinFormats
		{
			get
			{
				return HSSFDataFormat.builtinFormats.Count;
			}
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x00071153 File Offset: 0x0006F353
		private void EnsureFormatsSize(int index)
		{
			if (this.formats.Count <= index)
			{
				this.formats.Capacity = index + 1;
			}
		}

		// Token: 0x04001199 RID: 4505
		public const int FIRST_USER_DEFINED_FORMAT_INDEX = 164;

		// Token: 0x0400119A RID: 4506
		private static List<string> builtinFormats = new List<string>(BuiltinFormats.GetAll());

		// Token: 0x0400119B RID: 4507
		private List<string> formats = new List<string>();

		// Token: 0x0400119C RID: 4508
		private InternalWorkbook workbook;

		// Token: 0x0400119D RID: 4509
		private bool movedBuiltins;
	}
}
