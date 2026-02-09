using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006BA RID: 1722
	public sealed class ClientTargetSection : ConfigurationSection
	{
		// Token: 0x06005347 RID: 21319 RVA: 0x0012491B File Offset: 0x00122B1B
		static ClientTargetSection()
		{
			ClientTargetSection._properties = new ConfigurationPropertyCollection();
			ClientTargetSection._properties.Add(ClientTargetSection._propClientTargets);
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06005348 RID: 21320 RVA: 0x0012494D File Offset: 0x00122B4D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTargetSection._properties;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06005349 RID: 21321 RVA: 0x00124954 File Offset: 0x00122B54
		[ConfigurationProperty("", IsRequired = true, IsDefaultCollection = true)]
		public ClientTargetCollection ClientTargets
		{
			get
			{
				return (ClientTargetCollection)base[ClientTargetSection._propClientTargets];
			}
		}

		// Token: 0x04002BA7 RID: 11175
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002BA8 RID: 11176
		private static readonly ConfigurationProperty _propClientTargets = new ConfigurationProperty(null, typeof(ClientTargetCollection), null, ConfigurationPropertyOptions.IsDefaultCollection | ConfigurationPropertyOptions.IsRequired);
	}
}
