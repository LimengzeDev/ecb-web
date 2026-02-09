using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000517 RID: 1303
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class BaseNumberConverter : TypeConverter
	{
		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06003161 RID: 12641 RVA: 0x000DEDB6 File Offset: 0x000DCFB6
		internal virtual bool AllowHex
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06003162 RID: 12642
		internal abstract Type TargetType { get; }

		// Token: 0x06003163 RID: 12643
		internal abstract object FromString(string value, int radix);

		// Token: 0x06003164 RID: 12644
		internal abstract object FromString(string value, NumberFormatInfo formatInfo);

		// Token: 0x06003165 RID: 12645
		internal abstract object FromString(string value, CultureInfo culture);

		// Token: 0x06003166 RID: 12646 RVA: 0x000DEDB9 File Offset: 0x000DCFB9
		internal virtual Exception FromStringError(string failedText, Exception innerException)
		{
			return new Exception(SR.GetString("ConvertInvalidPrimitive", new object[]
			{
				failedText,
				this.TargetType.Name
			}), innerException);
		}

		// Token: 0x06003167 RID: 12647
		internal abstract string ToString(object value, NumberFormatInfo formatInfo);

		// Token: 0x06003168 RID: 12648 RVA: 0x000DEDE3 File Offset: 0x000DCFE3
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x000DEE04 File Offset: 0x000DD004
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string text = ((string)value).Trim();
				try
				{
					if (this.AllowHex && text[0] == '#')
					{
						return this.FromString(text.Substring(1), 16);
					}
					if ((this.AllowHex && text.StartsWith("0x")) || text.StartsWith("0X") || text.StartsWith("&h") || text.StartsWith("&H"))
					{
						return this.FromString(text.Substring(2), 16);
					}
					if (culture == null)
					{
						culture = CultureInfo.CurrentCulture;
					}
					NumberFormatInfo formatInfo = (NumberFormatInfo)culture.GetFormat(typeof(NumberFormatInfo));
					return this.FromString(text, formatInfo);
				}
				catch (Exception innerException)
				{
					throw this.FromStringError(text, innerException);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600316A RID: 12650 RVA: 0x000DEEF0 File Offset: 0x000DD0F0
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null && this.TargetType.IsInstanceOfType(value))
			{
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				NumberFormatInfo formatInfo = (NumberFormatInfo)culture.GetFormat(typeof(NumberFormatInfo));
				return this.ToString(value, formatInfo);
			}
			if (destinationType.IsPrimitive)
			{
				return Convert.ChangeType(value, destinationType, culture);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x000DEF7D File Offset: 0x000DD17D
		public override bool CanConvertTo(ITypeDescriptorContext context, Type t)
		{
			return base.CanConvertTo(context, t) || t.IsPrimitive;
		}
	}
}
