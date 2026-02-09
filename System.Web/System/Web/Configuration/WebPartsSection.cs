using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200077B RID: 1915
	public sealed class WebPartsSection : ConfigurationSection
	{
		// Token: 0x06005C2E RID: 23598 RVA: 0x0013F0D4 File Offset: 0x0013D2D4
		static WebPartsSection()
		{
			WebPartsSection._properties = new ConfigurationPropertyCollection();
			WebPartsSection._properties.Add(WebPartsSection._propEnableExport);
			WebPartsSection._properties.Add(WebPartsSection._propPersonalization);
			WebPartsSection._properties.Add(WebPartsSection._propTransformers);
		}

		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x06005C30 RID: 23600 RVA: 0x0013F16E File Offset: 0x0013D36E
		// (set) Token: 0x06005C31 RID: 23601 RVA: 0x0013F180 File Offset: 0x0013D380
		[ConfigurationProperty("enableExport", DefaultValue = false)]
		public bool EnableExport
		{
			get
			{
				return (bool)base[WebPartsSection._propEnableExport];
			}
			set
			{
				base[WebPartsSection._propEnableExport] = value;
			}
		}

		// Token: 0x17001AFA RID: 6906
		// (get) Token: 0x06005C32 RID: 23602 RVA: 0x0013F193 File Offset: 0x0013D393
		[ConfigurationProperty("personalization")]
		public WebPartsPersonalization Personalization
		{
			get
			{
				return (WebPartsPersonalization)base[WebPartsSection._propPersonalization];
			}
		}

		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x06005C33 RID: 23603 RVA: 0x0013F1A5 File Offset: 0x0013D3A5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsSection._properties;
			}
		}

		// Token: 0x17001AFC RID: 6908
		// (get) Token: 0x06005C34 RID: 23604 RVA: 0x0013F1AC File Offset: 0x0013D3AC
		[ConfigurationProperty("transformers")]
		public TransformerInfoCollection Transformers
		{
			get
			{
				return (TransformerInfoCollection)base[WebPartsSection._propTransformers];
			}
		}

		// Token: 0x06005C35 RID: 23605 RVA: 0x0013F1BE File Offset: 0x0013D3BE
		protected override object GetRuntimeObject()
		{
			this.Personalization.ValidateAuthorization();
			return base.GetRuntimeObject();
		}

		// Token: 0x04003077 RID: 12407
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003078 RID: 12408
		private static readonly ConfigurationProperty _propEnableExport = new ConfigurationProperty("enableExport", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04003079 RID: 12409
		private static readonly ConfigurationProperty _propPersonalization = new ConfigurationProperty("personalization", typeof(WebPartsPersonalization), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400307A RID: 12410
		private static readonly ConfigurationProperty _propTransformers = new ConfigurationProperty("transformers", typeof(TransformerInfoCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
