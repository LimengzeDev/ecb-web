using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200051E RID: 1310
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ByteConverter : BaseNumberConverter
	{
		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x000DF8C5 File Offset: 0x000DDAC5
		internal override Type TargetType
		{
			get
			{
				return typeof(byte);
			}
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000DF8D1 File Offset: 0x000DDAD1
		internal override object FromString(string value, int radix)
		{
			return Convert.ToByte(value, radix);
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000DF8DF File Offset: 0x000DDADF
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return byte.Parse(value, NumberStyles.Integer, formatInfo);
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000DF8EE File Offset: 0x000DDAEE
		internal override object FromString(string value, CultureInfo culture)
		{
			return byte.Parse(value, culture);
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000DF8FC File Offset: 0x000DDAFC
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((byte)value).ToString("G", formatInfo);
		}
	}
}
