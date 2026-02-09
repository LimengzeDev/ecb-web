using System;
using log4net.Layout;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000119 RID: 281
	internal class PatternLayoutConverter : IConvertFrom
	{
		// Token: 0x06000850 RID: 2128 RVA: 0x00020A68 File Offset: 0x0001FA68
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00020A8C File Offset: 0x0001FA8C
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternLayout(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternLayout), source);
		}
	}
}
