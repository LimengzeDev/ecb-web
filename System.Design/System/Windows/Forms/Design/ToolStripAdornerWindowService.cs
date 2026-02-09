using System;
using System.Collections;
using System.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200034C RID: 844
	internal sealed class ToolStripAdornerWindowService : IDisposable
	{
		// Token: 0x06002162 RID: 8546 RVA: 0x000CB950 File Offset: 0x000C9B50
		internal ToolStripAdornerWindowService(IServiceProvider serviceProvider, Control windowFrame)
		{
			this.serviceProvider = serviceProvider;
			this.toolStripAdornerWindow = new ToolStripAdornerWindowService.ToolStripAdornerWindow(windowFrame);
			this.bs = (BehaviorService)serviceProvider.GetService(typeof(BehaviorService));
			int adornerWindowIndex = this.bs.AdornerWindowIndex;
			this.os = (IOverlayService)serviceProvider.GetService(typeof(IOverlayService));
			if (this.os != null)
			{
				this.os.InsertOverlay(this.toolStripAdornerWindow, adornerWindowIndex);
			}
			this.dropDownAdorner = new Adorner();
			int count = this.bs.Adorners.Count;
			if (count > 1)
			{
				this.bs.Adorners.Insert(count - 1, this.dropDownAdorner);
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000CBA0B File Offset: 0x000C9C0B
		internal Control ToolStripAdornerWindowControl
		{
			get
			{
				return this.toolStripAdornerWindow;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000CBA13 File Offset: 0x000C9C13
		public Graphics ToolStripAdornerWindowGraphics
		{
			get
			{
				return this.toolStripAdornerWindow.CreateGraphics();
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000CBA20 File Offset: 0x000C9C20
		internal Adorner DropDownAdorner
		{
			get
			{
				return this.dropDownAdorner;
			}
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000CBA28 File Offset: 0x000C9C28
		public void Dispose()
		{
			if (this.os != null)
			{
				this.os.RemoveOverlay(this.toolStripAdornerWindow);
			}
			this.toolStripAdornerWindow.Dispose();
			if (this.bs != null)
			{
				this.bs.Adorners.Remove(this.dropDownAdorner);
				this.bs = null;
			}
			if (this.dropDownAdorner != null)
			{
				this.dropDownAdorner.Glyphs.Clear();
				this.dropDownAdorner = null;
			}
		}

		// Token: 0x06002167 RID: 8551 RVA: 0x000CBAA0 File Offset: 0x000C9CA0
		public Point AdornerWindowPointToScreen(Point p)
		{
			NativeMethods.POINT point = new NativeMethods.POINT(p.X, p.Y);
			NativeMethods.MapWindowPoints(this.toolStripAdornerWindow.Handle, IntPtr.Zero, point, 1);
			return new Point(point.x, point.y);
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x000CBAEC File Offset: 0x000C9CEC
		public Point AdornerWindowToScreen()
		{
			Point p = new Point(0, 0);
			return this.AdornerWindowPointToScreen(p);
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x000CBB0C File Offset: 0x000C9D0C
		public Point ControlToAdornerWindow(Control c)
		{
			if (c.Parent == null)
			{
				return Point.Empty;
			}
			NativeMethods.POINT point = new NativeMethods.POINT();
			point.x = c.Left;
			point.y = c.Top;
			NativeMethods.MapWindowPoints(c.Parent.Handle, this.toolStripAdornerWindow.Handle, point, 1);
			return new Point(point.x, point.y);
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000CBB74 File Offset: 0x000C9D74
		public void Invalidate()
		{
			this.toolStripAdornerWindow.InvalidateAdornerWindow();
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000CBB81 File Offset: 0x000C9D81
		public void Invalidate(Rectangle rect)
		{
			this.toolStripAdornerWindow.InvalidateAdornerWindow(rect);
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x000CBB8F File Offset: 0x000C9D8F
		public void Invalidate(Region r)
		{
			this.toolStripAdornerWindow.InvalidateAdornerWindow(r);
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000CBB9D File Offset: 0x000C9D9D
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x000CBBA5 File Offset: 0x000C9DA5
		internal ArrayList DropDowns
		{
			get
			{
				return this.dropDownCollection;
			}
			set
			{
				if (this.dropDownCollection == null)
				{
					this.dropDownCollection = new ArrayList();
				}
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x000CBBBA File Offset: 0x000C9DBA
		internal void ProcessPaintMessage(Rectangle paintRect)
		{
			this.toolStripAdornerWindow.Invalidate(paintRect);
		}

		// Token: 0x04001935 RID: 6453
		private IServiceProvider serviceProvider;

		// Token: 0x04001936 RID: 6454
		private ToolStripAdornerWindowService.ToolStripAdornerWindow toolStripAdornerWindow;

		// Token: 0x04001937 RID: 6455
		private BehaviorService bs;

		// Token: 0x04001938 RID: 6456
		private Adorner dropDownAdorner;

		// Token: 0x04001939 RID: 6457
		private ArrayList dropDownCollection;

		// Token: 0x0400193A RID: 6458
		private IOverlayService os;

		// Token: 0x02000597 RID: 1431
		private class ToolStripAdornerWindow : Control
		{
			// Token: 0x06003325 RID: 13093 RVA: 0x001165C8 File Offset: 0x001147C8
			internal ToolStripAdornerWindow(Control designerFrame)
			{
				this.designerFrame = designerFrame;
				this.Dock = DockStyle.Fill;
				this.AllowDrop = true;
				this.Text = "ToolStripAdornerWindow";
				base.SetStyle(ControlStyles.Opaque, true);
			}

			// Token: 0x170009FD RID: 2557
			// (get) Token: 0x06003326 RID: 13094 RVA: 0x001165F8 File Offset: 0x001147F8
			protected override CreateParams CreateParams
			{
				get
				{
					CreateParams createParams = base.CreateParams;
					createParams.Style &= -100663297;
					createParams.ExStyle |= 32;
					return createParams;
				}
			}

			// Token: 0x06003327 RID: 13095 RVA: 0x0011662E File Offset: 0x0011482E
			protected override void OnHandleCreated(EventArgs e)
			{
				base.OnHandleCreated(e);
			}

			// Token: 0x06003328 RID: 13096 RVA: 0x00116637 File Offset: 0x00114837
			protected override void OnHandleDestroyed(EventArgs e)
			{
				base.OnHandleDestroyed(e);
			}

			// Token: 0x06003329 RID: 13097 RVA: 0x00116640 File Offset: 0x00114840
			protected override void Dispose(bool disposing)
			{
				if (disposing && this.designerFrame != null)
				{
					this.designerFrame = null;
				}
				base.Dispose(disposing);
			}

			// Token: 0x170009FE RID: 2558
			// (get) Token: 0x0600332A RID: 13098 RVA: 0x0011665B File Offset: 0x0011485B
			private bool DesignerFrameValid
			{
				get
				{
					return this.designerFrame != null && !this.designerFrame.IsDisposed && this.designerFrame.IsHandleCreated;
				}
			}

			// Token: 0x0600332B RID: 13099 RVA: 0x00116682 File Offset: 0x00114882
			internal void InvalidateAdornerWindow()
			{
				if (this.DesignerFrameValid)
				{
					this.designerFrame.Invalidate(true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x0600332C RID: 13100 RVA: 0x001166A3 File Offset: 0x001148A3
			internal void InvalidateAdornerWindow(Region region)
			{
				if (this.DesignerFrameValid)
				{
					this.designerFrame.Invalidate(region, true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x0600332D RID: 13101 RVA: 0x001166C5 File Offset: 0x001148C5
			internal void InvalidateAdornerWindow(Rectangle rectangle)
			{
				if (this.DesignerFrameValid)
				{
					this.designerFrame.Invalidate(rectangle, true);
					this.designerFrame.Update();
				}
			}

			// Token: 0x0600332E RID: 13102 RVA: 0x001166E8 File Offset: 0x001148E8
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg == 132)
				{
					m.Result = (IntPtr)(-1);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x0400222B RID: 8747
			private Control designerFrame;
		}
	}
}
