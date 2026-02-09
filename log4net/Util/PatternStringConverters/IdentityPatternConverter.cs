using System;
using System.IO;
using System.Security;
using System.Threading;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000FD RID: 253
	internal sealed class IdentityPatternConverter : PatternConverter
	{
		// Token: 0x0600079D RID: 1949 RVA: 0x0001E4F0 File Offset: 0x0001D4F0
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
				{
					writer.Write(Thread.CurrentPrincipal.Identity.Name);
				}
			}
			catch (SecurityException)
			{
				LogLog.Debug(IdentityPatternConverter.declaringType, "Security exception while trying to get current thread principal. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x040002DA RID: 730
		private static readonly Type declaringType = typeof(IdentityPatternConverter);
	}
}
