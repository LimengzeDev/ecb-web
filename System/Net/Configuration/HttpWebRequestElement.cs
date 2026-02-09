using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000331 RID: 817
	public sealed class HttpWebRequestElement : ConfigurationElement
	{
		// Token: 0x06001D33 RID: 7475 RVA: 0x0008B140 File Offset: 0x00089340
		public HttpWebRequestElement()
		{
			this.properties.Add(this.maximumResponseHeadersLength);
			this.properties.Add(this.maximumErrorResponseLength);
			this.properties.Add(this.maximumUnauthorizedUploadLength);
			this.properties.Add(this.useUnsafeHeaderParsing);
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0008B228 File Offset: 0x00089428
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			PropertyInformation[] array = new PropertyInformation[]
			{
				base.ElementInformation.Properties["maximumResponseHeadersLength"],
				base.ElementInformation.Properties["maximumErrorResponseLength"]
			};
			foreach (PropertyInformation propertyInformation in array)
			{
				if (propertyInformation.ValueOrigin == PropertyValueOrigin.SetHere)
				{
					try
					{
						ExceptionHelper.WebPermissionUnrestricted.Demand();
					}
					catch (Exception inner)
					{
						throw new ConfigurationErrorsException(SR.GetString("net_config_property_permission", new object[]
						{
							propertyInformation.Name
						}), inner);
					}
				}
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x0008B2D8 File Offset: 0x000894D8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x0008B2E0 File Offset: 0x000894E0
		// (set) Token: 0x06001D37 RID: 7479 RVA: 0x0008B2F3 File Offset: 0x000894F3
		[ConfigurationProperty("maximumUnauthorizedUploadLength", DefaultValue = -1)]
		public int MaximumUnauthorizedUploadLength
		{
			get
			{
				return (int)base[this.maximumUnauthorizedUploadLength];
			}
			set
			{
				base[this.maximumUnauthorizedUploadLength] = value;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x0008B307 File Offset: 0x00089507
		// (set) Token: 0x06001D39 RID: 7481 RVA: 0x0008B31A File Offset: 0x0008951A
		[ConfigurationProperty("maximumErrorResponseLength", DefaultValue = 64)]
		public int MaximumErrorResponseLength
		{
			get
			{
				return (int)base[this.maximumErrorResponseLength];
			}
			set
			{
				base[this.maximumErrorResponseLength] = value;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x0008B32E File Offset: 0x0008952E
		// (set) Token: 0x06001D3B RID: 7483 RVA: 0x0008B341 File Offset: 0x00089541
		[ConfigurationProperty("maximumResponseHeadersLength", DefaultValue = 64)]
		public int MaximumResponseHeadersLength
		{
			get
			{
				return (int)base[this.maximumResponseHeadersLength];
			}
			set
			{
				base[this.maximumResponseHeadersLength] = value;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x0008B355 File Offset: 0x00089555
		// (set) Token: 0x06001D3D RID: 7485 RVA: 0x0008B368 File Offset: 0x00089568
		[ConfigurationProperty("useUnsafeHeaderParsing", DefaultValue = false)]
		public bool UseUnsafeHeaderParsing
		{
			get
			{
				return (bool)base[this.useUnsafeHeaderParsing];
			}
			set
			{
				base[this.useUnsafeHeaderParsing] = value;
			}
		}

		// Token: 0x04001C15 RID: 7189
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C16 RID: 7190
		private readonly ConfigurationProperty maximumResponseHeadersLength = new ConfigurationProperty("maximumResponseHeadersLength", typeof(int), 64, ConfigurationPropertyOptions.None);

		// Token: 0x04001C17 RID: 7191
		private readonly ConfigurationProperty maximumErrorResponseLength = new ConfigurationProperty("maximumErrorResponseLength", typeof(int), 64, ConfigurationPropertyOptions.None);

		// Token: 0x04001C18 RID: 7192
		private readonly ConfigurationProperty maximumUnauthorizedUploadLength = new ConfigurationProperty("maximumUnauthorizedUploadLength", typeof(int), -1, ConfigurationPropertyOptions.None);

		// Token: 0x04001C19 RID: 7193
		private readonly ConfigurationProperty useUnsafeHeaderParsing = new ConfigurationProperty("useUnsafeHeaderParsing", typeof(bool), false, ConfigurationPropertyOptions.None);
	}
}
