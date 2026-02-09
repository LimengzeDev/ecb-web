using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000036 RID: 54
	internal class TreeNodeControlBuilder : FilterControlBuilder
	{
		// Token: 0x0600036F RID: 879 RVA: 0x0000FEB8 File Offset: 0x0000EEB8
		protected override void FillTagTypeTable()
		{
			base.Add("treenode", typeof(TreeNode));
		}
	}
}
