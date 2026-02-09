using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web
{
	// Token: 0x02000094 RID: 148
	internal class SameSiteConverter : EnumConverter
	{
		// Token: 0x060009AA RID: 2474 RVA: 0x000163EF File Offset: 0x000145EF
		public SameSiteConverter() : base(typeof(SameSiteMode))
		{
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00016404 File Offset: 0x00014604
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null && text.Equals("Unspecified", StringComparison.InvariantCultureIgnoreCase))
			{
				return (SameSiteMode)(-1);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0001643C File Offset: 0x0001463C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is SameSiteMode && destinationType == typeof(string))
			{
				int num = (int)value;
				if (num < 0)
				{
					return "Unspecified";
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
