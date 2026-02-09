using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000369 RID: 873
	internal class TreeViewActionList : DesignerActionList
	{
		// Token: 0x060023DC RID: 9180 RVA: 0x000DFFEC File Offset: 0x000DE1EC
		public TreeViewActionList(TreeViewDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x060023DD RID: 9181 RVA: 0x000E0001 File Offset: 0x000DE201
		public void InvokeNodesDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Nodes");
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x000E001A File Offset: 0x000DE21A
		// (set) Token: 0x060023DF RID: 9183 RVA: 0x000E002C File Offset: 0x000DE22C
		public ImageList ImageList
		{
			get
			{
				return ((TreeView)base.Component).ImageList;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["ImageList"].SetValue(base.Component, value);
			}
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000E0050 File Offset: 0x000DE250
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "InvokeNodesDialog", SR.GetString("InvokeNodesDialogDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("InvokeNodesDialogDescription"), true),
				new DesignerActionPropertyItem("ImageList", SR.GetString("ImageListDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ImageListDescription"))
			};
		}

		// Token: 0x04001A41 RID: 6721
		private TreeViewDesigner _designer;
	}
}
