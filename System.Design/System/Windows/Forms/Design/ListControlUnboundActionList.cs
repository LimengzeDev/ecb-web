using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000307 RID: 775
	internal class ListControlUnboundActionList : DesignerActionList
	{
		// Token: 0x06001EB3 RID: 7859 RVA: 0x000B7B5D File Offset: 0x000B5D5D
		public ListControlUnboundActionList(ComponentDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000B7B72 File Offset: 0x000B5D72
		public void InvokeItemsDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Items");
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000B7B8C File Offset: 0x000B5D8C
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "InvokeItemsDialog", SR.GetString("ListControlUnboundActionListEditItemsDisplayName"), SR.GetString("ItemsCategoryName"), SR.GetString("ListControlUnboundActionListEditItemsDescription"), true)
			};
		}

		// Token: 0x040017D4 RID: 6100
		private ComponentDesigner _designer;
	}
}
