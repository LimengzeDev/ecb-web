using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x0200041E RID: 1054
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.UserControlDocumentDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[Designer("System.Windows.Forms.Design.ControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DesignerCategory("UserControl")]
	[DefaultEvent("Load")]
	public class UserControl : ContainerControl
	{
		// Token: 0x06004947 RID: 18759 RVA: 0x00132519 File Offset: 0x00130719
		public UserControl()
		{
			base.SetScrollState(1, false);
			base.SetState(2, true);
			base.SetState(524288, false);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
		}

		// Token: 0x17001202 RID: 4610
		// (get) Token: 0x06004948 RID: 18760 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x06004949 RID: 18761 RVA: 0x000B0E1E File Offset: 0x000AF01E
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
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

		// Token: 0x140003B3 RID: 947
		// (add) Token: 0x0600494A RID: 18762 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x0600494B RID: 18763 RVA: 0x0001BB17 File Offset: 0x00019D17
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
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

		// Token: 0x17001203 RID: 4611
		// (get) Token: 0x0600494C RID: 18764 RVA: 0x0001B5D5 File Offset: 0x000197D5
		// (set) Token: 0x0600494D RID: 18765 RVA: 0x0013254C File Offset: 0x0013074C
		[SRDescription("ControlAutoSizeModeDescr")]
		[SRCategory("CatLayout")]
		[Browsable(true)]
		[DefaultValue(AutoSizeMode.GrowOnly)]
		[Localizable(true)]
		public AutoSizeMode AutoSizeMode
		{
			get
			{
				return base.GetAutoSizeMode();
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 1))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutoSizeMode));
				}
				if (base.GetAutoSizeMode() != value)
				{
					base.SetAutoSizeMode(value);
					Control control = (base.DesignMode || this.ParentInternal == null) ? this : this.ParentInternal;
					if (control != null)
					{
						if (control.LayoutEngine == DefaultLayout.Instance)
						{
							control.LayoutEngine.InitLayout(this, BoundsSpecified.Size);
						}
						LayoutTransaction.DoLayout(control, this, PropertyNames.AutoSize);
					}
				}
			}
		}

		// Token: 0x17001204 RID: 4612
		// (get) Token: 0x0600494E RID: 18766 RVA: 0x000A8B2F File Offset: 0x000A6D2F
		// (set) Token: 0x0600494F RID: 18767 RVA: 0x000A8B37 File Offset: 0x000A6D37
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public override AutoValidate AutoValidate
		{
			get
			{
				return base.AutoValidate;
			}
			set
			{
				base.AutoValidate = value;
			}
		}

		// Token: 0x140003B4 RID: 948
		// (add) Token: 0x06004950 RID: 18768 RVA: 0x000A8B40 File Offset: 0x000A6D40
		// (remove) Token: 0x06004951 RID: 18769 RVA: 0x000A8B49 File Offset: 0x000A6D49
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public new event EventHandler AutoValidateChanged
		{
			add
			{
				base.AutoValidateChanged += value;
			}
			remove
			{
				base.AutoValidateChanged -= value;
			}
		}

		// Token: 0x17001205 RID: 4613
		// (get) Token: 0x06004952 RID: 18770 RVA: 0x001325D3 File Offset: 0x001307D3
		// (set) Token: 0x06004953 RID: 18771 RVA: 0x001325DB File Offset: 0x001307DB
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.None)]
		[SRDescription("UserControlBorderStyleDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (this.borderStyle != value)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(BorderStyle));
					}
					this.borderStyle = value;
					base.UpdateStyles();
				}
			}
		}

		// Token: 0x17001206 RID: 4614
		// (get) Token: 0x06004954 RID: 18772 RVA: 0x0013261C File Offset: 0x0013081C
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 65536;
				createParams.ExStyle &= -513;
				createParams.Style &= -8388609;
				BorderStyle borderStyle = this.borderStyle;
				if (borderStyle != BorderStyle.FixedSingle)
				{
					if (borderStyle == BorderStyle.Fixed3D)
					{
						createParams.ExStyle |= 512;
					}
				}
				else
				{
					createParams.Style |= 8388608;
				}
				return createParams;
			}
		}

		// Token: 0x17001207 RID: 4615
		// (get) Token: 0x06004955 RID: 18773 RVA: 0x0013269C File Offset: 0x0013089C
		protected override Size DefaultSize
		{
			get
			{
				return new Size(150, 150);
			}
		}

		// Token: 0x140003B5 RID: 949
		// (add) Token: 0x06004956 RID: 18774 RVA: 0x001326AD File Offset: 0x001308AD
		// (remove) Token: 0x06004957 RID: 18775 RVA: 0x001326C0 File Offset: 0x001308C0
		[SRCategory("CatBehavior")]
		[SRDescription("UserControlOnLoadDescr")]
		public event EventHandler Load
		{
			add
			{
				base.Events.AddHandler(UserControl.EVENT_LOAD, value);
			}
			remove
			{
				base.Events.RemoveHandler(UserControl.EVENT_LOAD, value);
			}
		}

		// Token: 0x17001208 RID: 4616
		// (get) Token: 0x06004958 RID: 18776 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06004959 RID: 18777 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x140003B6 RID: 950
		// (add) Token: 0x0600495A RID: 18778 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x0600495B RID: 18779 RVA: 0x0003E68E File Offset: 0x0003C88E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				base.TextChanged += value;
			}
			remove
			{
				base.TextChanged -= value;
			}
		}

		// Token: 0x0600495C RID: 18780 RVA: 0x000AF1A3 File Offset: 0x000AD3A3
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public override bool ValidateChildren()
		{
			return base.ValidateChildren();
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x000AF1AB File Offset: 0x000AD3AB
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public override bool ValidateChildren(ValidationConstraints validationConstraints)
		{
			return base.ValidateChildren(validationConstraints);
		}

		// Token: 0x0600495E RID: 18782 RVA: 0x001326D4 File Offset: 0x001308D4
		private bool FocusInside()
		{
			if (!base.IsHandleCreated)
			{
				return false;
			}
			IntPtr focus = UnsafeNativeMethods.GetFocus();
			if (focus == IntPtr.Zero)
			{
				return false;
			}
			IntPtr handle = base.Handle;
			return handle == focus || SafeNativeMethods.IsChild(new HandleRef(this, handle), new HandleRef(null, focus));
		}

		// Token: 0x0600495F RID: 18783 RVA: 0x00132728 File Offset: 0x00130928
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			this.OnLoad(EventArgs.Empty);
		}

		// Token: 0x06004960 RID: 18784 RVA: 0x0013273C File Offset: 0x0013093C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void OnLoad(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[UserControl.EVENT_LOAD];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06004961 RID: 18785 RVA: 0x0013276A File Offset: 0x0013096A
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			if (this.BackgroundImage != null)
			{
				base.Invalidate();
			}
		}

		// Token: 0x06004962 RID: 18786 RVA: 0x00132781 File Offset: 0x00130981
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.FocusInside())
			{
				this.FocusInternal();
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06004963 RID: 18787 RVA: 0x0013279C File Offset: 0x0013099C
		private void WmSetFocus(ref Message m)
		{
			if (!base.HostedInWin32DialogManager)
			{
				IntSecurity.ModifyFocus.Assert();
				try
				{
					if (base.ActiveControl == null)
					{
						base.SelectNextControl(null, true, true, true, false);
					}
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			if (!base.ValidationCancelled)
			{
				base.WndProc(ref m);
			}
		}

		// Token: 0x06004964 RID: 18788 RVA: 0x001327F8 File Offset: 0x001309F8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 7)
			{
				this.WmSetFocus(ref m);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x040026E1 RID: 9953
		private static readonly object EVENT_LOAD = new object();

		// Token: 0x040026E2 RID: 9954
		private BorderStyle borderStyle;
	}
}
