using System;
using System.Web.UI.Design;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x02000042 RID: 66
	public class TreeViewDesigner : ControlDesigner
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00013828 File Offset: 0x00012828
		public override bool AllowResize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00013838 File Offset: 0x00012838
		public override string GetDesignTimeHtml()
		{
			TreeView treeView = (TreeView)base.Component;
			if (treeView.Nodes.Count == 0)
			{
				return base.CreatePlaceHolderDesignTimeHtml(DesignUtil.GetStringResource("TreePlaceHolder"));
			}
			return base.GetDesignTimeHtml();
		}
	}
}
