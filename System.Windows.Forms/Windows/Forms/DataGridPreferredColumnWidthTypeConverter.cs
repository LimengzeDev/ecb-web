using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000172 RID: 370
	public class DataGridPreferredColumnWidthTypeConverter : TypeConverter
	{
		// Token: 0x06001386 RID: 4998 RVA: 0x00049687 File Offset: 0x00047887
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || sourceType == typeof(int);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x000496B0 File Offset: 0x000478B0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (!(value.GetType() == typeof(int)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			int num = (int)value;
			if (num == -1)
			{
				return "AutoColumnResize (-1)";
			}
			return num.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0004971C File Offset: 0x0004791C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value.GetType() == typeof(string))
			{
				string text = value.ToString();
				if (text.Equals("AutoColumnResize (-1)"))
				{
					return -1;
				}
				return int.Parse(text, CultureInfo.CurrentCulture);
			}
			else
			{
				if (value.GetType() == typeof(int))
				{
					return (int)value;
				}
				throw base.GetConvertFromException(value);
			}
		}
	}
}
