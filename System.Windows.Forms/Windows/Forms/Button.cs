using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.ButtonInternal;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000132 RID: 306
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionButton")]
	[Designer("System.Windows.Forms.Design.ButtonBaseDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class Button : ButtonBase, IButtonControl
	{
		// Token: 0x06000900 RID: 2304 RVA: 0x0001B5AC File Offset: 0x000197AC
		public Button()
		{
			base.SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, false);
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x0001B5D5 File Offset: 0x000197D5
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x0001B5E0 File Offset: 0x000197E0
		[SRCategory("CatLayout")]
		[Browsable(true)]
		[DefaultValue(AutoSizeMode.GrowOnly)]
		[Localizable(true)]
		[SRDescription("ControlAutoSizeModeDescr")]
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
					if (this.ParentInternal != null)
					{
						if (this.ParentInternal.LayoutEngine == DefaultLayout.Instance)
						{
							this.ParentInternal.LayoutEngine.InitLayout(this, BoundsSpecified.Size);
						}
						LayoutTransaction.DoLayout(this.ParentInternal, this, PropertyNames.AutoSize);
					}
				}
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0001B661 File Offset: 0x00019861
		internal override ButtonBaseAdapter CreateFlatAdapter()
		{
			return new ButtonFlatAdapter(this);
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0001B669 File Offset: 0x00019869
		internal override ButtonBaseAdapter CreatePopupAdapter()
		{
			return new ButtonPopupAdapter(this);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0001B671 File Offset: 0x00019871
		internal override ButtonBaseAdapter CreateStandardAdapter()
		{
			return new ButtonStandardAdapter(this);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001B67C File Offset: 0x0001987C
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			if (base.FlatStyle != FlatStyle.System)
			{
				Size preferredSizeCore = base.GetPreferredSizeCore(proposedConstraints);
				if (this.AutoSizeMode != AutoSizeMode.GrowAndShrink)
				{
					return LayoutUtils.UnionSizes(preferredSizeCore, base.Size);
				}
				return preferredSizeCore;
			}
			else
			{
				if (this.systemSize.Width == -2147483648)
				{
					Size clientSize = TextRenderer.MeasureText(this.Text, this.Font);
					clientSize = this.SizeFromClientSize(clientSize);
					clientSize.Width += 14;
					clientSize.Height += 9;
					this.systemSize = clientSize;
				}
				Size size = this.systemSize + base.Padding.Size;
				if (this.AutoSizeMode != AutoSizeMode.GrowAndShrink)
				{
					return LayoutUtils.UnionSizes(size, base.Size);
				}
				return size;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0001B734 File Offset: 0x00019934
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassName = "BUTTON";
				if (base.GetStyle(ControlStyles.UserPaint))
				{
					createParams.Style |= 11;
				}
				else
				{
					createParams.Style |= 0;
					if (base.IsDefault)
					{
						createParams.Style |= 1;
					}
				}
				return createParams;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0001B792 File Offset: 0x00019992
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0001B79A File Offset: 0x0001999A
		[SRCategory("CatBehavior")]
		[DefaultValue(DialogResult.None)]
		[SRDescription("ButtonDialogResultDescr")]
		public virtual DialogResult DialogResult
		{
			get
			{
				return this.dialogResult;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DialogResult));
				}
				this.dialogResult = value;
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0001B7C9 File Offset: 0x000199C9
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0001B7D2 File Offset: 0x000199D2
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x0600090C RID: 2316 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x0600090D RID: 2317 RVA: 0x0001B7E4 File Offset: 0x000199E4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event EventHandler DoubleClick
		{
			add
			{
				base.DoubleClick += value;
			}
			remove
			{
				base.DoubleClick -= value;
			}
		}

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x0600090E RID: 2318 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x0600090F RID: 2319 RVA: 0x0001B7F6 File Offset: 0x000199F6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event MouseEventHandler MouseDoubleClick
		{
			add
			{
				base.MouseDoubleClick += value;
			}
			remove
			{
				base.MouseDoubleClick -= value;
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0001B7FF File Offset: 0x000199FF
		public virtual void NotifyDefault(bool value)
		{
			if (base.IsDefault != value)
			{
				base.IsDefault = value;
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0001B814 File Offset: 0x00019A14
		protected override void OnClick(EventArgs e)
		{
			Form form = base.FindFormInternal();
			if (form != null)
			{
				form.DialogResult = this.dialogResult;
			}
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange, -1);
			base.AccessibilityNotifyClients(AccessibleEvents.NameChange, -1);
			base.OnClick(e);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0001B856 File Offset: 0x00019A56
		protected override void OnFontChanged(EventArgs e)
		{
			this.systemSize = new Size(int.MinValue, int.MinValue);
			base.OnFontChanged(e);
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x0001B874 File Offset: 0x00019A74
		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			if (mevent.Button == MouseButtons.Left && base.MouseIsPressed)
			{
				bool mouseIsDown = base.MouseIsDown;
				if (base.GetStyle(ControlStyles.UserPaint))
				{
					base.ResetFlagsandPaint();
				}
				if (mouseIsDown)
				{
					Point point = base.PointToScreen(new Point(mevent.X, mevent.Y));
					if (UnsafeNativeMethods.WindowFromPoint(point.X, point.Y) == base.Handle && !base.ValidationCancelled)
					{
						if (base.GetStyle(ControlStyles.UserPaint))
						{
							this.OnClick(mevent);
						}
						this.OnMouseClick(mevent);
					}
				}
			}
			base.OnMouseUp(mevent);
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0001B90D File Offset: 0x00019B0D
		protected override void OnTextChanged(EventArgs e)
		{
			this.systemSize = new Size(int.MinValue, int.MinValue);
			base.OnTextChanged(e);
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x0001B92B File Offset: 0x00019B2B
		protected override void RescaleConstantsForDpi(int deviceDpiOld, int deviceDpiNew)
		{
			base.RescaleConstantsForDpi(deviceDpiOld, deviceDpiNew);
			if (DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				this.systemSize = new Size(int.MinValue, int.MinValue);
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0001B954 File Offset: 0x00019B54
		public void PerformClick()
		{
			if (base.CanSelect)
			{
				bool flag2;
				bool flag = base.ValidateActiveControl(out flag2);
				if (!base.ValidationCancelled && (flag || flag2))
				{
					base.ResetFlagsandPaint();
					this.OnClick(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x0001B990 File Offset: 0x00019B90
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (base.UseMnemonic && this.CanProcessMnemonic() && Control.IsMnemonic(charCode, this.Text))
			{
				this.PerformClick();
				return true;
			}
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x0001B9C0 File Offset: 0x00019BC0
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Text: " + this.Text;
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 20)
			{
				if (msg == 8465)
				{
					if (NativeMethods.Util.HIWORD(m.WParam) == 0 && !base.ValidationCancelled)
					{
						this.OnClick(EventArgs.Empty);
						return;
					}
				}
				else
				{
					base.WndProc(ref m);
				}
				return;
			}
			this.DefWndProc(ref m);
		}

		// Token: 0x04000674 RID: 1652
		private DialogResult dialogResult;

		// Token: 0x04000675 RID: 1653
		private const int InvalidDimensionValue = -2147483648;

		// Token: 0x04000676 RID: 1654
		private Size systemSize = new Size(int.MinValue, int.MinValue);
	}
}
