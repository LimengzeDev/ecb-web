using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000309 RID: 777
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("BorderStyle")]
	[DefaultEvent("Paint")]
	[Docking(DockingBehavior.Ask)]
	[Designer("System.Windows.Forms.Design.PanelDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionPanel")]
	public class Panel : ScrollableControl
	{
		// Token: 0x06002F0A RID: 12042 RVA: 0x000DA0C9 File Offset: 0x000D82C9
		public Panel()
		{
			base.SetState2(2048, true);
			this.TabStop = false;
			base.SetStyle(ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint, false);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x06002F0C RID: 12044 RVA: 0x000B0E1E File Offset: 0x000AF01E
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

		// Token: 0x1400022F RID: 559
		// (add) Token: 0x06002F0D RID: 12045 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06002F0E RID: 12046 RVA: 0x0001BB17 File Offset: 0x00019D17
		[SRCategory("CatPropertyChanged")]
		[SRDescription("ControlOnAutoSizeChangedDescr")]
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

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x0001B5D5 File Offset: 0x000197D5
		// (set) Token: 0x06002F10 RID: 12048 RVA: 0x000DA0FC File Offset: 0x000D82FC
		[SRDescription("ControlAutoSizeModeDescr")]
		[SRCategory("CatLayout")]
		[Browsable(true)]
		[DefaultValue(AutoSizeMode.GrowOnly)]
		[Localizable(true)]
		public virtual AutoSizeMode AutoSizeMode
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

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002F11 RID: 12049 RVA: 0x000DA17D File Offset: 0x000D837D
		// (set) Token: 0x06002F12 RID: 12050 RVA: 0x000DA185 File Offset: 0x000D8385
		[SRCategory("CatAppearance")]
		[DefaultValue(BorderStyle.None)]
		[DispId(-504)]
		[SRDescription("PanelBorderStyleDescr")]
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

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002F13 RID: 12051 RVA: 0x000DA1C4 File Offset: 0x000D83C4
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

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002F14 RID: 12052 RVA: 0x000B0F14 File Offset: 0x000AF114
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, 100);
			}
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x000DA244 File Offset: 0x000D8444
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			Size sz = this.SizeFromClientSize(Size.Empty);
			Size sz2 = sz + base.Padding.Size;
			return this.LayoutEngine.GetPreferredSize(this, proposedSize - sz2) + sz2;
		}

		// Token: 0x14000230 RID: 560
		// (add) Token: 0x06002F16 RID: 12054 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x06002F17 RID: 12055 RVA: 0x000B10E5 File Offset: 0x000AF2E5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyUp
		{
			add
			{
				base.KeyUp += value;
			}
			remove
			{
				base.KeyUp -= value;
			}
		}

		// Token: 0x14000231 RID: 561
		// (add) Token: 0x06002F18 RID: 12056 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x06002F19 RID: 12057 RVA: 0x000B10F7 File Offset: 0x000AF2F7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyDown
		{
			add
			{
				base.KeyDown += value;
			}
			remove
			{
				base.KeyDown -= value;
			}
		}

		// Token: 0x14000232 RID: 562
		// (add) Token: 0x06002F1A RID: 12058 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06002F1B RID: 12059 RVA: 0x000B1109 File Offset: 0x000AF309
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyPressEventHandler KeyPress
		{
			add
			{
				base.KeyPress += value;
			}
			remove
			{
				base.KeyPress -= value;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002F1C RID: 12060 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06002F1D RID: 12061 RVA: 0x000AA36D File Offset: 0x000A856D
		[DefaultValue(false)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002F1E RID: 12062 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06002F1F RID: 12063 RVA: 0x0001C08D File Offset: 0x0001A28D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Bindable(false)]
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

		// Token: 0x14000233 RID: 563
		// (add) Token: 0x06002F20 RID: 12064 RVA: 0x0003E685 File Offset: 0x0003C885
		// (remove) Token: 0x06002F21 RID: 12065 RVA: 0x0003E68E File Offset: 0x0003C88E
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

		// Token: 0x06002F22 RID: 12066 RVA: 0x000DA28B File Offset: 0x000D848B
		protected override void OnResize(EventArgs eventargs)
		{
			if (base.DesignMode && this.borderStyle == BorderStyle.None)
			{
				base.Invalidate();
			}
			base.OnResize(eventargs);
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x000DA2AC File Offset: 0x000D84AC
		internal override void PrintToMetaFileRecursive(HandleRef hDC, IntPtr lParam, Rectangle bounds)
		{
			base.PrintToMetaFileRecursive(hDC, lParam, bounds);
			using (new WindowsFormsUtils.DCMapping(hDC, bounds))
			{
				using (Graphics graphics = Graphics.FromHdcInternal(hDC.Handle))
				{
					ControlPaint.PrintBorder(graphics, new Rectangle(Point.Empty, base.Size), this.BorderStyle, Border3DStyle.Sunken);
				}
			}
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x000DA32C File Offset: 0x000D852C
		private static string StringFromBorderStyle(BorderStyle value)
		{
			Type typeFromHandle = typeof(BorderStyle);
			if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
			{
				return "[Invalid BorderStyle]";
			}
			return typeFromHandle.ToString() + "." + value.ToString();
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x000DA378 File Offset: 0x000D8578
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", BorderStyle: " + Panel.StringFromBorderStyle(this.borderStyle);
		}

		// Token: 0x04001D59 RID: 7513
		private BorderStyle borderStyle;
	}
}
