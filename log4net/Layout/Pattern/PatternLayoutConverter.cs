using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000092 RID: 146
	public abstract class PatternLayoutConverter : PatternConverter
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00013390 File Offset: 0x00012390
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x000133A8 File Offset: 0x000123A8
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		// Token: 0x060004A9 RID: 1193
		protected abstract void Convert(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x060004AA RID: 1194 RVA: 0x000133B4 File Offset: 0x000123B4
		protected override void Convert(TextWriter writer, object state)
		{
			LoggingEvent loggingEvent = state as LoggingEvent;
			if (loggingEvent != null)
			{
				this.Convert(writer, loggingEvent);
				return;
			}
			throw new ArgumentException("state must be of type [" + typeof(LoggingEvent).FullName + "]", "state");
		}

		// Token: 0x04000207 RID: 519
		private bool m_ignoresException = true;
	}
}
