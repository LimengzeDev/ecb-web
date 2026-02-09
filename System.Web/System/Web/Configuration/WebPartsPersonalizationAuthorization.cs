using System;
using System.Configuration;
using System.Security.Principal;

namespace System.Web.Configuration
{
	// Token: 0x0200077A RID: 1914
	public sealed class WebPartsPersonalizationAuthorization : ConfigurationElement
	{
		// Token: 0x06005C29 RID: 23593 RVA: 0x0013F078 File Offset: 0x0013D278
		static WebPartsPersonalizationAuthorization()
		{
			WebPartsPersonalizationAuthorization._properties = new ConfigurationPropertyCollection();
			WebPartsPersonalizationAuthorization._properties.Add(WebPartsPersonalizationAuthorization._propRules);
		}

		// Token: 0x17001AF7 RID: 6903
		// (get) Token: 0x06005C2A RID: 23594 RVA: 0x0013F0AA File Offset: 0x0013D2AA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsPersonalizationAuthorization._properties;
			}
		}

		// Token: 0x17001AF8 RID: 6904
		// (get) Token: 0x06005C2B RID: 23595 RVA: 0x0013F0B1 File Offset: 0x0013D2B1
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public AuthorizationRuleCollection Rules
		{
			get
			{
				return (AuthorizationRuleCollection)base[WebPartsPersonalizationAuthorization._propRules];
			}
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x0013F0C3 File Offset: 0x0013D2C3
		internal bool IsUserAllowed(IPrincipal user, string verb)
		{
			return this.Rules.IsUserAllowed(user, verb);
		}

		// Token: 0x04003075 RID: 12405
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003076 RID: 12406
		private static readonly ConfigurationProperty _propRules = new ConfigurationProperty(null, typeof(AuthorizationRuleCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
