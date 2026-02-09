using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x020004A6 RID: 1190
	[ConfigurationCollection(typeof(SwitchElement))]
	internal class SwitchElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x17000AAA RID: 2730
		public SwitchElement this[string name]
		{
			get
			{
				return (SwitchElement)base.BaseGet(name);
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06002C19 RID: 11289 RVA: 0x000C6EE8 File Offset: 0x000C50E8
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMap;
			}
		}

		// Token: 0x06002C1A RID: 11290 RVA: 0x000C6EEB File Offset: 0x000C50EB
		protected override ConfigurationElement CreateNewElement()
		{
			return new SwitchElement();
		}

		// Token: 0x06002C1B RID: 11291 RVA: 0x000C6EF2 File Offset: 0x000C50F2
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SwitchElement)element).Name;
		}
	}
}
