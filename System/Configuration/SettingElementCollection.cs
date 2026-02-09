using System;

namespace System.Configuration
{
	// Token: 0x020000B8 RID: 184
	public sealed class SettingElementCollection : ConfigurationElementCollection
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00023E0D File Offset: 0x0002200D
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00023E10 File Offset: 0x00022010
		protected override string ElementName
		{
			get
			{
				return "setting";
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00023E17 File Offset: 0x00022017
		protected override ConfigurationElement CreateNewElement()
		{
			return new SettingElement();
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00023E1E File Offset: 0x0002201E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SettingElement)element).Key;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00023E2B File Offset: 0x0002202B
		public SettingElement Get(string elementKey)
		{
			return (SettingElement)base.BaseGet(elementKey);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00023E39 File Offset: 0x00022039
		public void Add(SettingElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00023E42 File Offset: 0x00022042
		public void Remove(SettingElement element)
		{
			base.BaseRemove(this.GetElementKey(element));
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00023E51 File Offset: 0x00022051
		public void Clear()
		{
			base.BaseClear();
		}
	}
}
