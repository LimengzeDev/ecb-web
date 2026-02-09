using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200056E RID: 1390
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int64Converter : BaseNumberConverter
	{
		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x000E3691 File Offset: 0x000E1891
		internal override Type TargetType
		{
			get
			{
				return typeof(long);
			}
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x000E369D File Offset: 0x000E189D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt64(value, radix);
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x000E36AB File Offset: 0x000E18AB
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return long.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033C1 RID: 13249 RVA: 0x000E36BA File Offset: 0x000E18BA
		internal override object FromString(string value, CultureInfo culture)
		{
			return long.Parse(value, culture);
		}

		// Token: 0x060033C2 RID: 13250 RVA: 0x000E36C8 File Offset: 0x000E18C8
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((long)value).ToString("G", formatInfo);
		}
	}
}
