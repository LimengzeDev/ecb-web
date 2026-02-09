using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000737 RID: 1847
	[ConfigurationCollection(typeof(ProfileSettings))]
	public sealed class ProfileSettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x170019D5 RID: 6613
		// (get) Token: 0x0600592D RID: 22829 RVA: 0x00137193 File Offset: 0x00135393
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfileSettingsCollection._properties;
			}
		}

		// Token: 0x170019D6 RID: 6614
		public ProfileSettings this[int index]
		{
			get
			{
				return (ProfileSettings)base.BaseGet(index);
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

		// Token: 0x170019D7 RID: 6615
		public ProfileSettings this[string key]
		{
			get
			{
				return (ProfileSettings)base.BaseGet(key);
			}
		}

		// Token: 0x06005932 RID: 22834 RVA: 0x001371B6 File Offset: 0x001353B6
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfileSettings();
		}

		// Token: 0x06005933 RID: 22835 RVA: 0x001371BD File Offset: 0x001353BD
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfileSettings)element).Name;
		}

		// Token: 0x06005934 RID: 22836 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ProfileSettings profilesSettings)
		{
			this.BaseAdd(profilesSettings);
		}

		// Token: 0x06005935 RID: 22837 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005936 RID: 22838 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005937 RID: 22839 RVA: 0x00118C56 File Offset: 0x00116E56
		public void Insert(int index, ProfileSettings authorizationSettings)
		{
			this.BaseAdd(index, authorizationSettings);
		}

		// Token: 0x06005938 RID: 22840 RVA: 0x001371CC File Offset: 0x001353CC
		public int IndexOf(string name)
		{
			ConfigurationElement configurationElement = base.BaseGet(name);
			if (configurationElement == null)
			{
				return -1;
			}
			return base.BaseIndexOf(configurationElement);
		}

		// Token: 0x06005939 RID: 22841 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x0600593A RID: 22842 RVA: 0x001371ED File Offset: 0x001353ED
		public bool Contains(string name)
		{
			return this.IndexOf(name) != -1;
		}

		// Token: 0x04002F4C RID: 12108
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
