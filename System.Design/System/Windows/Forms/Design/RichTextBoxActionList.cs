using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000326 RID: 806
	internal class RichTextBoxActionList : DesignerActionList
	{
		// Token: 0x06001FE1 RID: 8161 RVA: 0x000C11CB File Offset: 0x000BF3CB
		public RichTextBoxActionList(RichTextBoxDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000C11E0 File Offset: 0x000BF3E0
		public void EditLines()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Lines");
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000C11FC File Offset: 0x000BF3FC
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "EditLines", SR.GetString("EditLinesDisplayName"), SR.GetString("LinksCategoryName"), SR.GetString("EditLinesDescription"), true)
			};
		}

		// Token: 0x04001898 RID: 6296
		private RichTextBoxDesigner _designer;
	}
}
