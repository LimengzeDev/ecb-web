using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000AD RID: 173
	public interface IConvertFrom
	{
		// Token: 0x060004EB RID: 1259
		bool CanConvertFrom(Type sourceType);

		// Token: 0x060004EC RID: 1260
		object ConvertFrom(object source);
	}
}
