using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200073B RID: 1851
	public sealed class ProtocolsSection : ConfigurationSection
	{
		// Token: 0x06005941 RID: 22849 RVA: 0x00137450 File Offset: 0x00135650
		static ProtocolsSection()
		{
			ProtocolsSection._properties = new ConfigurationPropertyCollection();
			ProtocolsSection._properties.Add(ProtocolsSection._propProtocols);
		}

		// Token: 0x170019D8 RID: 6616
		// (get) Token: 0x06005943 RID: 22851 RVA: 0x00137482 File Offset: 0x00135682
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProtocolsSection._properties;
			}
		}

		// Token: 0x170019D9 RID: 6617
		// (get) Token: 0x06005944 RID: 22852 RVA: 0x00137489 File Offset: 0x00135689
		[ConfigurationProperty("protocols", IsRequired = true, IsDefaultCollection = true)]
		public ProtocolCollection Protocols
		{
			get
			{
				return (ProtocolCollection)base[ProtocolsSection._propProtocols];
			}
		}

		// Token: 0x04002F56 RID: 12118
		private static readonly ConfigurationPropertyCollection _properties;

		// Token: 0x04002F57 RID: 12119
		private static readonly ConfigurationProperty _propProtocols = new ConfigurationProperty(null, typeof(ProtocolCollection), null, ConfigurationPropertyOptions.IsDefaultCollection | ConfigurationPropertyOptions.IsRequired);
	}
}
