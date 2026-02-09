using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000117 RID: 279
	public interface IConvertTo
	{
		// Token: 0x0600084A RID: 2122
		bool CanConvertTo(Type targetType);

		// Token: 0x0600084B RID: 2123
		object ConvertTo(object source, Type targetType);
	}
}
