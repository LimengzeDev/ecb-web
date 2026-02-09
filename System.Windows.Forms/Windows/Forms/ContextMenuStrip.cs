using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000158 RID: 344
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("Opening")]
	[SRDescription("DescriptionContextMenuStrip")]
	public class ContextMenuStrip : ToolStripDropDownMenu
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x00026A89 File Offset: 0x00024C89
		public ContextMenuStrip(IContainer container)
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00026AA6 File Offset: 0x00024CA6
		public ContextMenuStrip()
		{
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x00026AAE File Offset: 0x00024CAE
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00026AB7 File Offset: 0x00024CB7
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("ContextMenuStripSourceControlDescr")]
		public Control SourceControl
		{
			[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
			get
			{
				return base.SourceControlInternal;
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00026AC0 File Offset: 0x00024CC0
		internal ContextMenuStrip Clone()
		{
			ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
			contextMenuStrip.Events.AddHandlers(base.Events);
			contextMenuStrip.AutoClose = base.AutoClose;
			contextMenuStrip.AutoSize = this.AutoSize;
			contextMenuStrip.Bounds = base.Bounds;
			contextMenuStrip.ImageList = base.ImageList;
			contextMenuStrip.ShowCheckMargin = base.ShowCheckMargin;
			contextMenuStrip.ShowImageMargin = base.ShowImageMargin;
			for (int i = 0; i < this.Items.Count; i++)
			{
				ToolStripItem toolStripItem = this.Items[i];
				if (toolStripItem is ToolStripSeparator)
				{
					contextMenuStrip.Items.Add(new ToolStripSeparator());
				}
				else if (toolStripItem is ToolStripMenuItem)
				{
					ToolStripMenuItem toolStripMenuItem = toolStripItem as ToolStripMenuItem;
					contextMenuStrip.Items.Add(toolStripMenuItem.Clone());
				}
			}
			return contextMenuStrip;
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00026B8C File Offset: 0x00024D8C
		internal void ShowInternal(Control source, Point location, bool isKeyboardActivated)
		{
			base.Show(source, location);
			if (isKeyboardActivated)
			{
				ToolStripManager.ModalMenuFilter.Instance.ShowUnderlines = true;
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00026BA4 File Offset: 0x00024DA4
		internal void ShowInTaskbar(int x, int y)
		{
			base.WorkingAreaConstrained = false;
			Rectangle rectangle = base.CalculateDropDownLocation(new Point(x, y), ToolStripDropDownDirection.AboveLeft);
			Rectangle bounds = Screen.FromRectangle(rectangle).Bounds;
			if (rectangle.Y < bounds.Y)
			{
				rectangle = base.CalculateDropDownLocation(new Point(x, y), ToolStripDropDownDirection.BelowLeft);
			}
			else if (rectangle.X < bounds.X)
			{
				rectangle = base.CalculateDropDownLocation(new Point(x, y), ToolStripDropDownDirection.AboveRight);
			}
			rectangle = WindowsFormsUtils.ConstrainToBounds(bounds, rectangle);
			base.Show(rectangle.X, rectangle.Y);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00026C2F File Offset: 0x00024E2F
		protected override void SetVisibleCore(bool visible)
		{
			if (!visible)
			{
				base.WorkingAreaConstrained = true;
			}
			base.SetVisibleCore(visible);
		}
	}
}
