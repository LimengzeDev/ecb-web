using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000100 RID: 256
	internal sealed class ProcessIdPatternConverter : PatternConverter
	{
		// Token: 0x060007A6 RID: 1958 RVA: 0x0001E688 File Offset: 0x0001D688
		[SecuritySafeCritical]
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				writer.Write(Process.GetCurrentProcess().Id);
			}
			catch (SecurityException)
			{
				LogLog.Debug(ProcessIdPatternConverter.declaringType, "Security exception while trying to get current process id. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x040002DB RID: 731
		private static readonly Type declaringType = typeof(ProcessIdPatternConverter);
	}
}
