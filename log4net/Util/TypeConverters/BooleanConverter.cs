using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000113 RID: 275
	internal class BooleanConverter : IConvertFrom
	{
		// Token: 0x06000836 RID: 2102 RVA: 0x000203EC File Offset: 0x0001F3EC
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000837 RID: 2103 RVA: 0x00020410 File Offset: 0x0001F410
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return bool.Parse(text);
			}
			throw ConversionNotSupportedException.Create(typeof(bool), source);
		}
	}
}
