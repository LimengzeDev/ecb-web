using System;
using System.Diagnostics;
using log4net.Core;
using log4net.Layout;

namespace log4net.Appender
{
	// Token: 0x02000046 RID: 70
	public class TraceAppender : AppenderSkeleton
	{
		// Token: 0x06000264 RID: 612 RVA: 0x0000AC80 File Offset: 0x00009C80
		public TraceAppender()
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000ACA2 File Offset: 0x00009CA2
		[Obsolete("Instead use the default constructor and set the Layout property")]
		public TraceAppender(ILayout layout)
		{
			this.Layout = layout;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000ACCC File Offset: 0x00009CCC
		// (set) Token: 0x06000267 RID: 615 RVA: 0x0000ACE4 File Offset: 0x00009CE4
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000ACF0 File Offset: 0x00009CF0
		// (set) Token: 0x06000269 RID: 617 RVA: 0x0000AD08 File Offset: 0x00009D08
		public PatternLayout Category
		{
			get
			{
				return this.m_category;
			}
			set
			{
				this.m_category = value;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000AD14 File Offset: 0x00009D14
		protected override void Append(LoggingEvent loggingEvent)
		{
			Trace.Write(base.RenderLoggingEvent(loggingEvent), this.m_category.Format(loggingEvent));
			if (this.m_immediateFlush)
			{
				Trace.Flush();
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000AD50 File Offset: 0x00009D50
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000140 RID: 320
		private bool m_immediateFlush = true;

		// Token: 0x04000141 RID: 321
		private PatternLayout m_category = new PatternLayout("%logger");
	}
}
