using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005A8 RID: 1448
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class SByteConverter : BaseNumberConverter
	{
		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06003606 RID: 13830 RVA: 0x000EB9F0 File Offset: 0x000E9BF0
		internal override Type TargetType
		{
			get
			{
				return typeof(sbyte);
			}
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000EB9FC File Offset: 0x000E9BFC
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSByte(value, radix);
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000EBA0A File Offset: 0x000E9C0A
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return sbyte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000EBA19 File Offset: 0x000E9C19
		internal override object FromString(string value, CultureInfo culture)
		{
			return sbyte.Parse(value, culture);
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000EBA28 File Offset: 0x000E9C28
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((sbyte)value).ToString("G", formatInfo);
		}
	}
}
