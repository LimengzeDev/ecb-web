using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B6 RID: 1462
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt16Converter : BaseNumberConverter
	{
		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x000EEB9F File Offset: 0x000ECD9F
		internal override Type TargetType
		{
			get
			{
				return typeof(ushort);
			}
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x000EEBAB File Offset: 0x000ECDAB
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt16(value, radix);
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000EEBB9 File Offset: 0x000ECDB9
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ushort.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000EEBC8 File Offset: 0x000ECDC8
		internal override object FromString(string value, CultureInfo culture)
		{
			return ushort.Parse(value, culture);
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x000EEBD8 File Offset: 0x000ECDD8
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ushort)value).ToString("G", formatInfo);
		}
	}
}
