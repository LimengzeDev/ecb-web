using System;
using System.Text;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000116 RID: 278
	internal class EncodingConverter : IConvertFrom
	{
		// Token: 0x06000847 RID: 2119 RVA: 0x000208BC File Offset: 0x0001F8BC
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x000208E0 File Offset: 0x0001F8E0
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return Encoding.GetEncoding(text);
			}
			throw ConversionNotSupportedException.Create(typeof(Encoding), source);
		}
	}
}
