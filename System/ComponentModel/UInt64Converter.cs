using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005B8 RID: 1464
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class UInt64Converter : BaseNumberConverter
	{
		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x000EEC61 File Offset: 0x000ECE61
		internal override Type TargetType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x060036ED RID: 14061 RVA: 0x000EEC6D File Offset: 0x000ECE6D
		internal override object FromString(string value, int radix)
		{
			return Convert.ToUInt64(value, radix);
		}

		// Token: 0x060036EE RID: 14062 RVA: 0x000EEC7B File Offset: 0x000ECE7B
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return ulong.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060036EF RID: 14063 RVA: 0x000EEC8A File Offset: 0x000ECE8A
		internal override object FromString(string value, CultureInfo culture)
		{
			return ulong.Parse(value, culture);
		}

		// Token: 0x060036F0 RID: 14064 RVA: 0x000EEC98 File Offset: 0x000ECE98
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((ulong)value).ToString("G", formatInfo);
		}
	}
}
