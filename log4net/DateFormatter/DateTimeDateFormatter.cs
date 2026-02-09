using System;
using System.Globalization;
using System.Text;

namespace log4net.DateFormatter
{
	// Token: 0x0200007B RID: 123
	public class DateTimeDateFormatter : AbsoluteTimeDateFormatter
	{
		// Token: 0x0600043A RID: 1082 RVA: 0x00011D85 File Offset: 0x00010D85
		public DateTimeDateFormatter()
		{
			this.m_dateTimeFormatInfo = DateTimeFormatInfo.InvariantInfo;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00011D9C File Offset: 0x00010D9C
		protected override void FormatDateWithoutMillis(DateTime dateToFormat, StringBuilder buffer)
		{
			int day = dateToFormat.Day;
			if (day < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(day);
			buffer.Append(' ');
			buffer.Append(this.m_dateTimeFormatInfo.GetAbbreviatedMonthName(dateToFormat.Month));
			buffer.Append(' ');
			buffer.Append(dateToFormat.Year);
			buffer.Append(' ');
			base.FormatDateWithoutMillis(dateToFormat, buffer);
		}

		// Token: 0x040001DD RID: 477
		private readonly DateTimeFormatInfo m_dateTimeFormatInfo;
	}
}
