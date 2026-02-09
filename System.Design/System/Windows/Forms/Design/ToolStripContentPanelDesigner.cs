using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000351 RID: 849
	internal class ToolStripContentPanelDesigner : PanelDesigner
	{
		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000CCF1C File Offset: 0x000CB11C
		private ContextMenuStrip DesignerContextMenu
		{
			get
			{
				if (this.contextMenu == null)
				{
					this.contextMenu = new BaseContextMenuStrip(base.Component.Site, base.Component as Component);
					this.contextMenu.GroupOrdering.Clear();
					this.contextMenu.GroupOrdering.AddRange(new string[]
					{
						"Code",
						"Verbs",
						"Custom",
						"Selection",
						"Edit",
						"Properties"
					});
					this.contextMenu.Text = "CustomContextMenu";
				}
				return this.contextMenu;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000CCFC4 File Offset: 0x000CB1C4
		public override IList SnapLines
		{
			get
			{
				ArrayList result = null;
				base.AddPaddingSnapLines(ref result);
				return result;
			}
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x00004443 File Offset: 0x00002643
		public override bool CanBeParentedTo(IDesigner parentDesigner)
		{
			return false;
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000CCFDC File Offset: 0x000CB1DC
		protected override void OnContextMenu(int x, int y)
		{
			ToolStripContentPanel toolStripContentPanel = base.Component as ToolStripContentPanel;
			if (toolStripContentPanel != null && toolStripContentPanel.Parent is ToolStripContainer)
			{
				this.DesignerContextMenu.Show(x, y);
				return;
			}
			base.OnContextMenu(x, y);
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000CD01C File Offset: 0x000CB21C
		protected override void PreFilterEvents(IDictionary events)
		{
			base.PreFilterEvents(events);
			string[] array = new string[]
			{
				"BindingContextChanged",
				"ChangeUICues",
				"ClientSizeChanged",
				"EnabledChanged",
				"FontChanged",
				"ForeColorChanged",
				"GiveFeedback",
				"ImeModeChanged",
				"Move",
				"QueryAccessibilityHelp",
				"Validated",
				"Validating",
				"VisibleChanged"
			};
			for (int i = 0; i < array.Length; i++)
			{
				EventDescriptor eventDescriptor = (EventDescriptor)events[array[i]];
				if (eventDescriptor != null)
				{
					events[array[i]] = TypeDescriptor.CreateEvent(eventDescriptor.ComponentType, eventDescriptor, new Attribute[]
					{
						BrowsableAttribute.No
					});
				}
			}
		}

		// Token: 0x0400194D RID: 6477
		private BaseContextMenuStrip contextMenu;
	}
}
