using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Internal;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000496 RID: 1174
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ToolboxItem(false)]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public partial class ComponentEditorForm : Form
	{
		// Token: 0x06004FCB RID: 20427 RVA: 0x0014B954 File Offset: 0x00149B54
		public ComponentEditorForm(object component, Type[] pageTypes)
		{
			if (!(component is IComponent))
			{
				throw new ArgumentException(SR.GetString("ComponentEditorFormBadComponent"), "component");
			}
			this.component = (IComponent)component;
			this.pageTypes = pageTypes;
			this.dirty = false;
			this.firstActivate = true;
			this.activePage = -1;
			this.initialActivePage = 0;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MinimizeBox = false;
			base.MaximizeBox = false;
			base.ShowInTaskbar = false;
			base.Icon = null;
			base.StartPosition = FormStartPosition.CenterParent;
			this.OnNewObjects();
			this.OnConfigureUI();
		}

		// Token: 0x06004FCC RID: 20428 RVA: 0x0014BA00 File Offset: 0x00149C00
		internal virtual void ApplyChanges(bool lastApply)
		{
			if (this.dirty)
			{
				IComponentChangeService componentChangeService = null;
				if (this.component.Site != null)
				{
					componentChangeService = (IComponentChangeService)this.component.Site.GetService(typeof(IComponentChangeService));
					if (componentChangeService != null)
					{
						try
						{
							componentChangeService.OnComponentChanging(this.component, null);
						}
						catch (CheckoutException ex)
						{
							if (ex == CheckoutException.Canceled)
							{
								return;
							}
							throw ex;
						}
					}
				}
				for (int i = 0; i < this.pageSites.Length; i++)
				{
					if (this.pageSites[i].Dirty)
					{
						this.pageSites[i].GetPageControl().ApplyChanges();
						this.pageSites[i].Dirty = false;
					}
				}
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanged(this.component, null, null, null);
				}
				this.applyButton.Enabled = false;
				this.cancelButton.Text = SR.GetString("CloseCaption");
				this.dirty = false;
				if (!lastApply)
				{
					for (int j = 0; j < this.pageSites.Length; j++)
					{
						this.pageSites[j].GetPageControl().OnApplyComplete();
					}
				}
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x06004FCD RID: 20429 RVA: 0x00102886 File Offset: 0x00100A86
		// (set) Token: 0x06004FCE RID: 20430 RVA: 0x0010288E File Offset: 0x00100A8E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
			}
		}

		// Token: 0x14000407 RID: 1031
		// (add) Token: 0x06004FCF RID: 20431 RVA: 0x00102897 File Offset: 0x00100A97
		// (remove) Token: 0x06004FD0 RID: 20432 RVA: 0x001028A0 File Offset: 0x00100AA0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler AutoSizeChanged
		{
			add
			{
				base.AutoSizeChanged += value;
			}
			remove
			{
				base.AutoSizeChanged -= value;
			}
		}

		// Token: 0x06004FD1 RID: 20433 RVA: 0x0014BB20 File Offset: 0x00149D20
		private void OnButtonClick(object sender, EventArgs e)
		{
			if (sender == this.okButton)
			{
				this.ApplyChanges(true);
				base.DialogResult = DialogResult.OK;
				return;
			}
			if (sender == this.cancelButton)
			{
				base.DialogResult = DialogResult.Cancel;
				return;
			}
			if (sender == this.applyButton)
			{
				this.ApplyChanges(false);
				return;
			}
			if (sender == this.helpButton)
			{
				this.ShowPageHelp();
			}
		}

		// Token: 0x06004FD2 RID: 20434 RVA: 0x0014BB78 File Offset: 0x00149D78
		private void OnConfigureUI()
		{
			Font font = Control.DefaultFont;
			if (this.component.Site != null)
			{
				IUIService iuiservice = (IUIService)this.component.Site.GetService(typeof(IUIService));
				if (iuiservice != null)
				{
					font = (Font)iuiservice.Styles["DialogFont"];
				}
			}
			this.Font = font;
			this.okButton = new Button();
			this.cancelButton = new Button();
			this.applyButton = new Button();
			this.helpButton = new Button();
			this.selectorImageList = new ImageList();
			this.selectorImageList.ImageSize = new Size(16, 16);
			this.selector = new ComponentEditorForm.PageSelector();
			this.selector.ImageList = this.selectorImageList;
			this.selector.AfterSelect += this.OnSelChangeSelector;
			Label label = new Label();
			label.BackColor = SystemColors.ControlDark;
			int num = 90;
			if (this.pageSites != null)
			{
				for (int i = 0; i < this.pageSites.Length; i++)
				{
					ComponentEditorPage pageControl = this.pageSites[i].GetPageControl();
					string title = pageControl.Title;
					Graphics graphics = base.CreateGraphicsInternal();
					int num2 = (int)graphics.MeasureString(title, this.Font).Width;
					graphics.Dispose();
					this.selectorImageList.Images.Add(pageControl.Icon.ToBitmap());
					this.selector.Nodes.Add(new TreeNode(title, i, i));
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			num += 10;
			string text = string.Empty;
			ISite site = this.component.Site;
			if (site != null)
			{
				text = SR.GetString("ComponentEditorFormProperties", new object[]
				{
					site.Name
				});
			}
			else
			{
				text = SR.GetString("ComponentEditorFormPropertiesNoName");
			}
			this.Text = text;
			Rectangle rectangle = new Rectangle(12 + num, 16, this.maxSize.Width, this.maxSize.Height);
			this.pageHost.Bounds = rectangle;
			label.Bounds = new Rectangle(rectangle.X, 6, rectangle.Width, 4);
			if (this.pageSites != null)
			{
				Rectangle bounds = new Rectangle(0, 0, rectangle.Width, rectangle.Height);
				for (int j = 0; j < this.pageSites.Length; j++)
				{
					ComponentEditorPage pageControl2 = this.pageSites[j].GetPageControl();
					pageControl2.GetControl().Bounds = bounds;
				}
			}
			int width = SystemInformation.FixedFrameBorderSize.Width;
			Rectangle bounds2 = rectangle;
			Size size = new Size(bounds2.Width + 3 * (6 + width) + num, bounds2.Height + 4 + 24 + 23 + 2 * width + SystemInformation.CaptionHeight);
			base.Size = size;
			this.selector.Bounds = new Rectangle(6, 6, num, bounds2.Height + 4 + 12 + 23);
			bounds2.X = bounds2.Width + bounds2.X - 80;
			bounds2.Y = bounds2.Height + bounds2.Y + 6;
			bounds2.Width = 80;
			bounds2.Height = 23;
			this.helpButton.Bounds = bounds2;
			this.helpButton.Text = SR.GetString("HelpCaption");
			this.helpButton.Click += this.OnButtonClick;
			this.helpButton.Enabled = false;
			this.helpButton.FlatStyle = FlatStyle.System;
			bounds2.X -= 86;
			this.applyButton.Bounds = bounds2;
			this.applyButton.Text = SR.GetString("ApplyCaption");
			this.applyButton.Click += this.OnButtonClick;
			this.applyButton.Enabled = false;
			this.applyButton.FlatStyle = FlatStyle.System;
			bounds2.X -= 86;
			this.cancelButton.Bounds = bounds2;
			this.cancelButton.Text = SR.GetString("CancelCaption");
			this.cancelButton.Click += this.OnButtonClick;
			this.cancelButton.FlatStyle = FlatStyle.System;
			base.CancelButton = this.cancelButton;
			bounds2.X -= 86;
			this.okButton.Bounds = bounds2;
			this.okButton.Text = SR.GetString("OKCaption");
			this.okButton.Click += this.OnButtonClick;
			this.okButton.FlatStyle = FlatStyle.System;
			base.AcceptButton = this.okButton;
			base.Controls.Clear();
			base.Controls.AddRange(new Control[]
			{
				this.selector,
				label,
				this.pageHost,
				this.okButton,
				this.cancelButton,
				this.applyButton,
				this.helpButton
			});
			this.AutoScaleBaseSize = new Size(5, 14);
			base.ApplyAutoScaling();
		}

		// Token: 0x06004FD3 RID: 20435 RVA: 0x0014C094 File Offset: 0x0014A294
		protected override void OnActivated(EventArgs e)
		{
			base.OnActivated(e);
			if (this.firstActivate)
			{
				this.firstActivate = false;
				this.selector.SelectedNode = this.selector.Nodes[this.initialActivePage];
				this.pageSites[this.initialActivePage].Active = true;
				this.activePage = this.initialActivePage;
				this.helpButton.Enabled = this.pageSites[this.activePage].GetPageControl().SupportsHelp();
			}
		}

		// Token: 0x06004FD4 RID: 20436 RVA: 0x0014C119 File Offset: 0x0014A319
		protected override void OnHelpRequested(HelpEventArgs e)
		{
			base.OnHelpRequested(e);
			this.ShowPageHelp();
		}

		// Token: 0x06004FD5 RID: 20437 RVA: 0x0014C128 File Offset: 0x0014A328
		private void OnNewObjects()
		{
			this.pageSites = null;
			this.maxSize = new Size(258, 24 * this.pageTypes.Length);
			this.pageSites = new ComponentEditorForm.ComponentEditorPageSite[this.pageTypes.Length];
			for (int i = 0; i < this.pageTypes.Length; i++)
			{
				this.pageSites[i] = new ComponentEditorForm.ComponentEditorPageSite(this.pageHost, this.pageTypes[i], this.component, this);
				ComponentEditorPage pageControl = this.pageSites[i].GetPageControl();
				Size size = pageControl.Size;
				if (size.Width > this.maxSize.Width)
				{
					this.maxSize.Width = size.Width;
				}
				if (size.Height > this.maxSize.Height)
				{
					this.maxSize.Height = size.Height;
				}
			}
			for (int j = 0; j < this.pageSites.Length; j++)
			{
				this.pageSites[j].GetPageControl().Size = this.maxSize;
			}
		}

		// Token: 0x06004FD6 RID: 20438 RVA: 0x0014C234 File Offset: 0x0014A434
		protected virtual void OnSelChangeSelector(object source, TreeViewEventArgs e)
		{
			if (this.firstActivate)
			{
				return;
			}
			int index = this.selector.SelectedNode.Index;
			if (index == this.activePage)
			{
				return;
			}
			if (this.activePage != -1)
			{
				if (this.pageSites[this.activePage].AutoCommit)
				{
					this.ApplyChanges(false);
				}
				this.pageSites[this.activePage].Active = false;
			}
			this.activePage = index;
			this.pageSites[this.activePage].Active = true;
			this.helpButton.Enabled = this.pageSites[this.activePage].GetPageControl().SupportsHelp();
		}

		// Token: 0x06004FD7 RID: 20439 RVA: 0x0014C2D8 File Offset: 0x0014A4D8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public override bool PreProcessMessage(ref Message msg)
		{
			return (this.pageSites != null && this.pageSites[this.activePage].GetPageControl().IsPageMessage(ref msg)) || base.PreProcessMessage(ref msg);
		}

		// Token: 0x06004FD8 RID: 20440 RVA: 0x0014C305 File Offset: 0x0014A505
		internal virtual void SetDirty()
		{
			this.dirty = true;
			this.applyButton.Enabled = true;
			this.cancelButton.Text = SR.GetString("CancelCaption");
		}

		// Token: 0x06004FD9 RID: 20441 RVA: 0x0014C32F File Offset: 0x0014A52F
		public virtual DialogResult ShowForm()
		{
			return this.ShowForm(null, 0);
		}

		// Token: 0x06004FDA RID: 20442 RVA: 0x0014C339 File Offset: 0x0014A539
		public virtual DialogResult ShowForm(int page)
		{
			return this.ShowForm(null, page);
		}

		// Token: 0x06004FDB RID: 20443 RVA: 0x0014C343 File Offset: 0x0014A543
		public virtual DialogResult ShowForm(IWin32Window owner)
		{
			return this.ShowForm(owner, 0);
		}

		// Token: 0x06004FDC RID: 20444 RVA: 0x0014C34D File Offset: 0x0014A54D
		public virtual DialogResult ShowForm(IWin32Window owner, int page)
		{
			this.initialActivePage = page;
			base.ShowDialog(owner);
			return base.DialogResult;
		}

		// Token: 0x06004FDD RID: 20445 RVA: 0x0014C364 File Offset: 0x0014A564
		private void ShowPageHelp()
		{
			if (this.pageSites[this.activePage].GetPageControl().SupportsHelp())
			{
				this.pageSites[this.activePage].GetPageControl().ShowHelp();
			}
		}

		// Token: 0x040033DF RID: 13279
		private IComponent component;

		// Token: 0x040033E0 RID: 13280
		private Type[] pageTypes;

		// Token: 0x040033E1 RID: 13281
		private ComponentEditorForm.ComponentEditorPageSite[] pageSites;

		// Token: 0x040033E2 RID: 13282
		private Size maxSize = Size.Empty;

		// Token: 0x040033E3 RID: 13283
		private int initialActivePage;

		// Token: 0x040033E4 RID: 13284
		private int activePage;

		// Token: 0x040033E5 RID: 13285
		private bool dirty;

		// Token: 0x040033E6 RID: 13286
		private bool firstActivate;

		// Token: 0x040033E7 RID: 13287
		private Panel pageHost = new Panel();

		// Token: 0x040033E8 RID: 13288
		private ComponentEditorForm.PageSelector selector;

		// Token: 0x040033E9 RID: 13289
		private ImageList selectorImageList;

		// Token: 0x040033EA RID: 13290
		private Button okButton;

		// Token: 0x040033EB RID: 13291
		private Button cancelButton;

		// Token: 0x040033EC RID: 13292
		private Button applyButton;

		// Token: 0x040033ED RID: 13293
		private Button helpButton;

		// Token: 0x040033EE RID: 13294
		private const int BUTTON_WIDTH = 80;

		// Token: 0x040033EF RID: 13295
		private const int BUTTON_HEIGHT = 23;

		// Token: 0x040033F0 RID: 13296
		private const int BUTTON_PAD = 6;

		// Token: 0x040033F1 RID: 13297
		private const int MIN_SELECTOR_WIDTH = 90;

		// Token: 0x040033F2 RID: 13298
		private const int SELECTOR_PADDING = 10;

		// Token: 0x040033F3 RID: 13299
		private const int STRIP_HEIGHT = 4;

		// Token: 0x0200083C RID: 2108
		private sealed class ComponentEditorPageSite : IComponentEditorPageSite
		{
			// Token: 0x06006F59 RID: 28505 RVA: 0x001986F0 File Offset: 0x001968F0
			internal ComponentEditorPageSite(Control parent, Type pageClass, IComponent component, ComponentEditorForm form)
			{
				this.component = component;
				this.parent = parent;
				this.isActive = false;
				this.isDirty = false;
				if (form == null)
				{
					throw new ArgumentNullException("form");
				}
				this.form = form;
				try
				{
					this.pageControl = (ComponentEditorPage)SecurityUtils.SecureCreateInstance(pageClass);
				}
				catch (TargetInvocationException ex)
				{
					throw new TargetInvocationException(SR.GetString("ExceptionCreatingCompEditorControl", new object[]
					{
						ex.ToString()
					}), ex.InnerException);
				}
				this.pageControl.SetSite(this);
				this.pageControl.SetComponent(component);
			}

			// Token: 0x17001815 RID: 6165
			// (set) Token: 0x06006F5A RID: 28506 RVA: 0x00198798 File Offset: 0x00196998
			internal bool Active
			{
				set
				{
					if (value)
					{
						this.pageControl.CreateControl();
						this.pageControl.Activate();
					}
					else
					{
						this.pageControl.Deactivate();
					}
					this.isActive = value;
				}
			}

			// Token: 0x17001816 RID: 6166
			// (get) Token: 0x06006F5B RID: 28507 RVA: 0x001987C7 File Offset: 0x001969C7
			internal bool AutoCommit
			{
				get
				{
					return this.pageControl.CommitOnDeactivate;
				}
			}

			// Token: 0x17001817 RID: 6167
			// (get) Token: 0x06006F5C RID: 28508 RVA: 0x001987D4 File Offset: 0x001969D4
			// (set) Token: 0x06006F5D RID: 28509 RVA: 0x001987DC File Offset: 0x001969DC
			internal bool Dirty
			{
				get
				{
					return this.isDirty;
				}
				set
				{
					this.isDirty = value;
				}
			}

			// Token: 0x06006F5E RID: 28510 RVA: 0x001987E5 File Offset: 0x001969E5
			public Control GetControl()
			{
				return this.parent;
			}

			// Token: 0x06006F5F RID: 28511 RVA: 0x001987ED File Offset: 0x001969ED
			internal ComponentEditorPage GetPageControl()
			{
				return this.pageControl;
			}

			// Token: 0x06006F60 RID: 28512 RVA: 0x001987F5 File Offset: 0x001969F5
			public void SetDirty()
			{
				if (this.isActive)
				{
					this.Dirty = true;
				}
				this.form.SetDirty();
			}

			// Token: 0x040042B9 RID: 17081
			internal IComponent component;

			// Token: 0x040042BA RID: 17082
			internal ComponentEditorPage pageControl;

			// Token: 0x040042BB RID: 17083
			internal Control parent;

			// Token: 0x040042BC RID: 17084
			internal bool isActive;

			// Token: 0x040042BD RID: 17085
			internal bool isDirty;

			// Token: 0x040042BE RID: 17086
			private ComponentEditorForm form;
		}

		// Token: 0x0200083D RID: 2109
		internal sealed class PageSelector : TreeView
		{
			// Token: 0x06006F61 RID: 28513 RVA: 0x00198814 File Offset: 0x00196A14
			public PageSelector()
			{
				base.HotTracking = true;
				base.HideSelection = false;
				this.BackColor = SystemColors.Control;
				base.Indent = 0;
				base.LabelEdit = false;
				base.Scrollable = false;
				base.ShowLines = false;
				base.ShowPlusMinus = false;
				base.ShowRootLines = false;
				base.BorderStyle = BorderStyle.None;
				base.Indent = 0;
				base.FullRowSelect = true;
			}

			// Token: 0x17001818 RID: 6168
			// (get) Token: 0x06006F62 RID: 28514 RVA: 0x00198880 File Offset: 0x00196A80
			protected override CreateParams CreateParams
			{
				[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					CreateParams createParams = base.CreateParams;
					createParams.ExStyle |= 131072;
					return createParams;
				}
			}

			// Token: 0x06006F63 RID: 28515 RVA: 0x001988A8 File Offset: 0x00196AA8
			private void CreateDitherBrush()
			{
				short[] lpvBits = new short[]
				{
					-21846,
					21845,
					-21846,
					21845,
					-21846,
					21845,
					-21846,
					21845
				};
				IntPtr intPtr = SafeNativeMethods.CreateBitmap(8, 8, 1, 1, lpvBits);
				if (intPtr != IntPtr.Zero)
				{
					this.hbrushDither = SafeNativeMethods.CreatePatternBrush(new HandleRef(null, intPtr));
					SafeNativeMethods.DeleteObject(new HandleRef(null, intPtr));
				}
			}

			// Token: 0x06006F64 RID: 28516 RVA: 0x00198900 File Offset: 0x00196B00
			private void DrawTreeItem(string itemText, int imageIndex, IntPtr dc, NativeMethods.RECT rcIn, int state, int backColor, int textColor)
			{
				IntNativeMethods.SIZE size = new IntNativeMethods.SIZE();
				IntNativeMethods.RECT rect = default(IntNativeMethods.RECT);
				IntNativeMethods.RECT rect2 = new IntNativeMethods.RECT(rcIn.left, rcIn.top, rcIn.right, rcIn.bottom);
				ImageList imageList = base.ImageList;
				IntPtr intPtr = IntPtr.Zero;
				if ((state & 2) != 0)
				{
					intPtr = SafeNativeMethods.SelectObject(new HandleRef(null, dc), new HandleRef(base.Parent, base.Parent.FontHandle));
				}
				if ((state & 1) != 0 && this.hbrushDither != IntPtr.Zero)
				{
					this.FillRectDither(dc, rcIn);
					SafeNativeMethods.SetBkMode(new HandleRef(null, dc), 1);
				}
				else
				{
					SafeNativeMethods.SetBkColor(new HandleRef(null, dc), backColor);
					IntUnsafeNativeMethods.ExtTextOut(new HandleRef(null, dc), 0, 0, 6, ref rect2, null, 0, null);
				}
				IntUnsafeNativeMethods.GetTextExtentPoint32(new HandleRef(null, dc), itemText, size);
				rect.left = rect2.left + 16 + 8;
				rect.top = rect2.top + (rect2.bottom - rect2.top - size.cy >> 1);
				rect.bottom = rect.top + size.cy;
				rect.right = rect2.right;
				SafeNativeMethods.SetTextColor(new HandleRef(null, dc), textColor);
				IntUnsafeNativeMethods.DrawText(new HandleRef(null, dc), itemText, ref rect, 34820);
				SafeNativeMethods.ImageList_Draw(new HandleRef(imageList, imageList.Handle), imageIndex, new HandleRef(null, dc), 4, rect2.top + (rect2.bottom - rect2.top - 16 >> 1), 1);
				if ((state & 2) != 0)
				{
					int clr = SafeNativeMethods.SetBkColor(new HandleRef(null, dc), ColorTranslator.ToWin32(SystemColors.ControlLightLight));
					rect.left = rect2.left;
					rect.top = rect2.top;
					rect.bottom = rect2.top + 1;
					rect.right = rect2.right;
					IntUnsafeNativeMethods.ExtTextOut(new HandleRef(null, dc), 0, 0, 2, ref rect, null, 0, null);
					rect.bottom = rect2.bottom;
					rect.right = rect2.left + 1;
					IntUnsafeNativeMethods.ExtTextOut(new HandleRef(null, dc), 0, 0, 2, ref rect, null, 0, null);
					SafeNativeMethods.SetBkColor(new HandleRef(null, dc), ColorTranslator.ToWin32(SystemColors.ControlDark));
					rect.left = rect2.left;
					rect.right = rect2.right;
					rect.top = rect2.bottom - 1;
					rect.bottom = rect2.bottom;
					IntUnsafeNativeMethods.ExtTextOut(new HandleRef(null, dc), 0, 0, 2, ref rect, null, 0, null);
					rect.left = rect2.right - 1;
					rect.top = rect2.top;
					IntUnsafeNativeMethods.ExtTextOut(new HandleRef(null, dc), 0, 0, 2, ref rect, null, 0, null);
					SafeNativeMethods.SetBkColor(new HandleRef(null, dc), clr);
				}
				if (intPtr != IntPtr.Zero)
				{
					SafeNativeMethods.SelectObject(new HandleRef(null, dc), new HandleRef(null, intPtr));
				}
			}

			// Token: 0x06006F65 RID: 28517 RVA: 0x00198BEC File Offset: 0x00196DEC
			protected override void OnHandleCreated(EventArgs e)
			{
				base.OnHandleCreated(e);
				int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4380, 0, 0);
				num += 6;
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 4379, num, 0);
				if (this.hbrushDither == IntPtr.Zero)
				{
					this.CreateDitherBrush();
				}
			}

			// Token: 0x06006F66 RID: 28518 RVA: 0x00198C54 File Offset: 0x00196E54
			private void OnCustomDraw(ref Message m)
			{
				NativeMethods.NMTVCUSTOMDRAW nmtvcustomdraw = (NativeMethods.NMTVCUSTOMDRAW)m.GetLParam(typeof(NativeMethods.NMTVCUSTOMDRAW));
				int dwDrawStage = nmtvcustomdraw.nmcd.dwDrawStage;
				if (dwDrawStage == 1)
				{
					m.Result = (IntPtr)48;
					return;
				}
				if (dwDrawStage == 2)
				{
					m.Result = (IntPtr)4;
					return;
				}
				if (dwDrawStage != 65537)
				{
					m.Result = (IntPtr)0;
					return;
				}
				TreeNode treeNode = TreeNode.FromHandle(this, nmtvcustomdraw.nmcd.dwItemSpec);
				if (treeNode != null)
				{
					int num = 0;
					int uItemState = nmtvcustomdraw.nmcd.uItemState;
					if ((uItemState & 64) != 0 || (uItemState & 16) != 0)
					{
						num |= 2;
					}
					if ((uItemState & 1) != 0)
					{
						num |= 1;
					}
					this.DrawTreeItem(treeNode.Text, treeNode.ImageIndex, nmtvcustomdraw.nmcd.hdc, nmtvcustomdraw.nmcd.rc, num, ColorTranslator.ToWin32(SystemColors.Control), ColorTranslator.ToWin32(SystemColors.ControlText));
				}
				m.Result = (IntPtr)4;
			}

			// Token: 0x06006F67 RID: 28519 RVA: 0x00198D4C File Offset: 0x00196F4C
			protected override void OnHandleDestroyed(EventArgs e)
			{
				base.OnHandleDestroyed(e);
				if (!base.RecreatingHandle && this.hbrushDither != IntPtr.Zero)
				{
					SafeNativeMethods.DeleteObject(new HandleRef(this, this.hbrushDither));
					this.hbrushDither = IntPtr.Zero;
				}
			}

			// Token: 0x06006F68 RID: 28520 RVA: 0x00198D8C File Offset: 0x00196F8C
			private void FillRectDither(IntPtr dc, NativeMethods.RECT rc)
			{
				IntPtr value = SafeNativeMethods.SelectObject(new HandleRef(null, dc), new HandleRef(this, this.hbrushDither));
				if (value != IntPtr.Zero)
				{
					int crColor = SafeNativeMethods.SetTextColor(new HandleRef(null, dc), ColorTranslator.ToWin32(SystemColors.ControlLightLight));
					int clr = SafeNativeMethods.SetBkColor(new HandleRef(null, dc), ColorTranslator.ToWin32(SystemColors.Control));
					SafeNativeMethods.PatBlt(new HandleRef(null, dc), rc.left, rc.top, rc.right - rc.left, rc.bottom - rc.top, 15728673);
					SafeNativeMethods.SetTextColor(new HandleRef(null, dc), crColor);
					SafeNativeMethods.SetBkColor(new HandleRef(null, dc), clr);
				}
			}

			// Token: 0x06006F69 RID: 28521 RVA: 0x00198E44 File Offset: 0x00197044
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 8270)
				{
					NativeMethods.NMHDR nmhdr = (NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR));
					if (nmhdr.code == -12)
					{
						this.OnCustomDraw(ref m);
						return;
					}
				}
				base.WndProc(ref m);
			}

			// Token: 0x040042BF RID: 17087
			private const int PADDING_VERT = 3;

			// Token: 0x040042C0 RID: 17088
			private const int PADDING_HORZ = 4;

			// Token: 0x040042C1 RID: 17089
			private const int SIZE_ICON_X = 16;

			// Token: 0x040042C2 RID: 17090
			private const int SIZE_ICON_Y = 16;

			// Token: 0x040042C3 RID: 17091
			private const int STATE_NORMAL = 0;

			// Token: 0x040042C4 RID: 17092
			private const int STATE_SELECTED = 1;

			// Token: 0x040042C5 RID: 17093
			private const int STATE_HOT = 2;

			// Token: 0x040042C6 RID: 17094
			private IntPtr hbrushDither;
		}
	}
}
