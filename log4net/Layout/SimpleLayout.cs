using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000B2 RID: 178
	public class SimpleLayout : LayoutSkeleton
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x00014101 File Offset: 0x00013101
		public SimpleLayout()
		{
			this.IgnoresException = true;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00014114 File Offset: 0x00013114
		public override void ActivateOptions()
		{
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00014118 File Offset: 0x00013118
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			writer.Write(loggingEvent.Level.DisplayName);
			writer.Write(" - ");
			loggingEvent.WriteRenderedMessage(writer);
			writer.WriteLine();
		}
	}
}
