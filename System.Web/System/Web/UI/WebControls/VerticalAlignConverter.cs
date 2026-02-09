using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000510 RID: 1296
	internal class VerticalAlignConverter : EnumConverter
	{
		// Token: 0x0600411B RID: 16667 RVA: 0x000D50F0 File Offset: 0x000D32F0
		static VerticalAlignConverter()
		{
			VerticalAlignConverter.stringValues[0] = "NotSet";
			VerticalAlignConverter.stringValues[1] = "Top";
			VerticalAlignConverter.stringValues[2] = "Middle";
			VerticalAlignConverter.stringValues[3] = "Bottom";
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x000D512D File Offset: 0x000D332D
		public VerticalAlignConverter() : base(typeof(VerticalAlign))
		{
		}

		// Token: 0x0600411D RID: 16669 RVA: 0x000A9696 File Offset: 0x000A7896
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600411E RID: 16670 RVA: 0x000D5140 File Offset: 0x000D3340
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				return null;
			}
			if (value is string)
			{
				string text = ((string)value).Trim();
				if (text.Length == 0)
				{
					return VerticalAlign.NotSet;
				}
				if (text == "NotSet")
				{
					return VerticalAlign.NotSet;
				}
				if (text == "Top")
				{
					return VerticalAlign.Top;
				}
				if (text == "Middle")
				{
					return VerticalAlign.Middle;
				}
				if (text == "Bottom")
				{
					return VerticalAlign.Bottom;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600411F RID: 16671 RVA: 0x000A975B File Offset: 0x000A795B
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x06004120 RID: 16672 RVA: 0x000D51D0 File Offset: 0x000D33D0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && (int)value <= 3)
			{
				return VerticalAlignConverter.stringValues[(int)value];
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x04002501 RID: 9473
		private static string[] stringValues = new string[4];
	}
}
