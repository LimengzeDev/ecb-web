using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x020005AA RID: 1450
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class SingleConverter : BaseNumberConverter
	{
		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x000EBAB5 File Offset: 0x000E9CB5
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x000EBAB8 File Offset: 0x000E9CB8
		internal override Type TargetType
		{
			get
			{
				return typeof(float);
			}
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x000EBAC4 File Offset: 0x000E9CC4
		internal override object FromString(string value, int radix)
		{
			return Convert.ToSingle(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x000EBAD6 File Offset: 0x000E9CD6
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return float.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000EBAE9 File Offset: 0x000E9CE9
		internal override object FromString(string value, CultureInfo culture)
		{
			return float.Parse(value, culture);
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000EBAF8 File Offset: 0x000E9CF8
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((float)value).ToString("R", formatInfo);
		}
	}
}
