using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000733 RID: 1843
	public sealed class ProfilePropertySettings : ConfigurationElement
	{
		// Token: 0x060058DE RID: 22750 RVA: 0x00136890 File Offset: 0x00134A90
		static ProfilePropertySettings()
		{
			ProfilePropertySettings._properties = new ConfigurationPropertyCollection();
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propName);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propReadOnly);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propSerializeAs);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propProviderName);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propDefaultValue);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propType);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propAllowAnonymous);
			ProfilePropertySettings._properties.Add(ProfilePropertySettings._propCustomProviderData);
		}

		// Token: 0x060058DF RID: 22751 RVA: 0x00117C72 File Offset: 0x00115E72
		internal ProfilePropertySettings()
		{
		}

		// Token: 0x060058E0 RID: 22752 RVA: 0x00136A1C File Offset: 0x00134C1C
		public ProfilePropertySettings(string name)
		{
			this.Name = name;
		}

		// Token: 0x060058E1 RID: 22753 RVA: 0x00136A2C File Offset: 0x00134C2C
		public ProfilePropertySettings(string name, bool readOnly, SerializationMode serializeAs, string providerName, string defaultValue, string profileType, bool allowAnonymous, string customProviderData)
		{
			this.Name = name;
			this.ReadOnly = readOnly;
			this.SerializeAs = serializeAs;
			this.Provider = providerName;
			this.DefaultValue = defaultValue;
			this.Type = profileType;
			this.AllowAnonymous = allowAnonymous;
			this.CustomProviderData = customProviderData;
		}

		// Token: 0x170019B6 RID: 6582
		// (get) Token: 0x060058E2 RID: 22754 RVA: 0x00136A7C File Offset: 0x00134C7C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfilePropertySettings._properties;
			}
		}

		// Token: 0x170019B7 RID: 6583
		// (get) Token: 0x060058E3 RID: 22755 RVA: 0x00136A83 File Offset: 0x00134C83
		// (set) Token: 0x060058E4 RID: 22756 RVA: 0x00136A95 File Offset: 0x00134C95
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[ProfilePropertySettings._propName];
			}
			set
			{
				base[ProfilePropertySettings._propName] = value;
			}
		}

		// Token: 0x170019B8 RID: 6584
		// (get) Token: 0x060058E5 RID: 22757 RVA: 0x00136AA3 File Offset: 0x00134CA3
		// (set) Token: 0x060058E6 RID: 22758 RVA: 0x00136AB5 File Offset: 0x00134CB5
		[ConfigurationProperty("readOnly", DefaultValue = false)]
		public bool ReadOnly
		{
			get
			{
				return (bool)base[ProfilePropertySettings._propReadOnly];
			}
			set
			{
				base[ProfilePropertySettings._propReadOnly] = value;
			}
		}

		// Token: 0x170019B9 RID: 6585
		// (get) Token: 0x060058E7 RID: 22759 RVA: 0x00136AC8 File Offset: 0x00134CC8
		// (set) Token: 0x060058E8 RID: 22760 RVA: 0x00136ADA File Offset: 0x00134CDA
		[ConfigurationProperty("serializeAs", DefaultValue = SerializationMode.ProviderSpecific)]
		public SerializationMode SerializeAs
		{
			get
			{
				return (SerializationMode)base[ProfilePropertySettings._propSerializeAs];
			}
			set
			{
				base[ProfilePropertySettings._propSerializeAs] = value;
			}
		}

		// Token: 0x170019BA RID: 6586
		// (get) Token: 0x060058E9 RID: 22761 RVA: 0x00136AED File Offset: 0x00134CED
		// (set) Token: 0x060058EA RID: 22762 RVA: 0x00136AFF File Offset: 0x00134CFF
		[ConfigurationProperty("provider", DefaultValue = "")]
		public string Provider
		{
			get
			{
				return (string)base[ProfilePropertySettings._propProviderName];
			}
			set
			{
				base[ProfilePropertySettings._propProviderName] = value;
			}
		}

		// Token: 0x170019BB RID: 6587
		// (get) Token: 0x060058EB RID: 22763 RVA: 0x00136B0D File Offset: 0x00134D0D
		// (set) Token: 0x060058EC RID: 22764 RVA: 0x00136B15 File Offset: 0x00134D15
		internal SettingsProvider ProviderInternal
		{
			get
			{
				return this._providerInternal;
			}
			set
			{
				this._providerInternal = value;
			}
		}

		// Token: 0x170019BC RID: 6588
		// (get) Token: 0x060058ED RID: 22765 RVA: 0x00136B1E File Offset: 0x00134D1E
		// (set) Token: 0x060058EE RID: 22766 RVA: 0x00136B30 File Offset: 0x00134D30
		[ConfigurationProperty("defaultValue", DefaultValue = "")]
		public string DefaultValue
		{
			get
			{
				return (string)base[ProfilePropertySettings._propDefaultValue];
			}
			set
			{
				base[ProfilePropertySettings._propDefaultValue] = value;
			}
		}

		// Token: 0x170019BD RID: 6589
		// (get) Token: 0x060058EF RID: 22767 RVA: 0x00136B3E File Offset: 0x00134D3E
		// (set) Token: 0x060058F0 RID: 22768 RVA: 0x00136B50 File Offset: 0x00134D50
		[ConfigurationProperty("type", DefaultValue = "string")]
		public string Type
		{
			get
			{
				return (string)base[ProfilePropertySettings._propType];
			}
			set
			{
				base[ProfilePropertySettings._propType] = value;
			}
		}

		// Token: 0x170019BE RID: 6590
		// (get) Token: 0x060058F1 RID: 22769 RVA: 0x00136B5E File Offset: 0x00134D5E
		// (set) Token: 0x060058F2 RID: 22770 RVA: 0x00136B66 File Offset: 0x00134D66
		internal Type TypeInternal
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x170019BF RID: 6591
		// (get) Token: 0x060058F3 RID: 22771 RVA: 0x00136B6F File Offset: 0x00134D6F
		// (set) Token: 0x060058F4 RID: 22772 RVA: 0x00136B81 File Offset: 0x00134D81
		[ConfigurationProperty("allowAnonymous", DefaultValue = false)]
		public bool AllowAnonymous
		{
			get
			{
				return (bool)base[ProfilePropertySettings._propAllowAnonymous];
			}
			set
			{
				base[ProfilePropertySettings._propAllowAnonymous] = value;
			}
		}

		// Token: 0x170019C0 RID: 6592
		// (get) Token: 0x060058F5 RID: 22773 RVA: 0x00136B94 File Offset: 0x00134D94
		// (set) Token: 0x060058F6 RID: 22774 RVA: 0x00136BA6 File Offset: 0x00134DA6
		[ConfigurationProperty("customProviderData", DefaultValue = "")]
		public string CustomProviderData
		{
			get
			{
				return (string)base[ProfilePropertySettings._propCustomProviderData];
			}
			set
			{
				base[ProfilePropertySettings._propCustomProviderData] = value;
			}
		}

		// Token: 0x04002F31 RID: 12081
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002F32 RID: 12082
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ProfilePropertyNameValidator.SingletonInstance, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F33 RID: 12083
		private static readonly ConfigurationProperty _propReadOnly = new ConfigurationProperty("readOnly", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F34 RID: 12084
		private static readonly ConfigurationProperty _propSerializeAs = new ConfigurationProperty("serializeAs", typeof(SerializationMode), SerializationMode.ProviderSpecific, ConfigurationPropertyOptions.None);

		// Token: 0x04002F35 RID: 12085
		private static readonly ConfigurationProperty _propProviderName = new ConfigurationProperty("provider", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F36 RID: 12086
		private static readonly ConfigurationProperty _propDefaultValue = new ConfigurationProperty("defaultValue", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F37 RID: 12087
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), "string", ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002F38 RID: 12088
		private static readonly ConfigurationProperty _propAllowAnonymous = new ConfigurationProperty("allowAnonymous", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F39 RID: 12089
		private static readonly ConfigurationProperty _propCustomProviderData = new ConfigurationProperty("customProviderData", typeof(string), "", ConfigurationPropertyOptions.None);

		// Token: 0x04002F3A RID: 12090
		private Type _type;

		// Token: 0x04002F3B RID: 12091
		private SettingsProvider _providerInternal;
	}
}
