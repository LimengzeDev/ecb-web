using System;
using System.Collections;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002E2 RID: 738
	internal class FlowPanelDesigner : PanelDesigner
	{
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001D98 RID: 7576 RVA: 0x00004443 File Offset: 0x00002643
		public override bool ParticipatesWithSnapLines
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x000B36E4 File Offset: 0x000B18E4
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = (ArrayList)base.SnapLines;
				ArrayList arrayList2 = new ArrayList(4);
				foreach (object obj in arrayList)
				{
					SnapLine snapLine = (SnapLine)obj;
					if (snapLine.Filter != null && snapLine.Filter.Contains("Padding"))
					{
						arrayList2.Add(snapLine);
					}
				}
				foreach (object obj2 in arrayList2)
				{
					SnapLine obj3 = (SnapLine)obj2;
					arrayList.Remove(obj3);
				}
				return arrayList;
			}
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x000B37B8 File Offset: 0x000B19B8
		internal override void AddChildControl(Control newChild)
		{
			this.Control.Controls.Add(newChild);
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000B37CC File Offset: 0x000B19CC
		protected override void OnDragDrop(DragEventArgs de)
		{
			base.OnDragDrop(de);
			SelectionManager selectionManager = this.GetService(typeof(SelectionManager)) as SelectionManager;
			if (selectionManager != null)
			{
				selectionManager.Refresh();
			}
		}
	}
}
