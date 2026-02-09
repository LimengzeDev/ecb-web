using System;
using System.Configuration;
using System.Security.Principal;

namespace System.Web.Configuration
{
	// Token: 0x020006A2 RID: 1698
	public sealed class AuthorizationSection : ConfigurationSection
	{
		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x060051A7 RID: 20903 RVA: 0x00118CB0 File Offset: 0x00116EB0
		internal bool EveryoneAllowed
		{
			get
			{
				return this._EveryoneAllowed;
			}
		}

		// Token: 0x060051A8 RID: 20904 RVA: 0x00118CB8 File Offset: 0x00116EB8
		static AuthorizationSection()
		{
			AuthorizationSection._properties = new ConfigurationPropertyCollection();
			AuthorizationSection._properties.Add(AuthorizationSection._propRules);
		}

		// Token: 0x1700176A RID: 5994
		// (get) Token: 0x060051AA RID: 20906 RVA: 0x00118CEA File Offset: 0x00116EEA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthorizationSection._properties;
			}
		}

		// Token: 0x1700176B RID: 5995
		// (get) Token: 0x060051AB RID: 20907 RVA: 0x00118CF1 File Offset: 0x00116EF1
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public AuthorizationRuleCollection Rules
		{
			get
			{
				return (AuthorizationRuleCollection)base[AuthorizationSection._propRules];
			}
		}

		// Token: 0x060051AC RID: 20908 RVA: 0x00118D03 File Offset: 0x00116F03
		protected override void PostDeserialize()
		{
			if (this.Rules.Count > 0)
			{
				this._EveryoneAllowed = (this.Rules[0].Action == AuthorizationRuleAction.Allow && this.Rules[0].Everyone);
			}
		}

		// Token: 0x060051AD RID: 20909 RVA: 0x00118D41 File Offset: 0x00116F41
		internal bool IsUserAllowed(IPrincipal user, string verb)
		{
			return this.Rules.IsUserAllowed(user, verb);
		}

		// Token: 0x04002B2B RID: 11051
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002B2C RID: 11052
		private static readonly ConfigurationProperty _propRules = new ConfigurationProperty(null, typeof(AuthorizationRuleCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002B2D RID: 11053
		private bool _EveryoneAllowed;
	}
}
