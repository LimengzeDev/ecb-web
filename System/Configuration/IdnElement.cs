using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000078 RID: 120
	public sealed class IdnElement : ConfigurationElement
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0001FEAC File Offset: 0x0001E0AC
		public IdnElement()
		{
			this.properties.Add(this.enabled);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001FF02 File Offset: 0x0001E102
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001FF0A File Offset: 0x0001E10A
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x0001FF1D File Offset: 0x0001E11D
		[ConfigurationProperty("enabled", DefaultValue = UriIdnScope.None)]
		public UriIdnScope Enabled
		{
			get
			{
				return (UriIdnScope)base[this.enabled];
			}
			set
			{
				base[this.enabled] = value;
			}
		}

		// Token: 0x04000BF8 RID: 3064
		internal const UriIdnScope EnabledDefaultValue = UriIdnScope.None;

		// Token: 0x04000BF9 RID: 3065
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000BFA RID: 3066
		private readonly ConfigurationProperty enabled = new ConfigurationProperty("enabled", typeof(UriIdnScope), UriIdnScope.None, new IdnElement.UriIdnScopeTypeConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x020006E5 RID: 1765
		private class UriIdnScopeTypeConverter : TypeConverter
		{
			// Token: 0x06004026 RID: 16422 RVA: 0x0010D0A4 File Offset: 0x0010B2A4
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06004027 RID: 16423 RVA: 0x0010D0C4 File Offset: 0x0010B2C4
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text != null)
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
					if (text == "all")
					{
						return UriIdnScope.All;
					}
					if (text == "none")
					{
						return UriIdnScope.None;
					}
					if (text == "allexceptintranet")
					{
						return UriIdnScope.AllExceptIntranet;
					}
				}
				return base.ConvertFrom(context, culture, value);
			}
		}
	}
}
