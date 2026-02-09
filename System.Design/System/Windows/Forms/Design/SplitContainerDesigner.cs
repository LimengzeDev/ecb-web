using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000330 RID: 816
	internal class SplitContainerDesigner : ParentControlDesigner
	{
		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x000C3654 File Offset: 0x000C1854
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				DesignerActionListCollection designerActionListCollection = new DesignerActionListCollection();
				SplitContainerDesigner.OrientationActionList value = new SplitContainerDesigner.OrientationActionList(this);
				designerActionListCollection.Add(value);
				return designerActionListCollection;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x00004443 File Offset: 0x00002643
		protected override bool AllowControlLasso
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x000C3677 File Offset: 0x000C1877
		protected override bool DrawGrid
		{
			get
			{
				return !this.disableDrawGrid && base.DrawGrid;
			}
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000C3689 File Offset: 0x000C1889
		protected override Control GetParentForComponent(IComponent component)
		{
			return this.splitterPanel1;
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x000C3694 File Offset: 0x000C1894
		public override IList SnapLines
		{
			get
			{
				return base.SnapLinesInternal() as ArrayList;
			}
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000C36AE File Offset: 0x000C18AE
		public override int NumberOfInternalControlDesigners()
		{
			return SplitContainerDesigner.numberOfSplitterPanels;
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000C36B8 File Offset: 0x000C18B8
		public override ControlDesigner InternalControlDesigner(int internalControlIndex)
		{
			SplitterPanel component;
			if (internalControlIndex != 0)
			{
				if (internalControlIndex != 1)
				{
					return null;
				}
				component = this.splitterPanel2;
			}
			else
			{
				component = this.splitterPanel1;
			}
			return this.designerHost.GetDesigner(component) as ControlDesigner;
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x000C36F3 File Offset: 0x000C18F3
		// (set) Token: 0x0600203F RID: 8255 RVA: 0x000C36FC File Offset: 0x000C18FC
		internal SplitterPanel Selected
		{
			get
			{
				return this.selectedPanel;
			}
			set
			{
				if (this.selectedPanel != null)
				{
					SplitterPanelDesigner splitterPanelDesigner = (SplitterPanelDesigner)this.designerHost.GetDesigner(this.selectedPanel);
					splitterPanelDesigner.Selected = false;
				}
				if (value != null)
				{
					SplitterPanelDesigner splitterPanelDesigner2 = (SplitterPanelDesigner)this.designerHost.GetDesigner(value);
					this.selectedPanel = value;
					splitterPanelDesigner2.Selected = true;
					return;
				}
				if (this.selectedPanel != null)
				{
					SplitterPanelDesigner splitterPanelDesigner3 = (SplitterPanelDesigner)this.designerHost.GetDesigner(this.selectedPanel);
					this.selectedPanel = null;
					splitterPanelDesigner3.Selected = false;
				}
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002040 RID: 8256 RVA: 0x000C3780 File Offset: 0x000C1980
		public override ICollection AssociatedComponents
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.splitContainer.Controls)
				{
					SplitterPanel splitterPanel = (SplitterPanel)obj;
					foreach (object obj2 in splitterPanel.Controls)
					{
						Control value = (Control)obj2;
						arrayList.Add(value);
					}
				}
				return arrayList;
			}
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000C3830 File Offset: 0x000C1A30
		protected override void OnDragEnter(DragEventArgs de)
		{
			de.Effect = DragDropEffects.None;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000C383C File Offset: 0x000C1A3C
		protected override IComponent[] CreateToolCore(ToolboxItem tool, int x, int y, int width, int height, bool hasLocation, bool hasSize)
		{
			if (this.Selected == null)
			{
				this.Selected = this.splitterPanel1;
			}
			SplitterPanelDesigner toInvoke = (SplitterPanelDesigner)this.designerHost.GetDesigner(this.Selected);
			ParentControlDesigner.InvokeCreateTool(toInvoke, tool);
			return null;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000C387C File Offset: 0x000C1A7C
		protected override void Dispose(bool disposing)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SelectionChanged -= this.OnSelectionChanged;
			}
			this.splitContainer.MouseDown -= this.OnSplitContainer;
			this.splitContainer.SplitterMoved -= this.OnSplitterMoved;
			this.splitContainer.SplitterMoving -= this.OnSplitterMoving;
			this.splitContainer.DoubleClick -= this.OnSplitContainerDoubleClick;
			base.Dispose(disposing);
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000C3917 File Offset: 0x000C1B17
		protected override bool GetHitTest(Point point)
		{
			return this.InheritanceAttribute != InheritanceAttribute.InheritedReadOnly && this.splitContainerSelected;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000C3930 File Offset: 0x000C1B30
		protected override ControlBodyGlyph GetControlGlyph(GlyphSelectionType selectionType)
		{
			SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
			if (selectionManager != null)
			{
				Rectangle bounds = base.BehaviorService.ControlRectInAdornerWindow(this.splitterPanel1);
				SplitterPanelDesigner splitterPanelDesigner = this.designerHost.GetDesigner(this.splitterPanel1) as SplitterPanelDesigner;
				this.OnSetCursor();
				if (splitterPanelDesigner != null)
				{
					ControlBodyGlyph value = new ControlBodyGlyph(bounds, Cursor.Current, this.splitterPanel1, splitterPanelDesigner);
					selectionManager.BodyGlyphAdorner.Glyphs.Add(value);
				}
				bounds = base.BehaviorService.ControlRectInAdornerWindow(this.splitterPanel2);
				splitterPanelDesigner = (this.designerHost.GetDesigner(this.splitterPanel2) as SplitterPanelDesigner);
				if (splitterPanelDesigner != null)
				{
					ControlBodyGlyph value = new ControlBodyGlyph(bounds, Cursor.Current, this.splitterPanel2, splitterPanelDesigner);
					selectionManager.BodyGlyphAdorner.Glyphs.Add(value);
				}
			}
			return base.GetControlGlyph(selectionType);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000C3A0C File Offset: 0x000C1C0C
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			base.AutoResizeHandles = true;
			this.splitContainer = (component as SplitContainer);
			this.splitterPanel1 = this.splitContainer.Panel1;
			this.splitterPanel2 = this.splitContainer.Panel2;
			base.EnableDesignMode(this.splitContainer.Panel1, "Panel1");
			base.EnableDesignMode(this.splitContainer.Panel2, "Panel2");
			this.designerHost = (IDesignerHost)component.Site.GetService(typeof(IDesignerHost));
			if (this.selectedPanel == null)
			{
				this.Selected = this.splitterPanel1;
			}
			this.splitContainer.MouseDown += this.OnSplitContainer;
			this.splitContainer.SplitterMoved += this.OnSplitterMoved;
			this.splitContainer.SplitterMoving += this.OnSplitterMoving;
			this.splitContainer.DoubleClick += this.OnSplitContainerDoubleClick;
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			if (selectionService != null)
			{
				selectionService.SelectionChanged += this.OnSelectionChanged;
			}
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000C3B40 File Offset: 0x000C1D40
		protected override void OnPaintAdornments(PaintEventArgs pe)
		{
			try
			{
				this.disableDrawGrid = true;
				base.OnPaintAdornments(pe);
			}
			finally
			{
				this.disableDrawGrid = false;
			}
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x00004443 File Offset: 0x00002643
		public override bool CanParent(Control control)
		{
			return false;
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000C3B78 File Offset: 0x000C1D78
		private void OnSplitContainer(object sender, MouseEventArgs e)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			selectionService.SetSelectedComponents(new object[]
			{
				this.Control
			});
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000C3BB0 File Offset: 0x000C1DB0
		private void OnSplitContainerDoubleClick(object sender, EventArgs e)
		{
			if (this.splitContainerSelected)
			{
				try
				{
					this.DoDefaultAction();
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
					base.DisplayError(ex);
				}
			}
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000C3BF4 File Offset: 0x000C1DF4
		private void OnSplitterMoved(object sender, SplitterEventArgs e)
		{
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly || this.splitterDistanceException)
			{
				return;
			}
			try
			{
				base.RaiseComponentChanging(TypeDescriptor.GetProperties(this.splitContainer)["SplitterDistance"]);
				base.RaiseComponentChanged(TypeDescriptor.GetProperties(this.splitContainer)["SplitterDistance"], null, null);
				if (this.disabledGlyphs)
				{
					base.BehaviorService.EnableAllAdorners(true);
					SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
					if (selectionManager != null)
					{
						selectionManager.Refresh();
					}
					this.disabledGlyphs = false;
				}
			}
			catch (InvalidOperationException ex)
			{
				IUIService iuiservice = (IUIService)base.Component.Site.GetService(typeof(IUIService));
				iuiservice.ShowError(ex.Message);
			}
			catch (CheckoutException ex2)
			{
				if (ex2 == CheckoutException.Canceled)
				{
					try
					{
						this.splitterDistanceException = true;
						this.splitContainer.SplitterDistance = this.initialSplitterDist;
						goto IL_E7;
					}
					finally
					{
						this.splitterDistanceException = false;
					}
					goto IL_E5;
					IL_E7:
					return;
				}
				IL_E5:
				throw;
			}
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000C3D14 File Offset: 0x000C1F14
		private void OnSplitterMoving(object sender, SplitterCancelEventArgs e)
		{
			this.initialSplitterDist = this.splitContainer.SplitterDistance;
			if (this.InheritanceAttribute == InheritanceAttribute.InheritedReadOnly)
			{
				return;
			}
			this.disabledGlyphs = true;
			Adorner adorner = null;
			SelectionManager selectionManager = (SelectionManager)this.GetService(typeof(SelectionManager));
			if (selectionManager != null)
			{
				adorner = selectionManager.BodyGlyphAdorner;
			}
			foreach (Adorner adorner2 in base.BehaviorService.Adorners)
			{
				if (adorner == null || !adorner2.Equals(adorner))
				{
					adorner2.EnabledInternal = false;
				}
			}
			base.BehaviorService.Invalidate();
			ArrayList arrayList = new ArrayList();
			foreach (object obj in adorner.Glyphs)
			{
				ControlBodyGlyph controlBodyGlyph = (ControlBodyGlyph)obj;
				if (!(controlBodyGlyph.RelatedComponent is SplitterPanel))
				{
					arrayList.Add(controlBodyGlyph);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Glyph value = (Glyph)obj2;
				adorner.Glyphs.Remove(value);
			}
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000C3E8C File Offset: 0x000C208C
		private void OnSelectionChanged(object sender, EventArgs e)
		{
			ISelectionService selectionService = (ISelectionService)this.GetService(typeof(ISelectionService));
			this.splitContainerSelected = false;
			if (selectionService != null)
			{
				ICollection selectedComponents = selectionService.GetSelectedComponents();
				foreach (object obj in selectedComponents)
				{
					SplitterPanel splitterPanel = SplitContainerDesigner.CheckIfPanelSelected(obj);
					if (splitterPanel != null && splitterPanel.Parent == this.splitContainer)
					{
						this.splitContainerSelected = false;
						this.Selected = splitterPanel;
						break;
					}
					this.Selected = null;
					if (obj == this.splitContainer)
					{
						this.splitContainerSelected = true;
						break;
					}
				}
			}
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000C3F44 File Offset: 0x000C2144
		private static SplitterPanel CheckIfPanelSelected(object comp)
		{
			return comp as SplitterPanel;
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000C3F4C File Offset: 0x000C214C
		internal void SplitterPanelHover()
		{
			this.OnMouseHover();
		}

		// Token: 0x040018C9 RID: 6345
		private const string panel1Name = "Panel1";

		// Token: 0x040018CA RID: 6346
		private const string panel2Name = "Panel2";

		// Token: 0x040018CB RID: 6347
		private IDesignerHost designerHost;

		// Token: 0x040018CC RID: 6348
		private SplitContainer splitContainer;

		// Token: 0x040018CD RID: 6349
		private SplitterPanel selectedPanel;

		// Token: 0x040018CE RID: 6350
		private static int numberOfSplitterPanels = 2;

		// Token: 0x040018CF RID: 6351
		private SplitterPanel splitterPanel1;

		// Token: 0x040018D0 RID: 6352
		private SplitterPanel splitterPanel2;

		// Token: 0x040018D1 RID: 6353
		private bool disableDrawGrid;

		// Token: 0x040018D2 RID: 6354
		private bool disabledGlyphs;

		// Token: 0x040018D3 RID: 6355
		private bool splitContainerSelected;

		// Token: 0x040018D4 RID: 6356
		private int initialSplitterDist;

		// Token: 0x040018D5 RID: 6357
		private bool splitterDistanceException;

		// Token: 0x02000590 RID: 1424
		private class OrientationActionList : DesignerActionList
		{
			// Token: 0x060032D3 RID: 13011 RVA: 0x00113664 File Offset: 0x00111864
			public OrientationActionList(SplitContainerDesigner owner) : base(owner.Component)
			{
				this.owner = owner;
				this.ownerComponent = (owner.Component as Component);
				if (this.ownerComponent != null)
				{
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.ownerComponent)["Orientation"];
					if (propertyDescriptor != null)
					{
						this.actionName = (((Orientation)propertyDescriptor.GetValue(this.ownerComponent) == Orientation.Horizontal) ? SR.GetString("DesignerShortcutVerticalOrientation") : SR.GetString("DesignerShortcutHorizontalOrientation"));
					}
				}
			}

			// Token: 0x060032D4 RID: 13012 RVA: 0x001136EC File Offset: 0x001118EC
			private void OnOrientationActionClick(object sender, EventArgs e)
			{
				DesignerVerb designerVerb = sender as DesignerVerb;
				if (designerVerb != null)
				{
					Orientation orientation = designerVerb.Text.Equals(SR.GetString("DesignerShortcutHorizontalOrientation")) ? Orientation.Horizontal : Orientation.Vertical;
					this.actionName = ((orientation == Orientation.Horizontal) ? SR.GetString("DesignerShortcutVerticalOrientation") : SR.GetString("DesignerShortcutHorizontalOrientation"));
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.ownerComponent)["Orientation"];
					if (propertyDescriptor != null && (Orientation)propertyDescriptor.GetValue(this.ownerComponent) != orientation)
					{
						propertyDescriptor.SetValue(this.ownerComponent, orientation);
					}
					DesignerActionUIService designerActionUIService = (DesignerActionUIService)this.owner.GetService(typeof(DesignerActionUIService));
					if (designerActionUIService != null)
					{
						designerActionUIService.Refresh(this.ownerComponent);
					}
				}
			}

			// Token: 0x060032D5 RID: 13013 RVA: 0x001137AC File Offset: 0x001119AC
			public override DesignerActionItemCollection GetSortedActionItems()
			{
				return new DesignerActionItemCollection
				{
					new DesignerActionVerbItem(new DesignerVerb(this.actionName, new EventHandler(this.OnOrientationActionClick)))
				};
			}

			// Token: 0x040021F0 RID: 8688
			private string actionName;

			// Token: 0x040021F1 RID: 8689
			private SplitContainerDesigner owner;

			// Token: 0x040021F2 RID: 8690
			private Component ownerComponent;
		}
	}
}
