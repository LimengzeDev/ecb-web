using System;
using System.Globalization;
using System.Text;

namespace NPOI.SS.Format
{
	// Token: 0x02000213 RID: 531
	public abstract class CellFormatter
	{
		// Token: 0x060013B5 RID: 5045 RVA: 0x000473B4 File Offset: 0x000455B4
		public CellFormatter(string format)
		{
			this.format = format;
		}

		// Token: 0x060013B6 RID: 5046
		public abstract void FormatValue(StringBuilder toAppendTo, object value);

		// Token: 0x060013B7 RID: 5047
		public abstract void SimpleValue(StringBuilder toAppendTo, object value);

		// Token: 0x060013B8 RID: 5048 RVA: 0x000473C4 File Offset: 0x000455C4
		public string Format(object value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.FormatValue(stringBuilder, value);
			return stringBuilder.ToString();
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x000473E8 File Offset: 0x000455E8
		public string SimpleFormat(object value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.SimpleValue(stringBuilder, value);
			return stringBuilder.ToString();
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00047409 File Offset: 0x00045609
		private static string Quote(string str)
		{
			return '"' + str + '"';
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0004741F File Offset: 0x0004561F
		public override string ToString()
		{
			return this.format;
		}

		// Token: 0x04000B03 RID: 2819
		protected string format;

		// Token: 0x04000B04 RID: 2820
		public static readonly CultureInfo LOCALE = CultureInfo.GetCultureInfo("en-US");
	}
}
