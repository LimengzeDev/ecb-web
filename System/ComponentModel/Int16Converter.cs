using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200056C RID: 1388
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int16Converter : BaseNumberConverter
	{
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x000E35D0 File Offset: 0x000E17D0
		internal override Type TargetType
		{
			get
			{
				return typeof(short);
			}
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x000E35DC File Offset: 0x000E17DC
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt16(value, radix);
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x000E35EA File Offset: 0x000E17EA
		internal override object FromString(string value, CultureInfo culture)
		{
			return short.Parse(value, culture);
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x000E35F8 File Offset: 0x000E17F8
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return short.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x000E3608 File Offset: 0x000E1808
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((short)value).ToString("G", formatInfo);
		}
	}
}
