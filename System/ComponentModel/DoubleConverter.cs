using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000546 RID: 1350
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DoubleConverter : BaseNumberConverter
	{
		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x060032CC RID: 13004 RVA: 0x000E20CE File Offset: 0x000E02CE
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x060032CD RID: 13005 RVA: 0x000E20D1 File Offset: 0x000E02D1
		internal override Type TargetType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x060032CE RID: 13006 RVA: 0x000E20DD File Offset: 0x000E02DD
		internal override object FromString(string value, int radix)
		{
			return Convert.ToDouble(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x000E20EF File Offset: 0x000E02EF
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return double.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x000E2102 File Offset: 0x000E0302
		internal override object FromString(string value, CultureInfo culture)
		{
			return double.Parse(value, culture);
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x000E2110 File Offset: 0x000E0310
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((double)value).ToString("R", formatInfo);
		}
	}
}
