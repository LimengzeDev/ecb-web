using System;
using System.Runtime.InteropServices;
using System.Security;
using log4net.Core;

namespace log4net.Appender
{
	// Token: 0x02000032 RID: 50
	public class OutputDebugStringAppender : AppenderSkeleton
	{
		// Token: 0x060001C2 RID: 450 RVA: 0x0000796E File Offset: 0x0000696E
		[SecuritySafeCritical]
		protected override void Append(LoggingEvent loggingEvent)
		{
			OutputDebugStringAppender.OutputDebugString(base.RenderLoggingEvent(loggingEvent));
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00007980 File Offset: 0x00006980
		protected override bool RequiresLayout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001C4 RID: 452
		[DllImport("Kernel32.dll")]
		protected static extern void OutputDebugString(string message);
	}
}
