using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x02000730 RID: 1840
	[ConfigurationCollection(typeof(ProfileGroupSettings), AddItemName = "group")]
	public sealed class ProfileGroupSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x060058C1 RID: 22721 RVA: 0x001365E5 File Offset: 0x001347E5
		public ProfileGroupSettingsCollection()
		{
			base.AddElementName = "group";
			base.ClearElementName = string.Empty;
			base.EmitClear = false;
		}

		// Token: 0x170019B2 RID: 6578
		// (get) Token: 0x060058C2 RID: 22722 RVA: 0x0013660A File Offset: 0x0013480A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileGroupSettingsCollection._properties;
			}
		}

		// Token: 0x170019B3 RID: 6579
		// (get) Token: 0x060058C3 RID: 22723 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x170019B4 RID: 6580
		public ProfileGroupSettings this[string name]
		{
			get
			{
				return (ProfileGroupSettings)base.BaseGet(name);
			}
		}

		// Token: 0x170019B5 RID: 6581
		public ProfileGroupSettings this[int index]
		{
			get
			{
				return (ProfileGroupSettings)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x060058C7 RID: 22727 RVA: 0x001269FA File Offset: 0x00124BFA
		internal void AddOrReplace(ProfileGroupSettings groupSettings)
		{
			base.BaseAdd(groupSettings, false);
		}

		// Token: 0x060058C8 RID: 22728 RVA: 0x0013662D File Offset: 0x0013482D
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfileGroupSettings();
		}

		// Token: 0x060058C9 RID: 22729 RVA: 0x00136634 File Offset: 0x00134834
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfileGroupSettings)element).Name;
		}

		// Token: 0x060058CA RID: 22730 RVA: 0x00136641 File Offset: 0x00134841
		internal bool InternalIsModified()
		{
			return this.IsModified();
		}

		// Token: 0x060058CB RID: 22731 RVA: 0x00136649 File Offset: 0x00134849
		internal void InternalResetModified()
		{
			this.ResetModified();
		}

		// Token: 0x060058CC RID: 22732 RVA: 0x00136651 File Offset: 0x00134851
		internal void InternalReset(ConfigurationElement parentElement)
		{
			this.Reset(parentElement);
		}

		// Token: 0x060058CD RID: 22733 RVA: 0x0013665C File Offset: 0x0013485C
		internal void InternalUnMerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			this.Unmerge(sourceElement, parentElement, saveMode);
			base.BaseClear();
			ProfileGroupSettingsCollection profileGroupSettingsCollection = sourceElement as ProfileGroupSettingsCollection;
			ProfileGroupSettingsCollection profileGroupSettingsCollection2 = parentElement as ProfileGroupSettingsCollection;
			foreach (object obj in profileGroupSettingsCollection)
			{
				ProfileGroupSettings profileGroupSettings = (ProfileGroupSettings)obj;
				ProfileGroupSettings parentElement2 = profileGroupSettingsCollection2.Get(profileGroupSettings.Name);
				ProfileGroupSettings profileGroupSettings2 = new ProfileGroupSettings();
				profileGroupSettings2.InternalUnmerge(profileGroupSettings, parentElement2, saveMode);
				this.BaseAdd(profileGroupSettings2);
			}
		}

		// Token: 0x060058CE RID: 22734 RVA: 0x001366F4 File Offset: 0x001348F4
		internal bool InternalSerialize(XmlWriter writer, bool serializeCollectionKey)
		{
			if (base.EmitClear)
			{
				throw new ConfigurationErrorsException(SR.GetString("Clear_not_valid"));
			}
			return this.SerializeElement(writer, serializeCollectionKey);
		}

		// Token: 0x060058CF RID: 22735 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ProfileGroupSettings group)
		{
			this.BaseAdd(group);
		}

		// Token: 0x060058D0 RID: 22736 RVA: 0x0013661F File Offset: 0x0013481F
		public ProfileGroupSettings Get(int index)
		{
			return (ProfileGroupSettings)base.BaseGet(index);
		}

		// Token: 0x060058D1 RID: 22737 RVA: 0x00136611 File Offset: 0x00134811
		public ProfileGroupSettings Get(string name)
		{
			return (ProfileGroupSettings)base.BaseGet(name);
		}

		// Token: 0x060058D2 RID: 22738 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x060058D3 RID: 22739 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(ProfileGroupSettings group)
		{
			base.BaseAdd(group, false);
		}

		// Token: 0x060058D4 RID: 22740 RVA: 0x0012E270 File Offset: 0x0012C470
		public int IndexOf(ProfileGroupSettings group)
		{
			return base.BaseIndexOf(group);
		}

		// Token: 0x060058D5 RID: 22741 RVA: 0x00136718 File Offset: 0x00134918
		public void Remove(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return;
			}
			ElementInformation elementInformation = configurationElement.ElementInformation;
			if (elementInformation.IsPresent)
			{
				base.BaseRemove(name);
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
		}

		// Token: 0x060058D6 RID: 22742 RVA: 0x00136758 File Offset: 0x00134958
		public void RemoveAt(int index)
		{
			ConfigurationElement configurationElement = base.BaseGet(index);
			if (configurationElement == null)
			{
				return;
			}
			ElementInformation elementInformation = configurationElement.ElementInformation;
			if (elementInformation.IsPresent)
			{
				base.BaseRemoveAt(index);
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Config_base_cannot_remove_inherited_items"));
		}

		// Token: 0x060058D7 RID: 22743 RVA: 0x00136798 File Offset: 0x00134998
		public void Clear()
		{
			int num = base.Count - 1;
			this.bModified = true;
			for (int i = num; i >= 0; i--)
			{
				ConfigurationElement configurationElement = base.BaseGet(i);
				if (configurationElement != null)
				{
					ElementInformation elementInformation = configurationElement.ElementInformation;
					if (elementInformation.IsPresent)
					{
						base.BaseRemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060058D8 RID: 22744 RVA: 0x001367E2 File Offset: 0x001349E2
		protected override void ResetModified()
		{
			this.bModified = false;
			base.ResetModified();
		}

		// Token: 0x060058D9 RID: 22745 RVA: 0x001367F1 File Offset: 0x001349F1
		protected override bool IsModified()
		{
			return this.bModified || base.IsModified();
		}

		// Token: 0x04002F2B RID: 12075
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F2C RID: 12076
		private bool bModified;
	}
}
