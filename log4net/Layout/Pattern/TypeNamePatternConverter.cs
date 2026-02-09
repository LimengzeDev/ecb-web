using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x020000AA RID: 170
	internal sealed class TypeNamePatternConverter : NamedPatternConverter
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x00013F44 File Offset: 0x00012F44
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LocationInformation.ClassName;
		}
	}
}
