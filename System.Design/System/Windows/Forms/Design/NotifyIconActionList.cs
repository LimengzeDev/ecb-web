using System;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000365 RID: 869
	internal class NotifyIconActionList : DesignerActionList
	{
		// Token: 0x060023C9 RID: 9161 RVA: 0x000DFD84 File Offset: 0x000DDF84
		public NotifyIconActionList(NotifyIconDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000DFD99 File Offset: 0x000DDF99
		public void ChooseIcon()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Icon");
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000DFDB4 File Offset: 0x000DDFB4
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "ChooseIcon", SR.GetString("ChooseIconDisplayName"), true)
			};
		}

		// Token: 0x04001A3A RID: 6714
		private NotifyIconDesigner _designer;
	}
}
