using System;
using System.Globalization;
using System.IO;

namespace log4net.DateFormatter
{
	// Token: 0x0200007D RID: 125
	public class SimpleDateFormatter : IDateFormatter
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x00011EB6 File Offset: 0x00010EB6
		public SimpleDateFormatter(string format)
		{
			this.m_formatString = format;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00011EC8 File Offset: 0x00010EC8
		public virtual void FormatDate(DateTime dateToFormat, TextWriter writer)
		{
			writer.Write(dateToFormat.ToString(this.m_formatString, DateTimeFormatInfo.InvariantInfo));
		}

		// Token: 0x040001DE RID: 478
		private readonly string m_formatString;
	}
}
