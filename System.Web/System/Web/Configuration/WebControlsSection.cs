using System;
using System.Collections;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000777 RID: 1911
	public sealed class WebControlsSection : ConfigurationSection
	{
		// Token: 0x06005C1C RID: 23580 RVA: 0x0013ED50 File Offset: 0x0013CF50
		static WebControlsSection()
		{
			WebControlsSection._properties = new ConfigurationPropertyCollection();
			WebControlsSection._properties.Add(WebControlsSection._propClientScriptsLocation);
		}

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x06005C1D RID: 23581 RVA: 0x0013ED90 File Offset: 0x0013CF90
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebControlsSection._properties;
			}
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x0013ED98 File Offset: 0x0013CF98
		protected override object GetRuntimeObject()
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this.Properties)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				hashtable[configurationProperty.Name] = base[configurationProperty];
			}
			return hashtable;
		}

		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x06005C1F RID: 23583 RVA: 0x0013EE04 File Offset: 0x0013D004
		[ConfigurationProperty("clientScriptsLocation", IsRequired = true, DefaultValue = "/aspnet_client/{0}/{1}/")]
		[StringValidator(MinLength = 1)]
		public string ClientScriptsLocation
		{
			get
			{
				return (string)base[WebControlsSection._propClientScriptsLocation];
			}
		}

		// Token: 0x0400306C RID: 12396
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x0400306D RID: 12397
		private static readonly ConfigurationProperty _propClientScriptsLocation = new ConfigurationProperty("clientScriptsLocation", typeof(string), "/aspnet_client/{0}/{1}/", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
