using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000A0 RID: 160
	public abstract class NamedPatternConverter : PatternLayoutConverter, IOptionHandler
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x000139A8 File Offset: 0x000129A8
		public void ActivateOptions()
		{
			this.m_precision = 0;
			if (this.Option != null)
			{
				string text = this.Option.Trim();
				if (text.Length > 0)
				{
					int num;
					if (SystemInfo.TryParse(text, out num))
					{
						if (num <= 0)
						{
							LogLog.Error(NamedPatternConverter.declaringType, "NamedPatternConverter: Precision option (" + text + ") isn't a positive integer.");
						}
						else
						{
							this.m_precision = num;
						}
					}
					else
					{
						LogLog.Error(NamedPatternConverter.declaringType, "NamedPatternConverter: Precision option \"" + text + "\" not a decimal integer.");
					}
				}
			}
		}

		// Token: 0x060004C9 RID: 1225
		protected abstract string GetFullyQualifiedName(LoggingEvent loggingEvent);

		// Token: 0x060004CA RID: 1226 RVA: 0x00013A50 File Offset: 0x00012A50
		protected sealed override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			string text = this.GetFullyQualifiedName(loggingEvent);
			if (this.m_precision <= 0 || text == null || text.Length < 2)
			{
				writer.Write(text);
			}
			else
			{
				int num = text.Length;
				string str = string.Empty;
				if (text.EndsWith("."))
				{
					str = ".";
					text = text.Substring(0, num - 1);
					num--;
				}
				int num2 = text.LastIndexOf(".");
				int num3 = 1;
				while (num2 > 0 && num3 < this.m_precision)
				{
					num2 = text.LastIndexOf('.', num2 - 1);
					num3++;
				}
				if (num2 == -1)
				{
					writer.Write(text + str);
				}
				else
				{
					writer.Write(text.Substring(num2 + 1, num - num2 - 1) + str);
				}
			}
		}

		// Token: 0x0400020A RID: 522
		private const string DOT = ".";

		// Token: 0x0400020B RID: 523
		private int m_precision = 0;

		// Token: 0x0400020C RID: 524
		private static readonly Type declaringType = typeof(NamedPatternConverter);
	}
}
