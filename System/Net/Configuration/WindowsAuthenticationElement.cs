using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200034F RID: 847
	public sealed class WindowsAuthenticationElement : ConfigurationElement
	{
		// Token: 0x06001E4E RID: 7758 RVA: 0x0008DB64 File Offset: 0x0008BD64
		public WindowsAuthenticationElement()
		{
			this.defaultCredentialsHandleCacheSize = new ConfigurationProperty("defaultCredentialsHandleCacheSize", typeof(int), 0, null, new WindowsAuthenticationElement.CacheSizeValidator(), ConfigurationPropertyOptions.None);
			this.properties = new ConfigurationPropertyCollection();
			this.properties.Add(this.defaultCredentialsHandleCacheSize);
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x0008DBBA File Offset: 0x0008BDBA
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001E50 RID: 7760 RVA: 0x0008DBC2 File Offset: 0x0008BDC2
		// (set) Token: 0x06001E51 RID: 7761 RVA: 0x0008DBD5 File Offset: 0x0008BDD5
		[ConfigurationProperty("defaultCredentialsHandleCacheSize", DefaultValue = 0)]
		public int DefaultCredentialsHandleCacheSize
		{
			get
			{
				return (int)base[this.defaultCredentialsHandleCacheSize];
			}
			set
			{
				base[this.defaultCredentialsHandleCacheSize] = value;
			}
		}

		// Token: 0x04001CA6 RID: 7334
		private ConfigurationPropertyCollection properties;

		// Token: 0x04001CA7 RID: 7335
		private readonly ConfigurationProperty defaultCredentialsHandleCacheSize;

		// Token: 0x020007C9 RID: 1993
		private class CacheSizeValidator : ConfigurationValidatorBase
		{
			// Token: 0x0600437D RID: 17277 RVA: 0x0011C1DE File Offset: 0x0011A3DE
			public override bool CanValidate(Type type)
			{
				return type == typeof(int);
			}

			// Token: 0x0600437E RID: 17278 RVA: 0x0011C1F0 File Offset: 0x0011A3F0
			public override void Validate(object value)
			{
				int num = (int)value;
				if (num < 0)
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[]
					{
						0,
						int.MaxValue
					}));
				}
			}
		}
	}
}
