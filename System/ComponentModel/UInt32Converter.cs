using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B7 RID: 1463
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt32Converter : BaseNumberConverter
	{
		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x060036E6 RID: 14054 RVA: 0x000EEC01 File Offset: 0x000ECE01
		internal override Type TargetType
		{
			get
			{
				return typeof(uint);
			}
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x000EEC0D File Offset: 0x000ECE0D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt32(value, radix);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x000EEC1B File Offset: 0x000ECE1B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return uint.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036E9 RID: 14057 RVA: 0x000EEC2A File Offset: 0x000ECE2A
		internal override object FromString(string value, CultureInfo culture)
		{
			return uint.Parse(value, culture);
		}

		// Token: 0x060036EA RID: 14058 RVA: 0x000EEC38 File Offset: 0x000ECE38
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((uint)value).ToString("G", formatInfo);
		}
	}
}
