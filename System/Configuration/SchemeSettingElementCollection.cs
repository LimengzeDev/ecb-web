using System;

namespace System.Configuration
{
	// Token: 0x02000072 RID: 114
	[ConfigurationCollection(typeof(SchemeSettingElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap, AddItemName = "add", ClearItemsName = "clear", RemoveItemName = "remove")]
	public sealed class SchemeSettingElementCollection : ConfigurationElementCollection
	{
		// Token: 0x06000496 RID: 1174 RVA: 0x0001F48E File Offset: 0x0001D68E
		public SchemeSettingElementCollection()
		{
			base.AddElementName = "add";
			base.ClearElementName = "clear";
			base.RemoveElementName = "remove";
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001F4B7 File Offset: 0x0001D6B7
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.AddRemoveClearMap;
			}
		}

		// Token: 0x17000097 RID: 151
		public SchemeSettingElement this[int index]
		{
			get
			{
				return (SchemeSettingElement)base.BaseGet(index);
			}
		}

		// Token: 0x17000098 RID: 152
		public SchemeSettingElement this[string name]
		{
			get
			{
				return (SchemeSettingElement)base.BaseGet(name);
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001F4D6 File Offset: 0x0001D6D6
		public int IndexOf(SchemeSettingElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001F4DF File Offset: 0x0001D6DF
		protected override ConfigurationElement CreateNewElement()
		{
			return new SchemeSettingElement();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001F4E6 File Offset: 0x0001D6E6
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SchemeSettingElement)element).Name;
		}

		// Token: 0x04000BE3 RID: 3043
		internal const string AddItemName = "add";

		// Token: 0x04000BE4 RID: 3044
		internal const string ClearItemsName = "clear";

		// Token: 0x04000BE5 RID: 3045
		internal const string RemoveItemName = "remove";
	}
}
