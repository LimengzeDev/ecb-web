using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036A RID: 874
	internal class UpDownBaseDesigner : ControlDesigner
	{
		// Token: 0x060023E1 RID: 9185 RVA: 0x00093DFB File Offset: 0x00091FFB
		public UpDownBaseDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060023E2 RID: 9186 RVA: 0x000E00C4 File Offset: 0x000DE2C4
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				return selectionRules & ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x000E00E0 File Offset: 0x000DE2E0
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				int num = DesignerUtils.GetTextBaseline(this.Control, ContentAlignment.TopLeft);
				BorderStyle borderStyle = BorderStyle.Fixed3D;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["BorderStyle"];
				if (propertyDescriptor != null)
				{
					borderStyle = (BorderStyle)propertyDescriptor.GetValue(base.Component);
				}
				if (borderStyle == BorderStyle.None)
				{
					num--;
				}
				else
				{
					num += 2;
				}
				arrayList.Add(new SnapLine(SnapLineType.Baseline, num, SnapLinePriority.Medium));
				return arrayList;
			}
		}
	}
}
