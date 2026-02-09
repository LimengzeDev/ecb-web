using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200034A RID: 842
	internal class ToolBarDesigner : ControlDesigner
	{
		// Token: 0x0600214F RID: 8527 RVA: 0x00093DFB File Offset: 0x00091FFB
		public ToolBarDesigner()
		{
			base.AutoResizeHandles = true;
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x000CB53C File Offset: 0x000C973C
		public override ICollection AssociatedComponents
		{
			get
			{
				ToolBar toolBar = this.Control as ToolBar;
				if (toolBar != null)
				{
					return toolBar.Buttons;
				}
				return base.AssociatedComponents;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x000CB568 File Offset: 0x000C9768
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				object component = base.Component;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(component)["Dock"];
				PropertyDescriptor propertyDescriptor2 = TypeDescriptor.GetProperties(component)["AutoSize"];
				if (propertyDescriptor != null && propertyDescriptor2 != null)
				{
					DockStyle dockStyle = (DockStyle)propertyDescriptor.GetValue(component);
					bool flag = (bool)propertyDescriptor2.GetValue(component);
					if (flag)
					{
						selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
						if (dockStyle != DockStyle.None)
						{
							selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable | SelectionRules.LeftSizeable | SelectionRules.RightSizeable);
						}
					}
				}
				return selectionRules;
			}
		}
	}
}
