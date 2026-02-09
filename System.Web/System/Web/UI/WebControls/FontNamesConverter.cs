using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003F8 RID: 1016
	public class FontNamesConverter : TypeConverter
	{
		// Token: 0x06003109 RID: 12553 RVA: 0x0009FA8A File Offset: 0x0009DC8A
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x0009FAA4 File Offset: 0x0009DCA4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				throw base.GetConvertFromException(value);
			}
			if (((string)value).Length == 0)
			{
				return new string[0];
			}
			string[] array = ((string)value).Split(new char[]
			{
				culture.TextInfo.ListSeparator[0]
			});
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x0009FB15 File Offset: 0x0009DD15
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				throw base.GetConvertToException(value, destinationType);
			}
			if (value == null)
			{
				return string.Empty;
			}
			return string.Join(culture.TextInfo.ListSeparator, (string[])value);
		}
	}
}
