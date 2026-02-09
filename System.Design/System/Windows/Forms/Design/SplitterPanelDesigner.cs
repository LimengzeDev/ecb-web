using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000332 RID: 818
	internal class SplitterPanelDesigner : PanelDesigner
	{
		// Token: 0x06002056 RID: 8278 RVA: 0x000C405D File Offset: 0x000C225D
		public override bool CanBeParentedTo(IDesigner parentDesigner)
		{
			return parentDesigner is SplitContainerDesigner;
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x000C4068 File Offset: 0x000C2268
		protected override InheritanceAttribute InheritanceAttribute
		{
			get
			{
				if (this.splitterPanel != null && this.splitterPanel.Parent != null)
				{
					return (InheritanceAttribute)TypeDescriptor.GetAttributes(this.splitterPanel.Parent)[typeof(InheritanceAttribute)];
				}
				return base.InheritanceAttribute;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002058 RID: 8280 RVA: 0x000C40B5 File Offset: 0x000C22B5
		// (set) Token: 0x06002059 RID: 8281 RVA: 0x000C40BD File Offset: 0x000C22BD
		internal bool Selected
		{
			get
			{
				return this.selected;
			}
			set
			{
				this.selected = value;
				if (this.selected)
				{
					this.DrawSelectedBorder();
					return;
				}
				this.EraseBorder();
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000C40DB File Offset: 0x000C22DB
		protected override void OnDragEnter(DragEventArgs de)
		{
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly)
			{
				de.Effect = DragDropEffects.None;
				return;
			}
			base.OnDragEnter(de);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000C40F9 File Offset: 0x000C22F9
		protected override void OnDragOver(DragEventArgs de)
		{
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly)
			{
				de.Effect = DragDropEffects.None;
				return;
			}
			base.OnDragOver(de);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000C4117 File Offset: 0x000C2317
		protected override void OnDragLeave(EventArgs e)
		{
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly)
			{
				return;
			}
			base.OnDragLeave(e);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000C412E File Offset: 0x000C232E
		protected override void OnDragDrop(DragEventArgs de)
		{
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly)
			{
				de.Effect = DragDropEffects.None;
				return;
			}
			base.OnDragDrop(de);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000C414C File Offset: 0x000C234C
		protected override void OnMouseHover()
		{
			if (this.splitContainerDesigner != null)
			{
				this.splitContainerDesigner.SplitterPanelHover();
			}
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000C4164 File Offset: 0x000C2364
		protected override void Dispose(bool disposing)
		{
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentChanged -= this.OnComponentChanged;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000C41A4 File Offset: 0x000C23A4
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.splitterPanel = (SplitterPanel)component;
			this.designerHost = (IDesignerHost)component.Site.GetService(typeof(IDesignerHost));
			this.splitContainerDesigner = (SplitContainerDesigner)this.designerHost.GetDesigner(this.splitterPanel.Parent);
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentChanged += this.OnComponentChanged;
			}
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(component)["Locked"];
			if (propertyDescriptor != null && this.splitterPanel.Parent is SplitContainer)
			{
				propertyDescriptor.SetValue(component, true);
			}
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000C4264 File Offset: 0x000C2464
		private void OnComponentChanged(object sender, ComponentChangedEventArgs e)
		{
			if (this.splitterPanel.Parent == null)
			{
				return;
			}
			if (this.splitterPanel.Controls.Count == 0)
			{
				Graphics graphics = this.splitterPanel.CreateGraphics();
				this.DrawWaterMark(graphics);
				graphics.Dispose();
				return;
			}
			this.splitterPanel.Invalidate();
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000C42B8 File Offset: 0x000C24B8
		internal void DrawSelectedBorder()
		{
			Control control = this.Control;
			Rectangle clientRectangle = control.ClientRectangle;
			using (Graphics graphics = control.CreateGraphics())
			{
				Color color;
				if ((double)control.BackColor.GetBrightness() < 0.5)
				{
					color = ControlPaint.Light(control.BackColor);
				}
				else
				{
					color = ControlPaint.Dark(control.BackColor);
				}
				using (Pen pen = new Pen(color))
				{
					pen.DashStyle = DashStyle.Dash;
					clientRectangle.Inflate(-4, -4);
					graphics.DrawRectangle(pen, clientRectangle);
				}
			}
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000C4368 File Offset: 0x000C2568
		internal void EraseBorder()
		{
			Control control = this.Control;
			Rectangle clientRectangle = control.ClientRectangle;
			Graphics graphics = control.CreateGraphics();
			Color backColor = control.BackColor;
			Pen pen = new Pen(backColor);
			pen.DashStyle = DashStyle.Dash;
			clientRectangle.Inflate(-4, -4);
			graphics.DrawRectangle(pen, clientRectangle);
			pen.Dispose();
			graphics.Dispose();
			control.Invalidate();
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000C43C8 File Offset: 0x000C25C8
		internal void DrawWaterMark(Graphics g)
		{
			Control control = this.Control;
			Rectangle clientRectangle = control.ClientRectangle;
			string name = control.Name;
			using (Font font = new Font("Arial", 8f))
			{
				int x = clientRectangle.Width / 2 - (int)g.MeasureString(name, font).Width / 2;
				int y = clientRectangle.Height / 2;
				Color foreColor = Color.Black;
				IUIService iuiservice = this.GetService(typeof(IUIService)) as IUIService;
				if (iuiservice != null && iuiservice.Styles["SmartTagText"] is Color)
				{
					foreColor = (Color)iuiservice.Styles["SmartTagText"];
				}
				TextRenderer.DrawText(g, name, font, new Point(x, y), foreColor, TextFormatFlags.Default);
			}
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000C44A8 File Offset: 0x000C26A8
		protected override void OnPaintAdornments(PaintEventArgs pe)
		{
			base.OnPaintAdornments(pe);
			if (this.splitterPanel.BorderStyle == BorderStyle.None)
			{
				this.DrawBorder(pe.Graphics);
			}
			if (this.Selected)
			{
				this.DrawSelectedBorder();
			}
			if (this.splitterPanel.Controls.Count == 0)
			{
				this.DrawWaterMark(pe.Graphics);
			}
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000C4504 File Offset: 0x000C2704
		protected override void PreFilterProperties(IDictionary properties)
		{
			base.PreFilterProperties(properties);
			properties.Remove("Modifiers");
			properties.Remove("Locked");
			properties.Remove("GenerateMember");
			foreach (object obj in properties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)dictionaryEntry.Value;
				if (propertyDescriptor.Name.Equals("Name") && propertyDescriptor.DesignTimeOnly)
				{
					properties[dictionaryEntry.Key] = TypeDescriptor.CreateProperty(propertyDescriptor.ComponentType, propertyDescriptor, new Attribute[]
					{
						BrowsableAttribute.No,
						DesignerSerializationVisibilityAttribute.Hidden
					});
					break;
				}
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x000C45D4 File Offset: 0x000C27D4
		public override IList SnapLines
		{
			get
			{
				ArrayList result = null;
				base.AddPaddingSnapLines(ref result);
				return result;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x000C45EC File Offset: 0x000C27EC
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules result = SelectionRules.None;
				Control control = this.Control;
				if (control.Parent is SplitContainer)
				{
					result = SelectionRules.Locked;
				}
				return result;
			}
		}

		// Token: 0x040018D6 RID: 6358
		private IDesignerHost designerHost;

		// Token: 0x040018D7 RID: 6359
		private SplitContainerDesigner splitContainerDesigner;

		// Token: 0x040018D8 RID: 6360
		private SplitterPanel splitterPanel;

		// Token: 0x040018D9 RID: 6361
		private bool selected;
	}
}
