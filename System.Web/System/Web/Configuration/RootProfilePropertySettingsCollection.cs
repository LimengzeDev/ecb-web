using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x02000744 RID: 1860
	[ConfigurationCollection(typeof(ProfilePropertySettings))]
	public sealed class RootProfilePropertySettingsCollection : ProfilePropertySettingsCollection
	{
		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x060059C1 RID: 22977 RVA: 0x0013964C File Offset: 0x0013784C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return RootProfilePropertySettingsCollection._properties;
			}
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x060059C3 RID: 22979 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool AllowClear
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x060059C4 RID: 22980 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060059C5 RID: 22981 RVA: 0x00139668 File Offset: 0x00137868
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			bool result;
			if (elementName == "group")
			{
				ProfileGroupSettings parentSettings = null;
				string attribute = reader.GetAttribute("name");
				ProfileGroupSettingsCollection groupSettings = this.GroupSettings;
				if (attribute != null)
				{
					parentSettings = groupSettings[attribute];
				}
				ProfileGroupSettings profileGroupSettings = new ProfileGroupSettings();
				profileGroupSettings.InternalReset(parentSettings);
				profileGroupSettings.InternalDeserialize(reader, false);
				groupSettings.AddOrReplace(profileGroupSettings);
				result = true;
			}
			else
			{
				if (elementName == "clear")
				{
					this.GroupSettings.Clear();
				}
				result = base.OnDeserializeUnrecognizedElement(elementName, reader);
			}
			return result;
		}

		// Token: 0x060059C6 RID: 22982 RVA: 0x001396E9 File Offset: 0x001378E9
		protected override bool IsModified()
		{
			return base.IsModified() || this.GroupSettings.InternalIsModified();
		}

		// Token: 0x060059C7 RID: 22983 RVA: 0x00139700 File Offset: 0x00137900
		protected override void ResetModified()
		{
			base.ResetModified();
			this.GroupSettings.InternalResetModified();
		}

		// Token: 0x060059C8 RID: 22984 RVA: 0x00139714 File Offset: 0x00137914
		public override bool Equals(object rootProfilePropertySettingsCollection)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection2 = rootProfilePropertySettingsCollection as RootProfilePropertySettingsCollection;
			return rootProfilePropertySettingsCollection2 != null && object.Equals(this, rootProfilePropertySettingsCollection2) && object.Equals(this.GroupSettings, rootProfilePropertySettingsCollection2.GroupSettings);
		}

		// Token: 0x060059C9 RID: 22985 RVA: 0x00139747 File Offset: 0x00137947
		public override int GetHashCode()
		{
			return HashCodeCombiner.CombineHashCodes(base.GetHashCode(), this.GroupSettings.GetHashCode());
		}

		// Token: 0x060059CA RID: 22986 RVA: 0x00139760 File Offset: 0x00137960
		protected override void Reset(ConfigurationElement parentElement)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection = parentElement as RootProfilePropertySettingsCollection;
			base.Reset(parentElement);
			this.GroupSettings.InternalReset(rootProfilePropertySettingsCollection.GroupSettings);
		}

		// Token: 0x060059CB RID: 22987 RVA: 0x0013978C File Offset: 0x0013798C
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection = parentElement as RootProfilePropertySettingsCollection;
			RootProfilePropertySettingsCollection rootProfilePropertySettingsCollection2 = sourceElement as RootProfilePropertySettingsCollection;
			base.Unmerge(sourceElement, parentElement, saveMode);
			this.GroupSettings.InternalUnMerge(rootProfilePropertySettingsCollection2.GroupSettings, (rootProfilePropertySettingsCollection != null) ? rootProfilePropertySettingsCollection.GroupSettings : null, saveMode);
		}

		// Token: 0x060059CC RID: 22988 RVA: 0x001397D0 File Offset: 0x001379D0
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			bool flag = false;
			if (base.SerializeElement(null, false) || this.GroupSettings.InternalSerialize(null, false))
			{
				flag |= base.SerializeElement(writer, false);
				flag |= this.GroupSettings.InternalSerialize(writer, false);
			}
			return flag;
		}

		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x060059CD RID: 22989 RVA: 0x00139814 File Offset: 0x00137A14
		[ConfigurationProperty("group")]
		public ProfileGroupSettingsCollection GroupSettings
		{
			get
			{
				return this._propGroups;
			}
		}

		// Token: 0x04002F89 RID: 12169
		private ProfileGroupSettingsCollection _propGroups = new ProfileGroupSettingsCollection();

		// Token: 0x04002F8A RID: 12170
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
