using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	// Token: 0x020006DE RID: 1758
	public sealed class FormsAuthenticationUser : ConfigurationElement
	{
		// Token: 0x060054AC RID: 21676 RVA: 0x0012854C File Offset: 0x0012674C
		static FormsAuthenticationUser()
		{
			FormsAuthenticationUser._properties = new ConfigurationPropertyCollection();
			FormsAuthenticationUser._properties.Add(FormsAuthenticationUser._propName);
			FormsAuthenticationUser._properties.Add(FormsAuthenticationUser._propPassword);
		}

		// Token: 0x060054AD RID: 21677 RVA: 0x00117C72 File Offset: 0x00115E72
		internal FormsAuthenticationUser()
		{
		}

		// Token: 0x060054AE RID: 21678 RVA: 0x001285C5 File Offset: 0x001267C5
		public FormsAuthenticationUser(string name, string password) : this()
		{
			this.Name = name.ToLower(CultureInfo.InvariantCulture);
			this.Password = password;
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x060054AF RID: 21679 RVA: 0x001285E5 File Offset: 0x001267E5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationUser._properties;
			}
		}

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x060054B0 RID: 21680 RVA: 0x001285EC File Offset: 0x001267EC
		// (set) Token: 0x060054B1 RID: 21681 RVA: 0x001285FE File Offset: 0x001267FE
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		[TypeConverter(typeof(LowerCaseStringConverter))]
		[StringValidator]
		public string Name
		{
			get
			{
				return (string)base[FormsAuthenticationUser._propName];
			}
			set
			{
				base[FormsAuthenticationUser._propName] = value;
			}
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x0012860C File Offset: 0x0012680C
		// (set) Token: 0x060054B3 RID: 21683 RVA: 0x0012861E File Offset: 0x0012681E
		[ConfigurationProperty("password", IsRequired = true, DefaultValue = "")]
		[StringValidator]
		public string Password
		{
			get
			{
				return (string)base[FormsAuthenticationUser._propPassword];
			}
			set
			{
				base[FormsAuthenticationUser._propPassword] = value;
			}
		}

		// Token: 0x04002C69 RID: 11369
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C6A RID: 11370
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "", new LowerCaseStringConverter(), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C6B RID: 11371
		private static readonly ConfigurationProperty _propPassword = new ConfigurationProperty("password", typeof(string), "", ConfigurationPropertyOptions.IsRequired);
	}
}
