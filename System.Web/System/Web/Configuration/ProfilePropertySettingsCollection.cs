using System;
using System.Configuration;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x02000734 RID: 1844
	[ConfigurationCollection(typeof(ProfilePropertySettings))]
	public class ProfilePropertySettingsCollection : ConfigurationElementCollection
	{
		// Token: 0x170019C1 RID: 6593
		// (get) Token: 0x060058F8 RID: 22776 RVA: 0x00136BC0 File Offset: 0x00134DC0
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProfilePropertySettingsCollection._properties;
			}
		}

		// Token: 0x170019C2 RID: 6594
		// (get) Token: 0x060058FA RID: 22778 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool AllowClear
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170019C3 RID: 6595
		// (get) Token: 0x060058FB RID: 22779 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060058FC RID: 22780 RVA: 0x00136BC8 File Offset: 0x00134DC8
		protected override bool OnDeserializeUnrecognizedElement(string elementName, XmlReader reader)
		{
			if (!this.AllowClear && elementName == "clear")
			{
				throw new ConfigurationErrorsException(SR.GetString("Clear_not_valid"), reader);
			}
			if (elementName == "group")
			{
				throw new ConfigurationErrorsException(SR.GetString("Nested_group_not_valid"), reader);
			}
			return base.OnDeserializeUnrecognizedElement(elementName, reader);
		}

		// Token: 0x170019C4 RID: 6596
		// (get) Token: 0x060058FD RID: 22781 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x170019C5 RID: 6597
		public ProfilePropertySettings this[string name]
		{
			get
			{
				return (ProfilePropertySettings)base.BaseGet(name);
			}
		}

		// Token: 0x170019C6 RID: 6598
		public ProfilePropertySettings this[int index]
		{
			get
			{
				return (ProfilePropertySettings)base.BaseGet(index);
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

		// Token: 0x06005901 RID: 22785 RVA: 0x00136C3D File Offset: 0x00134E3D
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProfilePropertySettings();
		}

		// Token: 0x06005902 RID: 22786 RVA: 0x00136C44 File Offset: 0x00134E44
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((ProfilePropertySettings)element).Name;
		}

		// Token: 0x06005903 RID: 22787 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(ProfilePropertySettings propertySettings)
		{
			this.BaseAdd(propertySettings);
		}

		// Token: 0x06005904 RID: 22788 RVA: 0x00136C2F File Offset: 0x00134E2F
		public ProfilePropertySettings Get(int index)
		{
			return (ProfilePropertySettings)base.BaseGet(index);
		}

		// Token: 0x06005905 RID: 22789 RVA: 0x00136C21 File Offset: 0x00134E21
		public ProfilePropertySettings Get(string name)
		{
			return (ProfilePropertySettings)base.BaseGet(name);
		}

		// Token: 0x06005906 RID: 22790 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x06005907 RID: 22791 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06005908 RID: 22792 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005909 RID: 22793 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(ProfilePropertySettings propertySettings)
		{
			base.BaseAdd(propertySettings, false);
		}

		// Token: 0x0600590A RID: 22794 RVA: 0x0012E270 File Offset: 0x0012C470
		public int IndexOf(ProfilePropertySettings propertySettings)
		{
			return base.BaseIndexOf(propertySettings);
		}

		// Token: 0x0600590B RID: 22795 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x04002F3C RID: 12092
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
