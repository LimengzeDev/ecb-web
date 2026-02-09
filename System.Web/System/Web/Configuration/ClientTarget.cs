using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006B8 RID: 1720
	public sealed class ClientTarget : ConfigurationElement
	{
		// Token: 0x06005332 RID: 21298 RVA: 0x001247EC File Offset: 0x001229EC
		static ClientTarget()
		{
			ClientTarget._properties = new ConfigurationPropertyCollection();
			ClientTarget._properties.Add(ClientTarget._propAlias);
			ClientTarget._properties.Add(ClientTarget._propUserAgent);
		}

		// Token: 0x06005333 RID: 21299 RVA: 0x00117C72 File Offset: 0x00115E72
		internal ClientTarget()
		{
		}

		// Token: 0x06005334 RID: 21300 RVA: 0x00124863 File Offset: 0x00122A63
		public ClientTarget(string alias, string userAgent)
		{
			base[ClientTarget._propAlias] = alias;
			base[ClientTarget._propUserAgent] = userAgent;
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06005335 RID: 21301 RVA: 0x00124883 File Offset: 0x00122A83
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTarget._properties;
			}
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06005336 RID: 21302 RVA: 0x0012488A File Offset: 0x00122A8A
		[ConfigurationProperty("alias", IsRequired = true, IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Alias
		{
			get
			{
				return (string)base[ClientTarget._propAlias];
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x06005337 RID: 21303 RVA: 0x0012489C File Offset: 0x00122A9C
		[ConfigurationProperty("userAgent", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string UserAgent
		{
			get
			{
				return (string)base[ClientTarget._propUserAgent];
			}
		}

		// Token: 0x04002BA3 RID: 11171
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002BA4 RID: 11172
		private static readonly ConfigurationProperty _propAlias = new ConfigurationProperty("alias", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002BA5 RID: 11173
		private static readonly ConfigurationProperty _propUserAgent = new ConfigurationProperty("userAgent", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
