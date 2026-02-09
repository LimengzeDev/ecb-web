using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000716 RID: 1814
	public sealed class MembershipSection : ConfigurationSection
	{
		// Token: 0x06005760 RID: 22368 RVA: 0x00132238 File Offset: 0x00130438
		static MembershipSection()
		{
			MembershipSection._properties = new ConfigurationPropertyCollection();
			MembershipSection._properties.Add(MembershipSection._propProviders);
			MembershipSection._properties.Add(MembershipSection._propDefaultProvider);
			MembershipSection._properties.Add(MembershipSection._propUserIsOnlineTimeWindow);
			MembershipSection._properties.Add(MembershipSection._propHashAlgorithmType);
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x06005762 RID: 22370 RVA: 0x00132334 File Offset: 0x00130534
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return MembershipSection._properties;
			}
		}

		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06005763 RID: 22371 RVA: 0x0013233B File Offset: 0x0013053B
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[MembershipSection._propProviders];
			}
		}

		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06005764 RID: 22372 RVA: 0x0013234D File Offset: 0x0013054D
		// (set) Token: 0x06005765 RID: 22373 RVA: 0x0013235F File Offset: 0x0013055F
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlMembershipProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[MembershipSection._propDefaultProvider];
			}
			set
			{
				base[MembershipSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x06005766 RID: 22374 RVA: 0x0013236D File Offset: 0x0013056D
		// (set) Token: 0x06005767 RID: 22375 RVA: 0x0013237F File Offset: 0x0013057F
		[ConfigurationProperty("hashAlgorithmType", DefaultValue = "")]
		public string HashAlgorithmType
		{
			get
			{
				return (string)base[MembershipSection._propHashAlgorithmType];
			}
			set
			{
				base[MembershipSection._propHashAlgorithmType] = value;
			}
		}

		// Token: 0x06005768 RID: 22376 RVA: 0x00132390 File Offset: 0x00130590
		internal void ThrowHashAlgorithmException()
		{
			throw new ConfigurationErrorsException(SR.GetString("Invalid_hash_algorithm_type", new object[]
			{
				this.HashAlgorithmType
			}), base.ElementInformation.Properties["hashAlgorithmType"].Source, base.ElementInformation.Properties["hashAlgorithmType"].LineNumber);
		}

		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x06005769 RID: 22377 RVA: 0x001323EF File Offset: 0x001305EF
		// (set) Token: 0x0600576A RID: 22378 RVA: 0x00132401 File Offset: 0x00130601
		[ConfigurationProperty("userIsOnlineTimeWindow", DefaultValue = "00:15:00")]
		[TypeConverter(typeof(TimeSpanMinutesConverter))]
		[TimeSpanValidator(MinValueString = "00:01:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan UserIsOnlineTimeWindow
		{
			get
			{
				return (TimeSpan)base[MembershipSection._propUserIsOnlineTimeWindow];
			}
			set
			{
				base[MembershipSection._propUserIsOnlineTimeWindow] = value;
			}
		}

		// Token: 0x04002E79 RID: 11897
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002E7A RID: 11898
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E7B RID: 11899
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlMembershipProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002E7C RID: 11900
		private static readonly ConfigurationProperty _propUserIsOnlineTimeWindow = new ConfigurationProperty("userIsOnlineTimeWindow", typeof(TimeSpan), TimeSpan.FromMinutes(15.0), StdValidatorsAndConverters.TimeSpanMinutesConverter, new TimeSpanValidator(TimeSpan.FromMinutes(1.0), TimeSpan.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x04002E7D RID: 11901
		private static readonly ConfigurationProperty _propHashAlgorithmType = new ConfigurationProperty("hashAlgorithmType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
