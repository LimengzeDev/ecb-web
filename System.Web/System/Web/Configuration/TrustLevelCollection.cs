using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000765 RID: 1893
	[ConfigurationCollection(typeof(TrustLevel), AddItemName = "trustLevel", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class TrustLevelCollection : ConfigurationElementCollection
	{
		// Token: 0x17001ABA RID: 6842
		// (get) Token: 0x06005B48 RID: 23368 RVA: 0x0013CD6C File Offset: 0x0013AF6C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustLevelCollection._properties;
			}
		}

		// Token: 0x17001ABB RID: 6843
		public TrustLevel this[int index]
		{
			get
			{
				return (TrustLevel)base.BaseGet(index);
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

		// Token: 0x17001ABC RID: 6844
		public TrustLevel this[string key]
		{
			get
			{
				return (TrustLevel)base.BaseGet(key);
			}
		}

		// Token: 0x06005B4C RID: 23372 RVA: 0x0013CD8F File Offset: 0x0013AF8F
		protected override ConfigurationElement CreateNewElement()
		{
			return new TrustLevel();
		}

		// Token: 0x06005B4D RID: 23373 RVA: 0x0013CD96 File Offset: 0x0013AF96
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((TrustLevel)element).Name;
		}

		// Token: 0x17001ABD RID: 6845
		// (get) Token: 0x06005B4E RID: 23374 RVA: 0x0013CDA3 File Offset: 0x0013AFA3
		protected override string ElementName
		{
			get
			{
				return "trustLevel";
			}
		}

		// Token: 0x17001ABE RID: 6846
		// (get) Token: 0x06005B4F RID: 23375 RVA: 0x000098C3 File Offset: 0x00007AC3
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001ABF RID: 6847
		// (get) Token: 0x06005B50 RID: 23376 RVA: 0x0000782E File Offset: 0x00005A2E
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06005B51 RID: 23377 RVA: 0x0013CDAC File Offset: 0x0013AFAC
		protected override bool IsElementName(string elementname)
		{
			bool result = false;
			if (elementname == "trustLevel")
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005B52 RID: 23378 RVA: 0x00117BE4 File Offset: 0x00115DE4
		public void Add(TrustLevel trustLevel)
		{
			this.BaseAdd(trustLevel);
		}

		// Token: 0x06005B53 RID: 23379 RVA: 0x00117C13 File Offset: 0x00115E13
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005B54 RID: 23380 RVA: 0x0013CD73 File Offset: 0x0013AF73
		public TrustLevel Get(int index)
		{
			return (TrustLevel)base.BaseGet(index);
		}

		// Token: 0x06005B55 RID: 23381 RVA: 0x00117BF6 File Offset: 0x00115DF6
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06005B56 RID: 23382 RVA: 0x001248DC File Offset: 0x00122ADC
		public void Remove(TrustLevel trustLevel)
		{
			base.BaseRemove(this.GetElementKey(trustLevel));
		}

		// Token: 0x06005B57 RID: 23383 RVA: 0x00118C56 File Offset: 0x00116E56
		public void Set(int index, TrustLevel trustLevel)
		{
			this.BaseAdd(index, trustLevel);
		}

		// Token: 0x0400302C RID: 12332
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
