using System;
using NPOI.SS.UserModel;
using NPOI.XSSF.Model;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000054 RID: 84
	public class XSSFDataFormat : IDataFormat
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x00015A27 File Offset: 0x00013C27
		public XSSFDataFormat(StylesTable stylesSource)
		{
			this.stylesSource = stylesSource;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00015A38 File Offset: 0x00013C38
		public short GetFormat(string format)
		{
			int num = BuiltinFormats.GetBuiltinFormat(format);
			if (num == -1)
			{
				num = this.stylesSource.PutNumberFormat(format);
			}
			return (short)num;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00015A5F File Offset: 0x00013C5F
		public string GetFormat(short index)
		{
			return this.GetFormat((int)index & 65535);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00015A70 File Offset: 0x00013C70
		public string GetFormat(int index)
		{
			string text = this.stylesSource.GetNumberFormatAt(index);
			if (text == null)
			{
				text = BuiltinFormats.GetBuiltinFormat(index);
			}
			return text;
		}

		// Token: 0x0400013E RID: 318
		private StylesTable stylesSource;
	}
}
