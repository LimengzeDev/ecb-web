using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049F RID: 1183
	[ConfigurationCollection(typeof(SourceElement), AddItemName = "source", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	internal class SourceElementsCollection : ConfigurationElementCollection
	{
		// Token: 0x17000A96 RID: 2710
		public SourceElement this[string name]
		{
			get
			{
				return (SourceElement)base.BaseGet(name);
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06002BDD RID: 11229 RVA: 0x000C63E3 File Offset: 0x000C45E3
		protected override string ElementName
		{
			get
			{
				return "source";
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06002BDE RID: 11230 RVA: 0x000C63EA File Offset: 0x000C45EA
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000C63F0 File Offset: 0x000C45F0
		protected override ConfigurationElement CreateNewElement()
		{
			SourceElement sourceElement = new SourceElement();
			sourceElement.Listeners.InitializeDefaultInternal();
			return sourceElement;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000C640F File Offset: 0x000C460F
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SourceElement)element).Name;
		}
	}
}
