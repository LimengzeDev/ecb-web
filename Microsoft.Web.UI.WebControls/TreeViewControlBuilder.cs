using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200002F RID: 47
	internal class TreeViewControlBuilder : FilterControlBuilder
	{
		// Token: 0x060002DB RID: 731 RVA: 0x0000D9C0 File Offset: 0x0000C9C0
		protected override void FillTagTypeTable()
		{
			base.Add("treenode", typeof(TreeNode));
			base.Add("treenodetype", typeof(TreeNodeType));
		}
	}
}
