using System;
using System.IO;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000F9 RID: 249
	internal sealed class AppDomainPatternConverter : PatternConverter
	{
		// Token: 0x06000791 RID: 1937 RVA: 0x0001E197 File Offset: 0x0001D197
		protected override void Convert(TextWriter writer, object state)
		{
			writer.Write(SystemInfo.ApplicationFriendlyName);
		}
	}
}
