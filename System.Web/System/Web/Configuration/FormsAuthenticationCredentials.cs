using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006DD RID: 1757
	public sealed class FormsAuthenticationCredentials : ConfigurationElement
	{
		// Token: 0x060054A6 RID: 21670 RVA: 0x001284A0 File Offset: 0x001266A0
		static FormsAuthenticationCredentials()
		{
			FormsAuthenticationCredentials._properties = new ConfigurationPropertyCollection();
			FormsAuthenticationCredentials._properties.Add(FormsAuthenticationCredentials._propUsers);
			FormsAuthenticationCredentials._properties.Add(FormsAuthenticationCredentials._propPasswordFormat);
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x060054A8 RID: 21672 RVA: 0x0012850C File Offset: 0x0012670C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationCredentials._properties;
			}
		}

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x060054A9 RID: 21673 RVA: 0x00128513 File Offset: 0x00126713
		[ConfigurationProperty("", IsDefaultCollection = true, Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public FormsAuthenticationUserCollection Users
		{
			get
			{
				return (FormsAuthenticationUserCollection)base[FormsAuthenticationCredentials._propUsers];
			}
		}

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x060054AA RID: 21674 RVA: 0x00128525 File Offset: 0x00126725
		// (set) Token: 0x060054AB RID: 21675 RVA: 0x00128537 File Offset: 0x00126737
		[ConfigurationProperty("passwordFormat", DefaultValue = FormsAuthPasswordFormat.SHA1)]
		public FormsAuthPasswordFormat PasswordFormat
		{
			get
			{
				return (FormsAuthPasswordFormat)base[FormsAuthenticationCredentials._propPasswordFormat];
			}
			set
			{
				base[FormsAuthenticationCredentials._propPasswordFormat] = value;
			}
		}

		// Token: 0x04002C66 RID: 11366
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C67 RID: 11367
		private static readonly ConfigurationProperty _propUsers = new ConfigurationProperty(null, typeof(FormsAuthenticationUserCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002C68 RID: 11368
		private static readonly ConfigurationProperty _propPasswordFormat = new ConfigurationProperty("passwordFormat", typeof(FormsAuthPasswordFormat), FormsAuthPasswordFormat.SHA1, ConfigurationPropertyOptions.None);
	}
}
