using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Net.Configuration
{
	// Token: 0x0200034E RID: 846
	public sealed class WebUtilityElement : ConfigurationElement
	{
		// Token: 0x06001E48 RID: 7752 RVA: 0x0008DA80 File Offset: 0x0008BC80
		public WebUtilityElement()
		{
			this.properties.Add(this.unicodeDecodingConformance);
			this.properties.Add(this.unicodeEncodingConformance);
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x0008DB0E File Offset: 0x0008BD0E
		// (set) Token: 0x06001E4A RID: 7754 RVA: 0x0008DB21 File Offset: 0x0008BD21
		[ConfigurationProperty("unicodeDecodingConformance", DefaultValue = UnicodeDecodingConformance.Auto)]
		public UnicodeDecodingConformance UnicodeDecodingConformance
		{
			get
			{
				return (UnicodeDecodingConformance)base[this.unicodeDecodingConformance];
			}
			set
			{
				base[this.unicodeDecodingConformance] = value;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x0008DB35 File Offset: 0x0008BD35
		// (set) Token: 0x06001E4C RID: 7756 RVA: 0x0008DB48 File Offset: 0x0008BD48
		[ConfigurationProperty("unicodeEncodingConformance", DefaultValue = UnicodeEncodingConformance.Auto)]
		public UnicodeEncodingConformance UnicodeEncodingConformance
		{
			get
			{
				return (UnicodeEncodingConformance)base[this.unicodeEncodingConformance];
			}
			set
			{
				base[this.unicodeEncodingConformance] = value;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001E4D RID: 7757 RVA: 0x0008DB5C File Offset: 0x0008BD5C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001CA3 RID: 7331
		private readonly ConfigurationProperty unicodeDecodingConformance = new ConfigurationProperty("unicodeDecodingConformance", typeof(UnicodeDecodingConformance), UnicodeDecodingConformance.Auto, new WebUtilityElement.EnumTypeConverter<UnicodeDecodingConformance>(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001CA4 RID: 7332
		private readonly ConfigurationProperty unicodeEncodingConformance = new ConfigurationProperty("unicodeEncodingConformance", typeof(UnicodeEncodingConformance), UnicodeEncodingConformance.Auto, new WebUtilityElement.EnumTypeConverter<UnicodeEncodingConformance>(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001CA5 RID: 7333
		private readonly ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x020007C8 RID: 1992
		private class EnumTypeConverter<TEnum> : TypeConverter where TEnum : struct
		{
			// Token: 0x0600437A RID: 17274 RVA: 0x0011C185 File Offset: 0x0011A385
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0600437B RID: 17275 RVA: 0x0011C1A4 File Offset: 0x0011A3A4
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				TEnum tenum;
				if (text != null && Enum.TryParse<TEnum>(text, true, out tenum))
				{
					return tenum;
				}
				return base.ConvertFrom(context, culture, value);
			}
		}
	}
}
