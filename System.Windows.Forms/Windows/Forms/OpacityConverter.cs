using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000300 RID: 768
	public class OpacityConverter : TypeConverter
	{
		// Token: 0x06002EA8 RID: 11944 RVA: 0x000BA1C8 File Offset: 0x000B83C8
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000D8DE0 File Offset: 0x000D6FE0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text = ((string)value).Replace('%', ' ').Trim();
			double num = double.Parse(text, CultureInfo.CurrentCulture);
			int num2 = ((string)value).IndexOf("%");
			if (num2 > 0 && num >= 0.0 && num <= 1.0)
			{
				text = (num / 100.0).ToString(CultureInfo.CurrentCulture);
			}
			double num3 = 1.0;
			try
			{
				num3 = (double)TypeDescriptor.GetConverter(typeof(double)).ConvertFrom(context, culture, text);
				if (num3 > 1.0)
				{
					num3 /= 100.0;
				}
			}
			catch (FormatException innerException)
			{
				throw new FormatException(SR.GetString("InvalidBoundArgument", new object[]
				{
					"Opacity",
					text,
					"0%",
					"100%"
				}), innerException);
			}
			if (num3 < 0.0 || num3 > 1.0)
			{
				throw new FormatException(SR.GetString("InvalidBoundArgument", new object[]
				{
					"Opacity",
					text,
					"0%",
					"100%"
				}));
			}
			return num3;
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x000D8F40 File Offset: 0x000D7140
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string))
			{
				double num = (double)value;
				return ((int)(num * 100.0)).ToString(CultureInfo.CurrentCulture) + "%";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
