using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200011A RID: 282
	internal class PatternStringConverter : IConvertTo, IConvertFrom
	{
		// Token: 0x06000853 RID: 2131 RVA: 0x00020AD0 File Offset: 0x0001FAD0
		public bool CanConvertTo(Type targetType)
		{
			return typeof(string).IsAssignableFrom(targetType);
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00020AF4 File Offset: 0x0001FAF4
		public object ConvertTo(object source, Type targetType)
		{
			PatternString patternString = source as PatternString;
			if (patternString != null && this.CanConvertTo(targetType))
			{
				return patternString.Format();
			}
			throw ConversionNotSupportedException.Create(targetType, source);
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x00020B34 File Offset: 0x0001FB34
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00020B58 File Offset: 0x0001FB58
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return new PatternString(text);
			}
			throw ConversionNotSupportedException.Create(typeof(PatternString), source);
		}
	}
}
