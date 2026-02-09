using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x020006DF RID: 1759
	[ConfigurationCollection(typeof(FormsAuthenticationUser), AddItemName = "user", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class FormsAuthenticationUserCollection : ConfigurationElementCollection
	{
		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x060054B6 RID: 21686 RVA: 0x001248C1 File Offset: 0x00122AC1
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		// Token: 0x17001828 RID: 6184
		public FormsAuthenticationUser this[string name]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(name);
			}
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x00128646 File Offset: 0x00126846
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FormsAuthenticationUserCollection._properties;
			}
		}

		// Token: 0x1700182A RID: 6186
		public FormsAuthenticationUser this[int index]
		{
			get
			{
				return (FormsAuthenticationUser)base.BaseGet(index);
			}
			set
			{
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x060054BB RID: 21691 RVA: 0x0012865B File Offset: 0x0012685B
		protected override ConfigurationElement CreateNewElement()
		{
			return new FormsAuthenticationUser();
		}

		// Token: 0x060054BC RID: 21692 RVA: 0x00128662 File Offset: 0x00126862
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FormsAuthenticationUser)element).Name;
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x060054BD RID: 21693 RVA: 0x0012866F File Offset: 0x0012686F
		protected override string ElementName
		{
			get
			{
				return "user";
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x060054BE RID: 21694 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x060054BF RID: 21695 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x060054C0 RID: 21696 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(FormsAuthenticationUser user)
		{
			this.BaseAdd(user);
		}

		// Token: 0x060054C1 RID: 21697 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060054C2 RID: 21698 RVA: 0x0012864D File Offset: 0x0012684D
		public FormsAuthenticationUser Get(int index)
		{
			return (FormsAuthenticationUser)base.BaseGet(index);
		}

		// Token: 0x060054C3 RID: 21699 RVA: 0x00128638 File Offset: 0x00126838
		public FormsAuthenticationUser Get(string name)
		{
			return (FormsAuthenticationUser)base.BaseGet(name);
		}

		// Token: 0x060054C4 RID: 21700 RVA: 0x001248CE File Offset: 0x00122ACE
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x060054C5 RID: 21701 RVA: 0x00117BED File Offset: 0x00115DED
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060054C6 RID: 21702 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060054C7 RID: 21703 RVA: 0x001269FA File Offset: 0x00124BFA
		public void Set(FormsAuthenticationUser user)
		{
			base.BaseAdd(user, false);
		}

		// Token: 0x04002C6C RID: 11372
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
