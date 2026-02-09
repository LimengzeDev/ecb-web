using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200011B RID: 283
	internal class TypeConverter : IConvertFrom
	{
		// Token: 0x06000858 RID: 2136 RVA: 0x00020B9C File Offset: 0x0001FB9C
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00020BC0 File Offset: 0x0001FBC0
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return SystemInfo.GetTypeFromString(text, true, true);
			}
			throw ConversionNotSupportedException.Create(typeof(Type), source);
		}
	}
}
