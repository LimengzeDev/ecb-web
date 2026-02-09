using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI
{
	// Token: 0x020002C6 RID: 710
	internal class MinimizableAttributeTypeConverter : BooleanConverter
	{
		// Token: 0x0600200C RID: 8204 RVA: 0x00065E9F File Offset: 0x0006409F
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00065EC0 File Offset: 0x000640C0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			if (text.Length > 0 && !string.Equals(text, "false", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}
}
