using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x0200069E RID: 1694
	public sealed class AuthenticationSection : ConfigurationSection
	{
		// Token: 0x06005169 RID: 20841 RVA: 0x00117DE0 File Offset: 0x00115FE0
		static AuthenticationSection()
		{
			AuthenticationSection._properties = new ConfigurationPropertyCollection();
			AuthenticationSection._properties.Add(AuthenticationSection._propForms);
			AuthenticationSection._properties.Add(AuthenticationSection._propPassport);
			AuthenticationSection._properties.Add(AuthenticationSection._propMode);
		}

		// Token: 0x17001758 RID: 5976
		// (get) Token: 0x0600516B RID: 20843 RVA: 0x00117E7A File Offset: 0x0011607A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthenticationSection._properties;
			}
		}

		// Token: 0x17001759 RID: 5977
		// (get) Token: 0x0600516C RID: 20844 RVA: 0x00117E81 File Offset: 0x00116081
		[ConfigurationProperty("forms")]
		public FormsAuthenticationConfiguration Forms
		{
			get
			{
				return (FormsAuthenticationConfiguration)base[AuthenticationSection._propForms];
			}
		}

		// Token: 0x1700175A RID: 5978
		// (get) Token: 0x0600516D RID: 20845 RVA: 0x00117E93 File Offset: 0x00116093
		[ConfigurationProperty("passport")]
		[Obsolete("This property is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
		public PassportAuthentication Passport
		{
			get
			{
				return (PassportAuthentication)base[AuthenticationSection._propPassport];
			}
		}

		// Token: 0x1700175B RID: 5979
		// (get) Token: 0x0600516E RID: 20846 RVA: 0x00117EA5 File Offset: 0x001160A5
		// (set) Token: 0x0600516F RID: 20847 RVA: 0x00117ED2 File Offset: 0x001160D2
		[ConfigurationProperty("mode", DefaultValue = AuthenticationMode.Windows)]
		public AuthenticationMode Mode
		{
			get
			{
				if (!this.authenticationModeCached)
				{
					this.authenticationModeCache = (AuthenticationMode)base[AuthenticationSection._propMode];
					this.authenticationModeCached = true;
				}
				return this.authenticationModeCache;
			}
			set
			{
				base[AuthenticationSection._propMode] = value;
				this.authenticationModeCache = value;
			}
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x00117EEC File Offset: 0x001160EC
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			this.authenticationModeCached = false;
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x00117EFC File Offset: 0x001160FC
		internal void ValidateAuthenticationMode()
		{
			if (this.Mode == AuthenticationMode.Passport && UnsafeNativeMethods.PassportVersion() < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Passport_not_installed"));
			}
		}

		// Token: 0x04002B08 RID: 11016
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002B09 RID: 11017
		private static readonly ConfigurationProperty _propForms = new ConfigurationProperty("forms", typeof(FormsAuthenticationConfiguration), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B0A RID: 11018
		private static readonly ConfigurationProperty _propPassport = new ConfigurationProperty("passport", typeof(PassportAuthentication), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B0B RID: 11019
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(AuthenticationMode), AuthenticationMode.Windows, ConfigurationPropertyOptions.None);

		// Token: 0x04002B0C RID: 11020
		private bool authenticationModeCached;

		// Token: 0x04002B0D RID: 11021
		private AuthenticationMode authenticationModeCache;
	}
}
