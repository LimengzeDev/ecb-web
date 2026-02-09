using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000319 RID: 793
	internal class MonthCalendarDesigner : ControlDesigner
	{
		// Token: 0x06001F41 RID: 8001 RVA: 0x00093DFB File Offset: 0x00091FFB
		public MonthCalendarDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x000BBB78 File Offset: 0x000B9D78
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				if (this.Control.Parent == null || (this.Control.Parent != null && !this.Control.Parent.IsMirrored))
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.LeftSizeable);
				}
				else
				{
					selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.RightSizeable);
				}
				return selectionRules;
			}
		}
	}
}
