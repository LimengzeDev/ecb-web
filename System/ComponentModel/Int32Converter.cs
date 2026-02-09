using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200056D RID: 1389
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Int32Converter : BaseNumberConverter
	{
		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060033B8 RID: 13240 RVA: 0x000E3631 File Offset: 0x000E1831
		internal override Type TargetType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x000E363D File Offset: 0x000E183D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToInt32(value, radix);
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x000E364B File Offset: 0x000E184B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return int.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x000E365A File Offset: 0x000E185A
		internal override object FromString(string value, CultureInfo culture)
		{
			return int.Parse(value, culture);
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x000E3668 File Offset: 0x000E1868
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((int)value).ToString("G", formatInfo);
		}
	}
}
