using System;
using System.Configuration;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x0200072F RID: 1839
	public sealed class ProfileGroupSettings : ConfigurationElement
	{
		// Token: 0x060058B5 RID: 22709 RVA: 0x001364B8 File Offset: 0x001346B8
		static ProfileGroupSettings()
		{
			ProfileGroupSettings._properties = new ConfigurationPropertyCollection();
			ProfileGroupSettings._properties.Add(ProfileGroupSettings._propName);
			ProfileGroupSettings._properties.Add(ProfileGroupSettings._propProperties);
		}

		// Token: 0x060058B6 RID: 22710 RVA: 0x00136525 File Offset: 0x00134725
		internal void InternalDeserialize(XmlReader reader, bool serializeCollectionKey)
		{
			this.DeserializeElement(reader, serializeCollectionKey);
		}

		// Token: 0x060058B7 RID: 22711 RVA: 0x00117C72 File Offset: 0x00115E72
		internal ProfileGroupSettings()
		{
		}

		// Token: 0x060058B8 RID: 22712 RVA: 0x0013652F File Offset: 0x0013472F
		public ProfileGroupSettings(string name)
		{
			base[ProfileGroupSettings._propName] = name;
		}

		// Token: 0x060058B9 RID: 22713 RVA: 0x00136544 File Offset: 0x00134744
		public override bool Equals(object obj)
		{
			ProfileGroupSettings profileGroupSettings = obj as ProfileGroupSettings;
			return profileGroupSettings != null && this.Name == profileGroupSettings.Name && object.Equals(this.PropertySettings, profileGroupSettings.PropertySettings);
		}

		// Token: 0x060058BA RID: 22714 RVA: 0x00136581 File Offset: 0x00134781
		public override int GetHashCode()
		{
			return this.Name.GetHashCode() ^ this.PropertySettings.GetHashCode();
		}

		// Token: 0x170019AF RID: 6575
		// (get) Token: 0x060058BB RID: 22715 RVA: 0x0013659A File Offset: 0x0013479A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileGroupSettings._properties;
			}
		}

		// Token: 0x170019B0 RID: 6576
		// (get) Token: 0x060058BC RID: 22716 RVA: 0x001365A1 File Offset: 0x001347A1
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[ProfileGroupSettings._propName];
			}
		}

		// Token: 0x170019B1 RID: 6577
		// (get) Token: 0x060058BD RID: 22717 RVA: 0x001365B3 File Offset: 0x001347B3
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public ProfilePropertySettingsCollection PropertySettings
		{
			get
			{
				return (ProfilePropertySettingsCollection)base[ProfileGroupSettings._propProperties];
			}
		}

		// Token: 0x060058BE RID: 22718 RVA: 0x001365C5 File Offset: 0x001347C5
		internal void InternalReset(ProfileGroupSettings parentSettings)
		{
			base.Reset(parentSettings);
		}

		// Token: 0x060058BF RID: 22719 RVA: 0x001365CE File Offset: 0x001347CE
		internal void InternalUnmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			base.Unmerge(sourceElement, parentElement, saveMode);
		}

		// Token: 0x04002F28 RID: 12072
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002F29 RID: 12073
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, ProfilePropertyNameValidator.SingletonInstance, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002F2A RID: 12074
		private static readonly ConfigurationProperty _propProperties = new ConfigurationProperty(null, typeof(ProfilePropertySettingsCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
