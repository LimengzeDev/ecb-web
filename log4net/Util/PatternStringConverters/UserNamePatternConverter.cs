using System;
using System.IO;
using System.Security;
using System.Security.Principal;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x02000103 RID: 259
	internal sealed class UserNamePatternConverter : PatternConverter
	{
		// Token: 0x060007AF RID: 1967 RVA: 0x0001E918 File Offset: 0x0001D918
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				if (current != null && current.Name != null)
				{
					writer.Write(current.Name);
				}
			}
			catch (SecurityException)
			{
				LogLog.Debug(UserNamePatternConverter.declaringType, "Security exception while trying to get current windows identity. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}

		// Token: 0x040002DF RID: 735
		private static readonly Type declaringType = typeof(UserNamePatternConverter);
	}
}
