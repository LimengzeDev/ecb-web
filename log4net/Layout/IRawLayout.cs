using System;
using log4net.Core;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x0200008F RID: 143
	[TypeConverter(typeof(RawLayoutConverter))]
	public interface IRawLayout
	{
		// Token: 0x06000493 RID: 1171
		object Format(LoggingEvent loggingEvent);
	}
}
