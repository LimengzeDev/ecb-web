using System;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000519 RID: 1305
	internal sealed class WizardSideBarListControlItem
	{
		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x06004234 RID: 16948 RVA: 0x000D84B1 File Offset: 0x000D66B1
		// (set) Token: 0x06004235 RID: 16949 RVA: 0x000D84B9 File Offset: 0x000D66B9
		public object DataItem { get; private set; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x06004236 RID: 16950 RVA: 0x000D84C2 File Offset: 0x000D66C2
		// (set) Token: 0x06004237 RID: 16951 RVA: 0x000D84CA File Offset: 0x000D66CA
		public ListItemType ItemType { get; private set; }

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x06004238 RID: 16952 RVA: 0x000D84D3 File Offset: 0x000D66D3
		// (set) Token: 0x06004239 RID: 16953 RVA: 0x000D84DB File Offset: 0x000D66DB
		public int ItemIndex { get; private set; }

		// Token: 0x0600423A RID: 16954 RVA: 0x000D84E4 File Offset: 0x000D66E4
		public WizardSideBarListControlItem(object dataItem, ListItemType itemType, int itemIndex, Control container)
		{
			this.DataItem = dataItem;
			this.ItemType = itemType;
			this.ItemIndex = itemIndex;
			this._container = container;
		}

		// Token: 0x0600423B RID: 16955 RVA: 0x000D8509 File Offset: 0x000D6709
		internal Control FindControl(string id)
		{
			return this._container.FindControl(id);
		}

		// Token: 0x04002557 RID: 9559
		private Control _container;
	}
}
