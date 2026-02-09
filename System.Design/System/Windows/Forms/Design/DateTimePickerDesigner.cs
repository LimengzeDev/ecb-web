using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002CA RID: 714
	internal class DateTimePickerDesigner : ControlDesigner
	{
		// Token: 0x06001C43 RID: 7235 RVA: 0x00093DFB File Offset: 0x00091FFB
		public DateTimePickerDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x000AA398 File Offset: 0x000A8598
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				return selectionRules & ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000AA3B4 File Offset: 0x000A85B4
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				int num = DesignerUtils.GetTextBaseline(this.Control, ContentAlignment.MiddleLeft);
				num += 2;
				arrayList.Add(new SnapLine(SnapLineType.Baseline, num, SnapLinePriority.Medium));
				return arrayList;
			}
		}
	}
}
