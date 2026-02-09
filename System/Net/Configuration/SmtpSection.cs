using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Net.Mail;

namespace System.Net.Configuration
{
	// Token: 0x02000342 RID: 834
	public sealed class SmtpSection : ConfigurationSection
	{
		// Token: 0x06001DE6 RID: 7654 RVA: 0x0008CBB0 File Offset: 0x0008ADB0
		public SmtpSection()
		{
			this.properties.Add(this.deliveryMethod);
			this.properties.Add(this.deliveryFormat);
			this.properties.Add(this.from);
			this.properties.Add(this.network);
			this.properties.Add(this.specifiedPickupDirectory);
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x0008CCC5 File Offset: 0x0008AEC5
		// (set) Token: 0x06001DE8 RID: 7656 RVA: 0x0008CCD8 File Offset: 0x0008AED8
		[ConfigurationProperty("deliveryMethod", DefaultValue = SmtpDeliveryMethod.Network)]
		public SmtpDeliveryMethod DeliveryMethod
		{
			get
			{
				return (SmtpDeliveryMethod)base[this.deliveryMethod];
			}
			set
			{
				base[this.deliveryMethod] = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001DE9 RID: 7657 RVA: 0x0008CCEC File Offset: 0x0008AEEC
		// (set) Token: 0x06001DEA RID: 7658 RVA: 0x0008CCFF File Offset: 0x0008AEFF
		[ConfigurationProperty("deliveryFormat", DefaultValue = SmtpDeliveryFormat.SevenBit)]
		public SmtpDeliveryFormat DeliveryFormat
		{
			get
			{
				return (SmtpDeliveryFormat)base[this.deliveryFormat];
			}
			set
			{
				base[this.deliveryFormat] = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001DEB RID: 7659 RVA: 0x0008CD13 File Offset: 0x0008AF13
		// (set) Token: 0x06001DEC RID: 7660 RVA: 0x0008CD26 File Offset: 0x0008AF26
		[ConfigurationProperty("from")]
		public string From
		{
			get
			{
				return (string)base[this.from];
			}
			set
			{
				base[this.from] = value;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001DED RID: 7661 RVA: 0x0008CD35 File Offset: 0x0008AF35
		[ConfigurationProperty("network")]
		public SmtpNetworkElement Network
		{
			get
			{
				return (SmtpNetworkElement)base[this.network];
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x0008CD48 File Offset: 0x0008AF48
		[ConfigurationProperty("specifiedPickupDirectory")]
		public SmtpSpecifiedPickupDirectoryElement SpecifiedPickupDirectory
		{
			get
			{
				return (SmtpSpecifiedPickupDirectoryElement)base[this.specifiedPickupDirectory];
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x0008CD5B File Offset: 0x0008AF5B
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C77 RID: 7287
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C78 RID: 7288
		private readonly ConfigurationProperty from = new ConfigurationProperty("from", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C79 RID: 7289
		private readonly ConfigurationProperty network = new ConfigurationProperty("network", typeof(SmtpNetworkElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C7A RID: 7290
		private readonly ConfigurationProperty specifiedPickupDirectory = new ConfigurationProperty("specifiedPickupDirectory", typeof(SmtpSpecifiedPickupDirectoryElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C7B RID: 7291
		private readonly ConfigurationProperty deliveryMethod = new ConfigurationProperty("deliveryMethod", typeof(SmtpDeliveryMethod), SmtpDeliveryMethod.Network, new SmtpSection.SmtpDeliveryMethodTypeConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x04001C7C RID: 7292
		private readonly ConfigurationProperty deliveryFormat = new ConfigurationProperty("deliveryFormat", typeof(SmtpDeliveryFormat), SmtpDeliveryFormat.SevenBit, new SmtpSection.SmtpDeliveryFormatTypeConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x020007C3 RID: 1987
		private class SmtpDeliveryMethodTypeConverter : TypeConverter
		{
			// Token: 0x06004369 RID: 17257 RVA: 0x0011BF29 File Offset: 0x0011A129
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0600436A RID: 17258 RVA: 0x0011BF48 File Offset: 0x0011A148
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text != null)
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
					if (text == "network")
					{
						return SmtpDeliveryMethod.Network;
					}
					if (text == "specifiedpickupdirectory")
					{
						return SmtpDeliveryMethod.SpecifiedPickupDirectory;
					}
					if (text == "pickupdirectoryfromiis")
					{
						return SmtpDeliveryMethod.PickupDirectoryFromIis;
					}
				}
				return base.ConvertFrom(context, culture, value);
			}
		}

		// Token: 0x020007C4 RID: 1988
		private class SmtpDeliveryFormatTypeConverter : TypeConverter
		{
			// Token: 0x0600436C RID: 17260 RVA: 0x0011BFBA File Offset: 0x0011A1BA
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0600436D RID: 17261 RVA: 0x0011BFD8 File Offset: 0x0011A1D8
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				string text = value as string;
				if (text != null)
				{
					text = text.ToLower(CultureInfo.InvariantCulture);
					if (text == "sevenbit")
					{
						return SmtpDeliveryFormat.SevenBit;
					}
					if (text == "international")
					{
						return SmtpDeliveryFormat.International;
					}
				}
				return base.ConvertFrom(context, culture, value);
			}
		}
	}
}
