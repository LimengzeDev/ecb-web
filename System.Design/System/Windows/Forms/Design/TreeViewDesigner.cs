using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000368 RID: 872
	internal class TreeViewDesigner : ControlDesigner
	{
		// Token: 0x060023D6 RID: 9174 RVA: 0x000DFE74 File Offset: 0x000DE074
		public TreeViewDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000DFE90 File Offset: 0x000DE090
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.treeView != null)
			{
				this.treeView.AfterExpand -= this.TreeViewInvalidate;
				this.treeView.AfterCollapse -= this.TreeViewInvalidate;
				this.treeView = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x000DFEE4 File Offset: 0x000DE0E4
		protected override bool GetHitTest(Point point)
		{
			point = this.Control.PointToClient(point);
			this.tvhit.pt_x = point.X;
			this.tvhit.pt_y = point.Y;
			NativeMethods.SendMessage(this.Control.Handle, 4369, 0, this.tvhit);
			return this.tvhit.flags == 16;
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x000DFF54 File Offset: 0x000DE154
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.treeView = (component as TreeView);
			if (this.treeView != null)
			{
				this.treeView.AfterExpand += this.TreeViewInvalidate;
				this.treeView.AfterCollapse += this.TreeViewInvalidate;
			}
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x000DFFAA File Offset: 0x000DE1AA
		private void TreeViewInvalidate(object sender, TreeViewEventArgs e)
		{
			if (this.treeView != null)
			{
				this.treeView.Invalidate();
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060023DB RID: 9179 RVA: 0x000DFFBF File Offset: 0x000DE1BF
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new TreeViewActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x04001A3E RID: 6718
		private NativeMethods.TV_HITTESTINFO tvhit = new NativeMethods.TV_HITTESTINFO();

		// Token: 0x04001A3F RID: 6719
		private DesignerActionListCollection _actionLists;

		// Token: 0x04001A40 RID: 6720
		private TreeView treeView;
	}
}
