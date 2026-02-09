using System;
using System.IO;

namespace log4net.DateFormatter
{
	// Token: 0x02000079 RID: 121
	public interface IDateFormatter
	{
		// Token: 0x06000435 RID: 1077
		void FormatDate(DateTime dateToFormat, TextWriter writer);
	}
}
