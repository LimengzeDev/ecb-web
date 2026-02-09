using System;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000538 RID: 1336
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DecimalConverter : BaseNumberConverter
	{
		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x000E174C File Offset: 0x000DF94C
		internal override bool AllowHex
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06003263 RID: 12899 RVA: 0x000E174F File Offset: 0x000DF94F
		internal override Type TargetType
		{
			get
			{
				return typeof(decimal);
			}
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x000E175B File Offset: 0x000DF95B
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000E177C File Offset: 0x000DF97C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(InstanceDescriptor)) || !(value is decimal))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			object[] arguments = new object[]
			{
				decimal.GetBits((decimal)value)
			};
			MemberInfo constructor = typeof(decimal).GetConstructor(new Type[]
			{
				typeof(int[])
			});
			if (constructor != null)
			{
				return new InstanceDescriptor(constructor, arguments);
			}
			return null;
		}

		// Token: 0x06003266 RID: 12902 RVA: 0x000E180F File Offset: 0x000DFA0F
		internal override object FromString(string value, int radix)
		{
			return Convert.ToDecimal(value, CultureInfo.CurrentCulture);
		}

		// Token: 0x06003267 RID: 12903 RVA: 0x000E1821 File Offset: 0x000DFA21
		internal override object FromString(string value, NumberFormatInfo formatInfo)
		{
			return decimal.Parse(value, NumberStyles.Float, formatInfo);
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x000E1834 File Offset: 0x000DFA34
		internal override object FromString(string value, CultureInfo culture)
		{
			return decimal.Parse(value, culture);
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x000E1844 File Offset: 0x000DFA44
		internal override string ToString(object value, NumberFormatInfo formatInfo)
		{
			return ((decimal)value).ToString("G", formatInfo);
		}
	}
}
