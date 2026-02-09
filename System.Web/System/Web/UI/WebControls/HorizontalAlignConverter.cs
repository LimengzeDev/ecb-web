using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000430 RID: 1072
	internal class HorizontalAlignConverter : EnumConverter
	{
		// Token: 0x060033FB RID: 13307 RVA: 0x000A9630 File Offset: 0x000A7830
		static HorizontalAlignConverter()
		{
			HorizontalAlignConverter.stringValues[0] = "NotSet";
			HorizontalAlignConverter.stringValues[1] = "Left";
			HorizontalAlignConverter.stringValues[2] = "Center";
			HorizontalAlignConverter.stringValues[3] = "Right";
			HorizontalAlignConverter.stringValues[4] = "Justify";
		}

		// Token: 0x060033FC RID: 13308 RVA: 0x000A9684 File Offset: 0x000A7884
		public HorizontalAlignConverter() : base(typeof(HorizontalAlign))
		{
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000A9696 File Offset: 0x000A7896
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000A96B4 File Offset: 0x000A78B4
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
					return HorizontalAlign.NotSet;
				}
				if (text == "NotSet")
				{
					return HorizontalAlign.NotSet;
				}
				if (text == "Left")
				{
					return HorizontalAlign.Left;
				}
				if (text == "Center")
				{
					return HorizontalAlign.Center;
				}
				if (text == "Right")
				{
					return HorizontalAlign.Right;
				}
				if (text == "Justify")
				{
					return HorizontalAlign.Justify;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060033FF RID: 13311 RVA: 0x000A975B File Offset: 0x000A795B
		public override bool CanConvertTo(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertTo(context, sourceType);
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x000A9779 File Offset: 0x000A7979
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && (int)value <= 4)
			{
				return HorizontalAlignConverter.stringValues[(int)value];
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0400218B RID: 8587
		private static string[] stringValues = new string[5];
	}
}
