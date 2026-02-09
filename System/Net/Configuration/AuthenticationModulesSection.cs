using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000326 RID: 806
	public sealed class AuthenticationModulesSection : ConfigurationSection
	{
		// Token: 0x06001CE0 RID: 7392 RVA: 0x0008A2D8 File Offset: 0x000884D8
		public AuthenticationModulesSection()
		{
			this.properties.Add(this.authenticationModules);
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x0008A314 File Offset: 0x00088514
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.UnmanagedPermission.Demand();
			}
			catch (Exception inner)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_section_permission", new object[]
				{
					"authenticationModules"
				}), inner);
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x0008A36C File Offset: 0x0008856C
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public AuthenticationModuleElementCollection AuthenticationModules
		{
			get
			{
				return (AuthenticationModuleElementCollection)base[this.authenticationModules];
			}
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x0008A380 File Offset: 0x00088580
		protected override void InitializeDefault()
		{
			this.AuthenticationModules.Add(new AuthenticationModuleElement(typeof(NegotiateClient).AssemblyQualifiedName));
			this.AuthenticationModules.Add(new AuthenticationModuleElement(typeof(KerberosClient).AssemblyQualifiedName));
			this.AuthenticationModules.Add(new AuthenticationModuleElement(typeof(NtlmClient).AssemblyQualifiedName));
			this.AuthenticationModules.Add(new AuthenticationModuleElement(typeof(DigestClient).AssemblyQualifiedName));
			this.AuthenticationModules.Add(new AuthenticationModuleElement(typeof(BasicClient).AssemblyQualifiedName));
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0008A428 File Offset: 0x00088628
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001BA7 RID: 7079
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001BA8 RID: 7080
		private readonly ConfigurationProperty authenticationModules = new ConfigurationProperty(null, typeof(AuthenticationModuleElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
