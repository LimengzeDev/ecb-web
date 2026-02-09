using System;
using System.Globalization;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x0200001C RID: 28
	public class ConsoleAppender : AppenderSkeleton
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00005134 File Offset: 0x00004134
		public ConsoleAppender()
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00005146 File Offset: 0x00004146
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public ConsoleAppender(ILayout layout) : this(layout, false)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005153 File Offset: 0x00004153
		[Obsolete("Instead use the default constructor and set the Layout & Target properties")]
		public ConsoleAppender(ILayout layout, bool writeToErrorStream)
		{
			this.Layout = layout;
			this.m_writeToErrorStream = writeToErrorStream;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00005174 File Offset: 0x00004174
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x0000519C File Offset: 0x0000419C
		public virtual string Target
		{
			get
			{
				return this.m_writeToErrorStream ? "Console.Error" : "Console.Out";
			}
			set
			{
				string strB = value.Trim();
				if (string.Compare("Console.Error", strB, true, CultureInfo.InvariantCulture) == 0)
				{
					this.m_writeToErrorStream = true;
				}
				else
				{
					this.m_writeToErrorStream = false;
				}
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000051E0 File Offset: 0x000041E0
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (this.m_writeToErrorStream)
			{
				Console.Error.Write(base.RenderLoggingEvent(loggingEvent));
			}
			else
			{
				Console.Write(base.RenderLoggingEvent(loggingEvent));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00005220 File Offset: 0x00004220
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000072 RID: 114
		public const string ConsoleOut = "Console.Out";

		// Token: 0x04000073 RID: 115
		public const string ConsoleError = "Console.Error";

		// Token: 0x04000074 RID: 116
		private bool m_writeToErrorStream = false;
	}
}
