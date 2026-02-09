using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x0200001D RID: 29
	public class DebugAppender : AppenderSkeleton
	{
		// Token: 0x060000FC RID: 252 RVA: 0x00005233 File Offset: 0x00004233
		public DebugAppender()
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005245 File Offset: 0x00004245
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public DebugAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00005260 File Offset: 0x00004260
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00005278 File Offset: 0x00004278
		public bool ImmediateFlush
		{
			get
			{
				return this.m_immediateFlush;
			}
			set
			{
				this.m_immediateFlush = value;
			}
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005284 File Offset: 0x00004284
		protected override void Append(LoggingEvent loggingEvent)
		{
			Debug.Write(base.RenderLoggingEvent(loggingEvent), loggingEvent.LoggerName);
			if (this.m_immediateFlush)
			{
				Debug.Flush();
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000052BC File Offset: 0x000042BC
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000075 RID: 117
		private bool m_immediateFlush = true;
	}
}
