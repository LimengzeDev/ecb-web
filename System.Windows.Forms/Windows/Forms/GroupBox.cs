using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms.Internal;
using System.Windows.Forms.Layout;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200025C RID: 604
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultEvent("Enter")]
	[DefaultProperty("Text")]
	[Designer("System.Windows.Forms.Design.GroupBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionGroupBox")]
	public class GroupBox : Control
	{
		// Token: 0x06002460 RID: 9312 RVA: 0x000B0DB4 File Offset: 0x000AEFB4
		public GroupBox()
		{
			base.SetState2(2048, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, this.OwnerDraw);
			base.SetStyle(ControlStyles.Selectable, false);
			this.TabStop = false;
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x000B0E15 File Offset: 0x000AF015
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				base.AllowDrop = value;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x0001BAF3 File Offset: 0x00019CF3
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x000B0E1E File Offset: 0x000AF01E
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

		// Token: 0x1400019C RID: 412
		// (add) Token: 0x06002465 RID: 9317 RVA: 0x0001BB0E File Offset: 0x00019D0E
		// (remove) Token: 0x06002466 RID: 9318 RVA: 0x0001BB17 File Offset: 0x00019D17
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

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x0001B5D5 File Offset: 0x000197D5
		// (set) Token: 0x06002468 RID: 9320 RVA: 0x000B0E28 File Offset: 0x000AF028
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

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x000B0EAC File Offset: 0x000AF0AC
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				if (!this.OwnerDraw)
				{
					createParams.ClassName = "BUTTON";
					createParams.Style |= 7;
				}
				else
				{
					createParams.ClassName = null;
					createParams.Style &= -8;
				}
				createParams.ExStyle |= 65536;
				return createParams;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x000B0F0C File Offset: 0x000AF10C
		protected override Padding DefaultPadding
		{
			get
			{
				return new Padding(3);
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000B0F14 File Offset: 0x000AF114
		protected override Size DefaultSize
		{
			get
			{
				return new Size(200, 100);
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x000B0F24 File Offset: 0x000AF124
		public override Rectangle DisplayRectangle
		{
			get
			{
				Size clientSize = base.ClientSize;
				if (this.fontHeight == -1)
				{
					this.fontHeight = this.Font.Height;
					this.cachedFont = this.Font;
				}
				else if (this.cachedFont != this.Font)
				{
					this.fontHeight = this.Font.Height;
					this.cachedFont = this.Font;
				}
				Padding padding = base.Padding;
				return new Rectangle(padding.Left, this.fontHeight + padding.Top, Math.Max(clientSize.Width - padding.Horizontal, 0), Math.Max(clientSize.Height - this.fontHeight - padding.Vertical, 0));
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x000B0FDD File Offset: 0x000AF1DD
		// (set) Token: 0x0600246E RID: 9326 RVA: 0x000B0FE8 File Offset: 0x000AF1E8
		[SRCategory("CatAppearance")]
		[DefaultValue(FlatStyle.Standard)]
		[SRDescription("ButtonFlatStyleDescr")]
		public FlatStyle FlatStyle
		{
			get
			{
				return this.flatStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(FlatStyle));
				}
				if (this.flatStyle != value)
				{
					bool ownerDraw = this.OwnerDraw;
					this.flatStyle = value;
					bool flag = this.OwnerDraw != ownerDraw;
					base.SetStyle(ControlStyles.ContainerControl, true);
					base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.UserMouse | ControlStyles.SupportsTransparentBackColor, this.OwnerDraw);
					if (flag)
					{
						base.RecreateHandle();
						return;
					}
					this.Refresh();
				}
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x000B1068 File Offset: 0x000AF268
		private bool OwnerDraw
		{
			get
			{
				return this.FlatStyle != FlatStyle.System;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x000AA365 File Offset: 0x000A8565
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x000AA36D File Offset: 0x000A856D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x1400019D RID: 413
		// (add) Token: 0x06002472 RID: 9330 RVA: 0x000AA376 File Offset: 0x000A8576
		// (remove) Token: 0x06002473 RID: 9331 RVA: 0x000AA37F File Offset: 0x000A857F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event EventHandler TabStopChanged
		{
			add
			{
				base.TabStopChanged += value;
			}
			remove
			{
				base.TabStopChanged -= value;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x0001C085 File Offset: 0x0001A285
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x000B1078 File Offset: 0x000AF278
		[Localizable(true)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				bool visible = base.Visible;
				try
				{
					if (visible && base.IsHandleCreated)
					{
						base.SendMessage(11, 0, 0);
					}
					base.Text = value;
				}
				finally
				{
					if (visible && base.IsHandleCreated)
					{
						base.SendMessage(11, 1, 0);
					}
				}
				base.Invalidate(true);
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x0001C8AB File Offset: 0x0001AAAB
		// (set) Token: 0x06002477 RID: 9335 RVA: 0x0001C8B3 File Offset: 0x0001AAB3
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("UseCompatibleTextRenderingDescr")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				return base.UseCompatibleTextRenderingInt;
			}
			set
			{
				base.UseCompatibleTextRenderingInt = value;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool SupportsUseCompatibleTextRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1400019E RID: 414
		// (add) Token: 0x06002479 RID: 9337 RVA: 0x000A2DC2 File Offset: 0x000A0FC2
		// (remove) Token: 0x0600247A RID: 9338 RVA: 0x000A2DCB File Offset: 0x000A0FCB
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event EventHandler Click
		{
			add
			{
				base.Click += value;
			}
			remove
			{
				base.Click -= value;
			}
		}

		// Token: 0x1400019F RID: 415
		// (add) Token: 0x0600247B RID: 9339 RVA: 0x000A3239 File Offset: 0x000A1439
		// (remove) Token: 0x0600247C RID: 9340 RVA: 0x000A3242 File Offset: 0x000A1442
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				base.MouseClick += value;
			}
			remove
			{
				base.MouseClick -= value;
			}
		}

		// Token: 0x140001A0 RID: 416
		// (add) Token: 0x0600247D RID: 9341 RVA: 0x0001B7DB File Offset: 0x000199DB
		// (remove) Token: 0x0600247E RID: 9342 RVA: 0x0001B7E4 File Offset: 0x000199E4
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

		// Token: 0x140001A1 RID: 417
		// (add) Token: 0x0600247F RID: 9343 RVA: 0x0001B7ED File Offset: 0x000199ED
		// (remove) Token: 0x06002480 RID: 9344 RVA: 0x0001B7F6 File Offset: 0x000199F6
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

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06002481 RID: 9345 RVA: 0x000B10DC File Offset: 0x000AF2DC
		// (remove) Token: 0x06002482 RID: 9346 RVA: 0x000B10E5 File Offset: 0x000AF2E5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x140001A3 RID: 419
		// (add) Token: 0x06002483 RID: 9347 RVA: 0x000B10EE File Offset: 0x000AF2EE
		// (remove) Token: 0x06002484 RID: 9348 RVA: 0x000B10F7 File Offset: 0x000AF2F7
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x140001A4 RID: 420
		// (add) Token: 0x06002485 RID: 9349 RVA: 0x000B1100 File Offset: 0x000AF300
		// (remove) Token: 0x06002486 RID: 9350 RVA: 0x000B1109 File Offset: 0x000AF309
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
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

		// Token: 0x140001A5 RID: 421
		// (add) Token: 0x06002487 RID: 9351 RVA: 0x000B1112 File Offset: 0x000AF312
		// (remove) Token: 0x06002488 RID: 9352 RVA: 0x000B111B File Offset: 0x000AF31B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event MouseEventHandler MouseDown
		{
			add
			{
				base.MouseDown += value;
			}
			remove
			{
				base.MouseDown -= value;
			}
		}

		// Token: 0x140001A6 RID: 422
		// (add) Token: 0x06002489 RID: 9353 RVA: 0x000B1124 File Offset: 0x000AF324
		// (remove) Token: 0x0600248A RID: 9354 RVA: 0x000B112D File Offset: 0x000AF32D
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event MouseEventHandler MouseUp
		{
			add
			{
				base.MouseUp += value;
			}
			remove
			{
				base.MouseUp -= value;
			}
		}

		// Token: 0x140001A7 RID: 423
		// (add) Token: 0x0600248B RID: 9355 RVA: 0x000B1136 File Offset: 0x000AF336
		// (remove) Token: 0x0600248C RID: 9356 RVA: 0x000B113F File Offset: 0x000AF33F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event MouseEventHandler MouseMove
		{
			add
			{
				base.MouseMove += value;
			}
			remove
			{
				base.MouseMove -= value;
			}
		}

		// Token: 0x140001A8 RID: 424
		// (add) Token: 0x0600248D RID: 9357 RVA: 0x000B1148 File Offset: 0x000AF348
		// (remove) Token: 0x0600248E RID: 9358 RVA: 0x000B1151 File Offset: 0x000AF351
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event EventHandler MouseEnter
		{
			add
			{
				base.MouseEnter += value;
			}
			remove
			{
				base.MouseEnter -= value;
			}
		}

		// Token: 0x140001A9 RID: 425
		// (add) Token: 0x0600248F RID: 9359 RVA: 0x000B115A File Offset: 0x000AF35A
		// (remove) Token: 0x06002490 RID: 9360 RVA: 0x000B1163 File Offset: 0x000AF363
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new event EventHandler MouseLeave
		{
			add
			{
				base.MouseLeave += value;
			}
			remove
			{
				base.MouseLeave -= value;
			}
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000B116C File Offset: 0x000AF36C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (Application.RenderWithVisualStyles && base.Width >= 10 && base.Height >= 10)
			{
				GroupBoxState state = base.Enabled ? GroupBoxState.Normal : GroupBoxState.Disabled;
				TextFormatFlags textFormatFlags = TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.PreserveGraphicsTranslateTransform;
				if (!this.ShowKeyboardCues)
				{
					textFormatFlags |= TextFormatFlags.HidePrefix;
				}
				if (this.RightToLeft == RightToLeft.Yes)
				{
					textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
				}
				if (this.ShouldSerializeForeColor() || !base.Enabled)
				{
					Color textColor = base.Enabled ? this.ForeColor : TextRenderer.DisabledTextColor(this.BackColor);
					GroupBoxRenderer.DrawGroupBox(e.Graphics, new Rectangle(0, 0, base.Width, base.Height), this.Text, this.Font, textColor, textFormatFlags, state);
				}
				else
				{
					GroupBoxRenderer.DrawGroupBox(e.Graphics, new Rectangle(0, 0, base.Width, base.Height), this.Text, this.Font, textFormatFlags, state);
				}
			}
			else
			{
				this.DrawGroupBox(e);
			}
			base.OnPaint(e);
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x000B1268 File Offset: 0x000AF468
		private void DrawGroupBox(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle clientRectangle = base.ClientRectangle;
			int num = 8;
			Color disabledColor = base.DisabledColor;
			Pen pen = new Pen(ControlPaint.Light(disabledColor, 1f));
			Pen pen2 = new Pen(ControlPaint.Dark(disabledColor, 0f));
			clientRectangle.X += num;
			clientRectangle.Width -= 2 * num;
			try
			{
				Size size;
				if (this.UseCompatibleTextRendering)
				{
					using (Brush brush = new SolidBrush(this.ForeColor))
					{
						using (StringFormat stringFormat = new StringFormat())
						{
							stringFormat.HotkeyPrefix = (this.ShowKeyboardCues ? HotkeyPrefix.Show : HotkeyPrefix.Hide);
							if (this.RightToLeft == RightToLeft.Yes)
							{
								stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
							}
							size = Size.Ceiling(graphics.MeasureString(this.Text, this.Font, clientRectangle.Width, stringFormat));
							if (base.Enabled)
							{
								graphics.DrawString(this.Text, this.Font, brush, clientRectangle, stringFormat);
								goto IL_1E6;
							}
							ControlPaint.DrawStringDisabled(graphics, this.Text, this.Font, disabledColor, clientRectangle, stringFormat);
							goto IL_1E6;
						}
					}
				}
				using (WindowsGraphics windowsGraphics = WindowsGraphics.FromGraphics(graphics))
				{
					IntTextFormatFlags intTextFormatFlags = IntTextFormatFlags.TextBoxControl | IntTextFormatFlags.WordBreak;
					if (!this.ShowKeyboardCues)
					{
						intTextFormatFlags |= IntTextFormatFlags.HidePrefix;
					}
					if (this.RightToLeft == RightToLeft.Yes)
					{
						intTextFormatFlags |= IntTextFormatFlags.RightToLeft;
						intTextFormatFlags |= IntTextFormatFlags.Right;
					}
					using (WindowsFont windowsFont = WindowsGraphicsCacheManager.GetWindowsFont(this.Font))
					{
						size = windowsGraphics.MeasureText(this.Text, windowsFont, new Size(clientRectangle.Width, int.MaxValue), intTextFormatFlags);
						if (base.Enabled)
						{
							windowsGraphics.DrawText(this.Text, windowsFont, clientRectangle, this.ForeColor, intTextFormatFlags);
						}
						else
						{
							ControlPaint.DrawStringDisabled(windowsGraphics, this.Text, this.Font, disabledColor, clientRectangle, (TextFormatFlags)intTextFormatFlags);
						}
					}
				}
				IL_1E6:
				int num2 = num;
				if (this.RightToLeft == RightToLeft.Yes)
				{
					num2 += clientRectangle.Width - size.Width;
				}
				int x = Math.Min(num2 + size.Width, base.Width - 6);
				int num3 = base.FontHeight / 2;
				if (SystemInformation.HighContrast && AccessibilityImprovements.Level1)
				{
					Color color;
					if (base.Enabled)
					{
						color = this.ForeColor;
					}
					else
					{
						color = SystemColors.GrayText;
					}
					bool flag = !color.IsSystemColor;
					Pen pen3 = null;
					try
					{
						if (flag)
						{
							pen3 = new Pen(color);
						}
						else
						{
							pen3 = SystemPens.FromSystemColor(color);
						}
						graphics.DrawLine(pen3, 0, num3, 0, base.Height);
						graphics.DrawLine(pen3, 0, base.Height - 1, base.Width, base.Height - 1);
						graphics.DrawLine(pen3, 0, num3, num2, num3);
						graphics.DrawLine(pen3, x, num3, base.Width - 1, num3);
						graphics.DrawLine(pen3, base.Width - 1, num3, base.Width - 1, base.Height - 1);
						return;
					}
					finally
					{
						if (flag && pen3 != null)
						{
							pen3.Dispose();
						}
					}
				}
				graphics.DrawLine(pen, 1, num3, 1, base.Height - 1);
				graphics.DrawLine(pen2, 0, num3, 0, base.Height - 2);
				graphics.DrawLine(pen, 0, base.Height - 1, base.Width, base.Height - 1);
				graphics.DrawLine(pen2, 0, base.Height - 2, base.Width - 1, base.Height - 2);
				graphics.DrawLine(pen2, 0, num3 - 1, num2, num3 - 1);
				graphics.DrawLine(pen, 1, num3, num2, num3);
				graphics.DrawLine(pen2, x, num3 - 1, base.Width - 2, num3 - 1);
				graphics.DrawLine(pen, x, num3, base.Width - 1, num3);
				graphics.DrawLine(pen, base.Width - 1, num3 - 1, base.Width - 1, base.Height - 1);
				graphics.DrawLine(pen2, base.Width - 2, num3, base.Width - 2, base.Height - 2);
			}
			finally
			{
				pen.Dispose();
				pen2.Dispose();
			}
		}

		// Token: 0x06002493 RID: 9363 RVA: 0x000B1724 File Offset: 0x000AF924
		internal override Size GetPreferredSizeCore(Size proposedSize)
		{
			Size sz = this.SizeFromClientSize(Size.Empty);
			Size sz2 = sz + new Size(0, this.fontHeight) + base.Padding.Size;
			Size preferredSize = this.LayoutEngine.GetPreferredSize(this, proposedSize - sz2);
			return preferredSize + sz2;
		}

		// Token: 0x06002494 RID: 9364 RVA: 0x000B177E File Offset: 0x000AF97E
		protected override void OnFontChanged(EventArgs e)
		{
			this.fontHeight = -1;
			this.cachedFont = null;
			base.Invalidate();
			base.OnFontChanged(e);
		}

		// Token: 0x06002495 RID: 9365 RVA: 0x000B179C File Offset: 0x000AF99C
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (Control.IsMnemonic(charCode, this.Text) && this.CanProcessMnemonic())
			{
				IntSecurity.ModifyFocus.Assert();
				try
				{
					base.SelectNextControl(null, true, true, true, false);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x000B17F0 File Offset: 0x000AF9F0
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			if (factor.Width != 1f && factor.Height != 1f)
			{
				this.fontHeight = -1;
				this.cachedFont = null;
			}
			base.ScaleControl(factor, specified);
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x00020CFB File Offset: 0x0001EEFB
		internal override bool SupportsUiaProviders
		{
			get
			{
				return AccessibilityImprovements.Level3 && !base.DesignMode;
			}
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x000B1824 File Offset: 0x000AFA24
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Text: " + this.Text;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x000B184C File Offset: 0x000AFA4C
		private void WmEraseBkgnd(ref Message m)
		{
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			SafeNativeMethods.GetClientRect(new HandleRef(this, base.Handle), ref rect);
			using (Graphics graphics = Graphics.FromHdcInternal(m.WParam))
			{
				using (Brush brush = new SolidBrush(this.BackColor))
				{
					graphics.FillRectangle(brush, rect.left, rect.top, rect.right - rect.left, rect.bottom - rect.top);
				}
			}
			m.Result = (IntPtr)1;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x000B18F8 File Offset: 0x000AFAF8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			if (this.OwnerDraw)
			{
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			if (msg != 20)
			{
				if (msg != 61)
				{
					if (msg == 792)
					{
						goto IL_29;
					}
					base.WndProc(ref m);
				}
				else
				{
					base.WndProc(ref m);
					if ((int)((long)m.LParam) == -12)
					{
						m.Result = IntPtr.Zero;
						return;
					}
				}
				return;
			}
			IL_29:
			this.WmEraseBkgnd(ref m);
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x000B1960 File Offset: 0x000AFB60
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new GroupBox.GroupBoxAccessibleObject(this);
		}

		// Token: 0x04000FA6 RID: 4006
		private int fontHeight = -1;

		// Token: 0x04000FA7 RID: 4007
		private Font cachedFont;

		// Token: 0x04000FA8 RID: 4008
		private FlatStyle flatStyle = FlatStyle.Standard;

		// Token: 0x020005E7 RID: 1511
		[ComVisible(true)]
		internal class GroupBoxAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005B03 RID: 23299 RVA: 0x000937C2 File Offset: 0x000919C2
			internal GroupBoxAccessibleObject(GroupBox owner) : base(owner)
			{
			}

			// Token: 0x170015EC RID: 5612
			// (get) Token: 0x06005B04 RID: 23300 RVA: 0x0017E3B4 File Offset: 0x0017C5B4
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					return AccessibleRole.Grouping;
				}
			}

			// Token: 0x06005B05 RID: 23301 RVA: 0x000937CB File Offset: 0x000919CB
			internal override bool IsIAccessibleExSupported()
			{
				return AccessibilityImprovements.Level3 || base.IsIAccessibleExSupported();
			}

			// Token: 0x06005B06 RID: 23302 RVA: 0x0017E3D5 File Offset: 0x0017C5D5
			internal override bool IsPatternSupported(int patternId)
			{
				return (AccessibilityImprovements.Level3 && patternId == 10018) || base.IsPatternSupported(patternId);
			}

			// Token: 0x06005B07 RID: 23303 RVA: 0x0017E3F0 File Offset: 0x0017C5F0
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID != 30003)
				{
					if (propertyID != 30005)
					{
						if (propertyID == 30009)
						{
							return true;
						}
					}
					else if (AccessibilityImprovements.Level3)
					{
						return this.Name;
					}
					return base.GetPropertyValue(propertyID);
				}
				return 50026;
			}
		}
	}
}
