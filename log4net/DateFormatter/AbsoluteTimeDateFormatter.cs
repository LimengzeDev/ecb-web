using System;
using System.Collections;
using System.IO;
using System.Text;

namespace log4net.DateFormatter
{
	// Token: 0x0200007A RID: 122
	public class AbsoluteTimeDateFormatter : IDateFormatter
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x00011B1C File Offset: 0x00010B1C
		protected virtual void FormatDateWithoutMillis(DateTime dateToFormat, StringBuilder buffer)
		{
			int hour = dateToFormat.Hour;
			if (hour < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(hour);
			buffer.Append(':');
			int minute = dateToFormat.Minute;
			if (minute < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(minute);
			buffer.Append(':');
			int second = dateToFormat.Second;
			if (second < 10)
			{
				buffer.Append('0');
			}
			buffer.Append(second);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00011BB4 File Offset: 0x00010BB4
		public virtual void FormatDate(DateTime dateToFormat, TextWriter writer)
		{
			lock (AbsoluteTimeDateFormatter.s_lastTimeStrings)
			{
				long num = dateToFormat.Ticks - dateToFormat.Ticks % 10000000L;
				string text = null;
				if (AbsoluteTimeDateFormatter.s_lastTimeToTheSecond != num)
				{
					AbsoluteTimeDateFormatter.s_lastTimeStrings.Clear();
				}
				else
				{
					text = (string)AbsoluteTimeDateFormatter.s_lastTimeStrings[base.GetType()];
				}
				if (text == null)
				{
					lock (AbsoluteTimeDateFormatter.s_lastTimeBuf)
					{
						text = (string)AbsoluteTimeDateFormatter.s_lastTimeStrings[base.GetType()];
						if (text == null)
						{
							AbsoluteTimeDateFormatter.s_lastTimeBuf.Length = 0;
							this.FormatDateWithoutMillis(dateToFormat, AbsoluteTimeDateFormatter.s_lastTimeBuf);
							text = AbsoluteTimeDateFormatter.s_lastTimeBuf.ToString();
							AbsoluteTimeDateFormatter.s_lastTimeStrings[base.GetType()] = text;
							AbsoluteTimeDateFormatter.s_lastTimeToTheSecond = num;
						}
					}
				}
				writer.Write(text);
				writer.Write(',');
				int millisecond = dateToFormat.Millisecond;
				if (millisecond < 100)
				{
					writer.Write('0');
				}
				if (millisecond < 10)
				{
					writer.Write('0');
				}
				writer.Write(millisecond);
			}
		}

		// Token: 0x040001D7 RID: 471
		public const string AbsoluteTimeDateFormat = "ABSOLUTE";

		// Token: 0x040001D8 RID: 472
		public const string DateAndTimeDateFormat = "DATE";

		// Token: 0x040001D9 RID: 473
		public const string Iso8601TimeDateFormat = "ISO8601";

		// Token: 0x040001DA RID: 474
		private static long s_lastTimeToTheSecond = 0L;

		// Token: 0x040001DB RID: 475
		private static StringBuilder s_lastTimeBuf = new StringBuilder();

		// Token: 0x040001DC RID: 476
		private static Hashtable s_lastTimeStrings = new Hashtable();
	}
}
