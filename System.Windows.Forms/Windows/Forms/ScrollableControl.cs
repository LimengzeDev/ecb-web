using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000344 RID: 836
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[Designer("System.Windows.Forms.Design.ScrollableControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ScrollableControl : Control, IArrangedElement, IComponent, IDisposable
	{
		// Token: 0x0600344E RID: 13390 RVA: 0x000EFBB4 File Offset: 0x000EDDB4
		public ScrollableControl()
		{
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, false);
			this.SetScrollState(1, false);
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600344F RID: 13391 RVA: 0x000EFC1A File Offset: 0x000EDE1A
		// (set) Token: 0x06003450 RID: 13392 RVA: 0x000EFC23 File Offset: 0x000EDE23
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("FormAutoScrollDescr")]
		public virtual bool AutoScroll
		{
			get
			{
				return this.GetScrollState(1);
			}
			set
			{
				if (value)
				{
					this.UpdateFullDrag();
				}
				this.SetScrollState(1, value);
				LayoutTransaction.DoLayout(this, this, PropertyNames.AutoScroll);
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06003451 RID: 13393 RVA: 0x000EFC42 File Offset: 0x000EDE42
		// (set) Token: 0x06003452 RID: 13394 RVA: 0x000EFC4C File Offset: 0x000EDE4C
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[SRDescription("FormAutoScrollMarginDescr")]
		public Size AutoScrollMargin
		{
			get
			{
				return this.requestedScrollMargin;
			}
			set
			{
				if (value.Width < 0 || value.Height < 0)
				{
					throw new ArgumentOutOfRangeException("AutoScrollMargin", SR.GetString("InvalidArgument", new object[]
					{
						"AutoScrollMargin",
						value.ToString()
					}));
				}
				this.SetAutoScrollMargin(value.Width, value.Height);
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x06003453 RID: 13395 RVA: 0x000EFCB4 File Offset: 0x000EDEB4
		// (set) Token: 0x06003454 RID: 13396 RVA: 0x000EFCDB File Offset: 0x000EDEDB
		[SRCategory("CatLayout")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("FormAutoScrollPositionDescr")]
		public Point AutoScrollPosition
		{
			get
			{
				Rectangle displayRectInternal = this.GetDisplayRectInternal();
				return new Point(displayRectInternal.X, displayRectInternal.Y);
			}
			set
			{
				if (base.Created)
				{
					this.SetDisplayRectLocation(-value.X, -value.Y);
					this.SyncScrollbars(true);
				}
				this.scrollPosition = value;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06003455 RID: 13397 RVA: 0x000EFD09 File Offset: 0x000EDF09
		// (set) Token: 0x06003456 RID: 13398 RVA: 0x000EFD11 File Offset: 0x000EDF11
		[SRCategory("CatLayout")]
		[Localizable(true)]
		[SRDescription("FormAutoScrollMinSizeDescr")]
		public Size AutoScrollMinSize
		{
			get
			{
				return this.userAutoScrollMinSize;
			}
			set
			{
				if (value != this.userAutoScrollMinSize)
				{
					this.userAutoScrollMinSize = value;
					this.AutoScroll = true;
					base.PerformLayout();
				}
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000EFD38 File Offset: 0x000EDF38
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				if (this.HScroll || this.HorizontalScroll.Visible)
				{
					createParams.Style |= 1048576;
				}
				else
				{
					createParams.Style &= -1048577;
				}
				if (this.VScroll || this.VerticalScroll.Visible)
				{
					createParams.Style |= 2097152;
				}
				else
				{
					createParams.Style &= -2097153;
				}
				return createParams;
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x000EFDC4 File Offset: 0x000EDFC4
		public override Rectangle DisplayRectangle
		{
			get
			{
				Rectangle clientRectangle = base.ClientRectangle;
				if (!this.displayRect.IsEmpty)
				{
					clientRectangle.X = this.displayRect.X;
					clientRectangle.Y = this.displayRect.Y;
					if (this.HScroll)
					{
						clientRectangle.Width = this.displayRect.Width;
					}
					if (this.VScroll)
					{
						clientRectangle.Height = this.displayRect.Height;
					}
				}
				return LayoutUtils.DeflateRect(clientRectangle, base.Padding);
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06003459 RID: 13401 RVA: 0x000EFE4C File Offset: 0x000EE04C
		Rectangle IArrangedElement.DisplayRectangle
		{
			get
			{
				Rectangle displayRectangle = this.DisplayRectangle;
				if (this.AutoScrollMinSize.Width != 0 && this.AutoScrollMinSize.Height != 0)
				{
					displayRectangle.Width = Math.Max(displayRectangle.Width, this.AutoScrollMinSize.Width);
					displayRectangle.Height = Math.Max(displayRectangle.Height, this.AutoScrollMinSize.Height);
				}
				return displayRectangle;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600345A RID: 13402 RVA: 0x000EFEC3 File Offset: 0x000EE0C3
		// (set) Token: 0x0600345B RID: 13403 RVA: 0x000EFECC File Offset: 0x000EE0CC
		protected bool HScroll
		{
			get
			{
				return this.GetScrollState(2);
			}
			set
			{
				this.SetScrollState(2, value);
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x000EFED6 File Offset: 0x000EE0D6
		[SRCategory("CatLayout")]
		[SRDescription("ScrollableControlHorizontalScrollDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public HScrollProperties HorizontalScroll
		{
			get
			{
				if (this.horizontalScroll == null)
				{
					this.horizontalScroll = new HScrollProperties(this);
				}
				return this.horizontalScroll;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600345D RID: 13405 RVA: 0x000EFEF2 File Offset: 0x000EE0F2
		// (set) Token: 0x0600345E RID: 13406 RVA: 0x000EFEFB File Offset: 0x000EE0FB
		protected bool VScroll
		{
			get
			{
				return this.GetScrollState(4);
			}
			set
			{
				this.SetScrollState(4, value);
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600345F RID: 13407 RVA: 0x000EFF05 File Offset: 0x000EE105
		[SRCategory("CatLayout")]
		[SRDescription("ScrollableControlVerticalScrollDescr")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public VScrollProperties VerticalScroll
		{
			get
			{
				if (this.verticalScroll == null)
				{
					this.verticalScroll = new VScrollProperties(this);
				}
				return this.verticalScroll;
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06003460 RID: 13408 RVA: 0x000EFF21 File Offset: 0x000EE121
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScrollableControl.DockPaddingEdges DockPadding
		{
			get
			{
				if (this.dockPadding == null)
				{
					this.dockPadding = new ScrollableControl.DockPaddingEdges(this);
				}
				return this.dockPadding;
			}
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000EFF40 File Offset: 0x000EE140
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected virtual void AdjustFormScrollbars(bool displayScrollbars)
		{
			bool flag = false;
			Rectangle displayRectInternal = this.GetDisplayRectInternal();
			if (!displayScrollbars && (this.HScroll || this.VScroll))
			{
				flag = this.SetVisibleScrollbars(false, false);
			}
			if (!displayScrollbars)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				displayRectInternal.Width = clientRectangle.Width;
				displayRectInternal.Height = clientRectangle.Height;
			}
			else
			{
				flag |= this.ApplyScrollbarChanges(displayRectInternal);
			}
			if (flag)
			{
				LayoutTransaction.DoLayout(this, this, PropertyNames.DisplayRectangle);
			}
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000EFFB4 File Offset: 0x000EE1B4
		private bool ApplyScrollbarChanges(Rectangle display)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = clientRectangle;
			Rectangle rectangle2 = rectangle;
			if (this.HScroll)
			{
				rectangle.Height += SystemInformation.HorizontalScrollBarHeight;
			}
			else
			{
				rectangle2.Height -= SystemInformation.HorizontalScrollBarHeight;
			}
			if (this.VScroll)
			{
				rectangle.Width += SystemInformation.VerticalScrollBarWidth;
			}
			else
			{
				rectangle2.Width -= SystemInformation.VerticalScrollBarWidth;
			}
			int num = rectangle2.Width;
			int num2 = rectangle2.Height;
			if (base.Controls.Count != 0)
			{
				this.scrollMargin = this.requestedScrollMargin;
				if (this.dockPadding != null)
				{
					this.scrollMargin.Height = this.scrollMargin.Height + base.Padding.Bottom;
					this.scrollMargin.Width = this.scrollMargin.Width + base.Padding.Right;
				}
				for (int i = 0; i < base.Controls.Count; i++)
				{
					Control control = base.Controls[i];
					if (control != null && control.GetState(2))
					{
						DockStyle dock = control.Dock;
						if (dock != DockStyle.Bottom)
						{
							if (dock == DockStyle.Right)
							{
								this.scrollMargin.Width = this.scrollMargin.Width + control.Size.Width;
							}
						}
						else
						{
							this.scrollMargin.Height = this.scrollMargin.Height + control.Size.Height;
						}
					}
				}
			}
			if (!this.userAutoScrollMinSize.IsEmpty)
			{
				num = this.userAutoScrollMinSize.Width + this.scrollMargin.Width;
				num2 = this.userAutoScrollMinSize.Height + this.scrollMargin.Height;
				flag2 = true;
				flag3 = true;
			}
			bool flag4 = this.LayoutEngine == DefaultLayout.Instance;
			if (!flag4 && CommonProperties.HasLayoutBounds(this))
			{
				Size layoutBounds = CommonProperties.GetLayoutBounds(this);
				if (layoutBounds.Width > num)
				{
					flag2 = true;
					num = layoutBounds.Width;
				}
				if (layoutBounds.Height > num2)
				{
					flag3 = true;
					num2 = layoutBounds.Height;
				}
			}
			else if (base.Controls.Count != 0)
			{
				for (int j = 0; j < base.Controls.Count; j++)
				{
					bool flag5 = true;
					bool flag6 = true;
					Control control2 = base.Controls[j];
					if (control2 != null && control2.GetState(2))
					{
						if (flag4)
						{
							Control control3 = control2;
							switch (control3.Dock)
							{
							case DockStyle.Top:
								flag5 = false;
								break;
							case DockStyle.Bottom:
							case DockStyle.Right:
							case DockStyle.Fill:
								flag5 = false;
								flag6 = false;
								break;
							case DockStyle.Left:
								flag6 = false;
								break;
							default:
							{
								AnchorStyles anchor = control3.Anchor;
								if ((anchor & AnchorStyles.Right) == AnchorStyles.Right)
								{
									flag5 = false;
								}
								if ((anchor & AnchorStyles.Left) != AnchorStyles.Left)
								{
									flag5 = false;
								}
								if ((anchor & AnchorStyles.Bottom) == AnchorStyles.Bottom)
								{
									flag6 = false;
								}
								if ((anchor & AnchorStyles.Top) != AnchorStyles.Top)
								{
									flag6 = false;
								}
								break;
							}
							}
						}
						if (flag5 || flag6)
						{
							Rectangle bounds = control2.Bounds;
							int num3 = -display.X + bounds.X + bounds.Width + this.scrollMargin.Width;
							int num4 = -display.Y + bounds.Y + bounds.Height + this.scrollMargin.Height;
							if (!flag4)
							{
								num3 += control2.Margin.Right;
								num4 += control2.Margin.Bottom;
							}
							if (num3 > num && flag5)
							{
								flag2 = true;
								num = num3;
							}
							if (num4 > num2 && flag6)
							{
								flag3 = true;
								num2 = num4;
							}
						}
					}
				}
			}
			if (num <= rectangle.Width)
			{
				flag2 = false;
			}
			if (num2 <= rectangle.Height)
			{
				flag3 = false;
			}
			Rectangle rectangle3 = rectangle;
			if (flag2)
			{
				rectangle3.Height -= SystemInformation.HorizontalScrollBarHeight;
			}
			if (flag3)
			{
				rectangle3.Width -= SystemInformation.VerticalScrollBarWidth;
			}
			if (flag2 && num2 > rectangle3.Height)
			{
				flag3 = true;
			}
			if (flag3 && num > rectangle3.Width)
			{
				flag2 = true;
			}
			if (!flag2)
			{
				num = rectangle3.Width;
			}
			if (!flag3)
			{
				num2 = rectangle3.Height;
			}
			flag = (this.SetVisibleScrollbars(flag2, flag3) || flag);
			if (this.HScroll || this.VScroll)
			{
				flag = (this.SetDisplayRectangleSize(num, num2) || flag);
			}
			else
			{
				this.SetDisplayRectangleSize(num, num2);
			}
			this.SyncScrollbars(true);
			return flag;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000F0418 File Offset: 0x000EE618
		private Rectangle GetDisplayRectInternal()
		{
			if (this.displayRect.IsEmpty)
			{
				this.displayRect = base.ClientRectangle;
			}
			if (!this.AutoScroll && this.HorizontalScroll.visible)
			{
				this.displayRect = new Rectangle(this.displayRect.X, this.displayRect.Y, this.HorizontalScroll.Maximum, this.displayRect.Height);
			}
			if (!this.AutoScroll && this.VerticalScroll.visible)
			{
				this.displayRect = new Rectangle(this.displayRect.X, this.displayRect.Y, this.displayRect.Width, this.VerticalScroll.Maximum);
			}
			return this.displayRect;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000F04DC File Offset: 0x000EE6DC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected bool GetScrollState(int bit)
		{
			return (bit & this.scrollState) == bit;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000F04E9 File Offset: 0x000EE6E9
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnLayout(LayoutEventArgs levent)
		{
			if (levent.AffectedControl != null && this.AutoScroll)
			{
				base.OnLayout(levent);
			}
			this.AdjustFormScrollbars(this.AutoScroll);
			base.OnLayout(levent);
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000F0518 File Offset: 0x000EE718
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.VScroll)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				int num = -this.displayRect.Y;
				int val = -(clientRectangle.Height - this.displayRect.Height);
				num = Math.Max(num - e.Delta, 0);
				num = Math.Min(num, val);
				this.SetDisplayRectLocation(this.displayRect.X, -num);
				this.SyncScrollbars(this.AutoScroll);
				if (e is HandledMouseEventArgs)
				{
					((HandledMouseEventArgs)e).Handled = true;
				}
			}
			else if (this.HScroll)
			{
				Rectangle clientRectangle2 = base.ClientRectangle;
				int num2 = -this.displayRect.X;
				int val2 = -(clientRectangle2.Width - this.displayRect.Width);
				num2 = Math.Max(num2 - e.Delta, 0);
				num2 = Math.Min(num2, val2);
				this.SetDisplayRectLocation(-num2, this.displayRect.Y);
				this.SyncScrollbars(this.AutoScroll);
				if (e is HandledMouseEventArgs)
				{
					((HandledMouseEventArgs)e).Handled = true;
				}
			}
			base.OnMouseWheel(e);
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000F0632 File Offset: 0x000EE832
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.resetRTLHScrollValue = true;
			LayoutTransaction.DoLayout(this, this, PropertyNames.RightToLeft);
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000F0650 File Offset: 0x000EE850
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if ((this.HScroll || this.VScroll) && this.BackgroundImage != null && (this.BackgroundImageLayout == ImageLayout.Zoom || this.BackgroundImageLayout == ImageLayout.Stretch || this.BackgroundImageLayout == ImageLayout.Center))
			{
				if (ControlPaint.IsImageTransparent(this.BackgroundImage))
				{
					base.PaintTransparentBackground(e, this.displayRect);
				}
				ControlPaint.DrawBackgroundImage(e.Graphics, this.BackgroundImage, this.BackColor, this.BackgroundImageLayout, this.displayRect, this.displayRect, this.displayRect.Location);
				return;
			}
			base.OnPaintBackground(e);
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000F06E8 File Offset: 0x000EE8E8
		protected override void OnPaddingChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[Control.EventPaddingChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000F0716 File Offset: 0x000EE916
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnVisibleChanged(EventArgs e)
		{
			if (base.Visible)
			{
				LayoutTransaction.DoLayout(this, this, PropertyNames.Visible);
			}
			base.OnVisibleChanged(e);
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000F0733 File Offset: 0x000EE933
		internal void ScaleDockPadding(float dx, float dy)
		{
			if (this.dockPadding != null)
			{
				this.dockPadding.Scale(dx, dy);
			}
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000F074A File Offset: 0x000EE94A
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected override void ScaleCore(float dx, float dy)
		{
			this.ScaleDockPadding(dx, dy);
			base.ScaleCore(dx, dy);
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x000F075C File Offset: 0x000EE95C
		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			this.ScaleDockPadding(factor.Width, factor.Height);
			base.ScaleControl(factor, specified);
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000F077C File Offset: 0x000EE97C
		internal void SetDisplayFromScrollProps(int x, int y)
		{
			Rectangle displayRectInternal = this.GetDisplayRectInternal();
			this.ApplyScrollbarChanges(displayRectInternal);
			this.SetDisplayRectLocation(x, y);
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000F07A0 File Offset: 0x000EE9A0
		protected void SetDisplayRectLocation(int x, int y)
		{
			int num = 0;
			int num2 = 0;
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle rectangle = this.displayRect;
			int num3 = Math.Min(clientRectangle.Width - rectangle.Width, 0);
			int num4 = Math.Min(clientRectangle.Height - rectangle.Height, 0);
			if (x > 0)
			{
				x = 0;
			}
			if (y > 0)
			{
				y = 0;
			}
			if (x < num3)
			{
				x = num3;
			}
			if (y < num4)
			{
				y = num4;
			}
			if (rectangle.X != x)
			{
				num = x - rectangle.X;
			}
			if (rectangle.Y != y)
			{
				num2 = y - rectangle.Y;
			}
			this.displayRect.X = x;
			this.displayRect.Y = y;
			if (num != 0 || (num2 != 0 && base.IsHandleCreated))
			{
				Rectangle clientRectangle2 = base.ClientRectangle;
				NativeMethods.RECT rect = NativeMethods.RECT.FromXYWH(clientRectangle2.X, clientRectangle2.Y, clientRectangle2.Width, clientRectangle2.Height);
				NativeMethods.RECT rect2 = NativeMethods.RECT.FromXYWH(clientRectangle2.X, clientRectangle2.Y, clientRectangle2.Width, clientRectangle2.Height);
				SafeNativeMethods.ScrollWindowEx(new HandleRef(this, base.Handle), num, num2, null, ref rect, NativeMethods.NullHandleRef, ref rect2, 7);
			}
			for (int i = 0; i < base.Controls.Count; i++)
			{
				Control control = base.Controls[i];
				if (control != null && control.IsHandleCreated)
				{
					control.UpdateBounds();
				}
			}
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000F0908 File Offset: 0x000EEB08
		public void ScrollControlIntoView(Control activeControl)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (base.IsDescendant(activeControl) && this.AutoScroll && (this.HScroll || this.VScroll) && activeControl != null && clientRectangle.Width > 0 && clientRectangle.Height > 0)
			{
				Point point = this.ScrollToControl(activeControl);
				this.SetScrollState(8, false);
				this.SetDisplayRectLocation(point.X, point.Y);
				this.SyncScrollbars(true);
			}
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000F0980 File Offset: 0x000EEB80
		protected virtual Point ScrollToControl(Control activeControl)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			int num = this.displayRect.X;
			int num2 = this.displayRect.Y;
			int width = this.scrollMargin.Width;
			int height = this.scrollMargin.Height;
			Rectangle r = activeControl.Bounds;
			if (activeControl.ParentInternal != this)
			{
				r = base.RectangleToClient(activeControl.ParentInternal.RectangleToScreen(r));
			}
			if (r.X < width)
			{
				num = this.displayRect.X + width - r.X;
			}
			else if (r.X + r.Width + width > clientRectangle.Width)
			{
				num = clientRectangle.Width - (r.X + r.Width + width - this.displayRect.X);
				if (r.X + num - this.displayRect.X < width)
				{
					num = this.displayRect.X + width - r.X;
				}
			}
			if (r.Y < height)
			{
				num2 = this.displayRect.Y + height - r.Y;
			}
			else if (r.Y + r.Height + height > clientRectangle.Height)
			{
				num2 = clientRectangle.Height - (r.Y + r.Height + height - this.displayRect.Y);
				if (r.Y + num2 - this.displayRect.Y < height)
				{
					num2 = this.displayRect.Y + height - r.Y;
				}
			}
			num += activeControl.AutoScrollOffset.X;
			num2 += activeControl.AutoScrollOffset.Y;
			return new Point(num, num2);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000F0B3C File Offset: 0x000EED3C
		private int ScrollThumbPosition(int fnBar)
		{
			NativeMethods.SCROLLINFO scrollinfo = new NativeMethods.SCROLLINFO();
			scrollinfo.fMask = 16;
			SafeNativeMethods.GetScrollInfo(new HandleRef(this, base.Handle), fnBar, scrollinfo);
			return scrollinfo.nTrackPos;
		}

		// Token: 0x1400027B RID: 635
		// (add) Token: 0x06003473 RID: 13427 RVA: 0x000F0B71 File Offset: 0x000EED71
		// (remove) Token: 0x06003474 RID: 13428 RVA: 0x000F0B84 File Offset: 0x000EED84
		[SRCategory("CatAction")]
		[SRDescription("ScrollBarOnScrollDescr")]
		public event ScrollEventHandler Scroll
		{
			add
			{
				base.Events.AddHandler(ScrollableControl.EVENT_SCROLL, value);
			}
			remove
			{
				base.Events.RemoveHandler(ScrollableControl.EVENT_SCROLL, value);
			}
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x000F0B98 File Offset: 0x000EED98
		protected virtual void OnScroll(ScrollEventArgs se)
		{
			ScrollEventHandler scrollEventHandler = (ScrollEventHandler)base.Events[ScrollableControl.EVENT_SCROLL];
			if (scrollEventHandler != null)
			{
				scrollEventHandler(this, se);
			}
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000F0BC6 File Offset: 0x000EEDC6
		private void ResetAutoScrollMargin()
		{
			this.AutoScrollMargin = Size.Empty;
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x000F0BD3 File Offset: 0x000EEDD3
		private void ResetAutoScrollMinSize()
		{
			this.AutoScrollMinSize = Size.Empty;
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000F0BE0 File Offset: 0x000EEDE0
		private void ResetScrollProperties(ScrollProperties scrollProperties)
		{
			scrollProperties.visible = false;
			scrollProperties.value = 0;
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x000F0BF0 File Offset: 0x000EEDF0
		public void SetAutoScrollMargin(int x, int y)
		{
			if (x < 0)
			{
				x = 0;
			}
			if (y < 0)
			{
				y = 0;
			}
			if (x != this.requestedScrollMargin.Width || y != this.requestedScrollMargin.Height)
			{
				this.requestedScrollMargin = new Size(x, y);
				if (this.AutoScroll)
				{
					base.PerformLayout();
				}
			}
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x000F0C44 File Offset: 0x000EEE44
		private bool SetVisibleScrollbars(bool horiz, bool vert)
		{
			bool flag = false;
			if ((!horiz && this.HScroll) || (horiz && !this.HScroll) || (!vert && this.VScroll) || (vert && !this.VScroll))
			{
				flag = true;
			}
			if (horiz && !this.HScroll && this.RightToLeft == RightToLeft.Yes)
			{
				this.resetRTLHScrollValue = true;
			}
			if (flag)
			{
				int x = this.displayRect.X;
				int y = this.displayRect.Y;
				if (!horiz)
				{
					x = 0;
				}
				if (!vert)
				{
					y = 0;
				}
				this.SetDisplayRectLocation(x, y);
				this.SetScrollState(8, false);
				this.HScroll = horiz;
				this.VScroll = vert;
				if (horiz)
				{
					this.HorizontalScroll.visible = true;
				}
				else
				{
					this.ResetScrollProperties(this.HorizontalScroll);
				}
				if (vert)
				{
					this.VerticalScroll.visible = true;
				}
				else
				{
					this.ResetScrollProperties(this.VerticalScroll);
				}
				base.UpdateStyles();
			}
			return flag;
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000F0D24 File Offset: 0x000EEF24
		private bool SetDisplayRectangleSize(int width, int height)
		{
			bool result = false;
			if (this.displayRect.Width != width || this.displayRect.Height != height)
			{
				this.displayRect.Width = width;
				this.displayRect.Height = height;
				result = true;
			}
			int num = base.ClientRectangle.Width - width;
			int num2 = base.ClientRectangle.Height - height;
			if (num > 0)
			{
				num = 0;
			}
			if (num2 > 0)
			{
				num2 = 0;
			}
			int num3 = this.displayRect.X;
			int num4 = this.displayRect.Y;
			if (!this.HScroll)
			{
				num3 = 0;
			}
			if (!this.VScroll)
			{
				num4 = 0;
			}
			if (num3 < num)
			{
				num3 = num;
			}
			if (num4 < num2)
			{
				num4 = num2;
			}
			this.SetDisplayRectLocation(num3, num4);
			return result;
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x000F0DDF File Offset: 0x000EEFDF
		protected void SetScrollState(int bit, bool value)
		{
			if (value)
			{
				this.scrollState |= bit;
				return;
			}
			this.scrollState &= ~bit;
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x000F0E04 File Offset: 0x000EF004
		private bool ShouldSerializeAutoScrollPosition()
		{
			if (this.AutoScroll)
			{
				Point autoScrollPosition = this.AutoScrollPosition;
				if (autoScrollPosition.X != 0 || autoScrollPosition.Y != 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x000F0E38 File Offset: 0x000EF038
		private bool ShouldSerializeAutoScrollMargin()
		{
			return !this.AutoScrollMargin.Equals(new Size(0, 0));
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x000F0E68 File Offset: 0x000EF068
		private bool ShouldSerializeAutoScrollMinSize()
		{
			return !this.AutoScrollMinSize.Equals(new Size(0, 0));
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x000F0E98 File Offset: 0x000EF098
		private void SyncScrollbars(bool autoScroll)
		{
			Rectangle rectangle = this.displayRect;
			if (autoScroll)
			{
				if (!base.IsHandleCreated)
				{
					return;
				}
				if (this.HScroll)
				{
					if (!this.HorizontalScroll.maximumSetExternally)
					{
						this.HorizontalScroll.maximum = rectangle.Width - 1;
					}
					if (!this.HorizontalScroll.largeChangeSetExternally)
					{
						this.HorizontalScroll.largeChange = base.ClientRectangle.Width;
					}
					if (!this.HorizontalScroll.smallChangeSetExternally)
					{
						this.HorizontalScroll.smallChange = 5;
					}
					if (this.resetRTLHScrollValue && !base.IsMirrored)
					{
						this.resetRTLHScrollValue = false;
						base.BeginInvoke(new EventHandler(this.OnSetScrollPosition));
					}
					else if (-rectangle.X >= this.HorizontalScroll.minimum && -rectangle.X < this.HorizontalScroll.maximum)
					{
						this.HorizontalScroll.value = -rectangle.X;
					}
					this.HorizontalScroll.UpdateScrollInfo();
				}
				if (this.VScroll)
				{
					if (!this.VerticalScroll.maximumSetExternally)
					{
						this.VerticalScroll.maximum = rectangle.Height - 1;
					}
					if (!this.VerticalScroll.largeChangeSetExternally)
					{
						this.VerticalScroll.largeChange = base.ClientRectangle.Height;
					}
					if (!this.VerticalScroll.smallChangeSetExternally)
					{
						this.VerticalScroll.smallChange = 5;
					}
					if (-rectangle.Y >= this.VerticalScroll.minimum && -rectangle.Y < this.VerticalScroll.maximum)
					{
						this.VerticalScroll.value = -rectangle.Y;
					}
					this.VerticalScroll.UpdateScrollInfo();
					return;
				}
			}
			else
			{
				if (this.HorizontalScroll.Visible)
				{
					this.HorizontalScroll.Value = -rectangle.X;
				}
				else
				{
					this.ResetScrollProperties(this.HorizontalScroll);
				}
				if (this.VerticalScroll.Visible)
				{
					this.VerticalScroll.Value = -rectangle.Y;
					return;
				}
				this.ResetScrollProperties(this.VerticalScroll);
			}
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x000F10A9 File Offset: 0x000EF2A9
		private void OnSetScrollPosition(object sender, EventArgs e)
		{
			if (!base.IsMirrored)
			{
				base.SendMessage(276, NativeMethods.Util.MAKELPARAM((this.RightToLeft == RightToLeft.Yes) ? 7 : 6, 0), 0);
			}
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x000F10D3 File Offset: 0x000EF2D3
		private void UpdateFullDrag()
		{
			this.SetScrollState(16, SystemInformation.DragFullWindows);
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x000F10E4 File Offset: 0x000EF2E4
		private void WmVScroll(ref Message m)
		{
			if (m.LParam != IntPtr.Zero)
			{
				base.WndProc(ref m);
				return;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			bool flag = NativeMethods.Util.LOWORD(m.WParam) != 5;
			int num = -this.displayRect.Y;
			int oldValue = num;
			int num2 = -(clientRectangle.Height - this.displayRect.Height);
			if (!this.AutoScroll)
			{
				num2 = this.VerticalScroll.Maximum;
			}
			switch (NativeMethods.Util.LOWORD(m.WParam))
			{
			case 0:
				if (num > 0)
				{
					num -= this.VerticalScroll.SmallChange;
				}
				else
				{
					num = 0;
				}
				break;
			case 1:
				if (num < num2 - this.VerticalScroll.SmallChange)
				{
					num += this.VerticalScroll.SmallChange;
				}
				else
				{
					num = num2;
				}
				break;
			case 2:
				if (num > this.VerticalScroll.LargeChange)
				{
					num -= this.VerticalScroll.LargeChange;
				}
				else
				{
					num = 0;
				}
				break;
			case 3:
				if (num < num2 - this.VerticalScroll.LargeChange)
				{
					num += this.VerticalScroll.LargeChange;
				}
				else
				{
					num = num2;
				}
				break;
			case 4:
			case 5:
				num = this.ScrollThumbPosition(1);
				break;
			case 6:
				num = 0;
				break;
			case 7:
				num = num2;
				break;
			}
			if (this.GetScrollState(16) || flag)
			{
				this.SetScrollState(8, true);
				this.SetDisplayRectLocation(this.displayRect.X, -num);
				this.SyncScrollbars(this.AutoScroll);
			}
			this.WmOnScroll(ref m, oldValue, num, ScrollOrientation.VerticalScroll);
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x000F1270 File Offset: 0x000EF470
		private void WmHScroll(ref Message m)
		{
			if (m.LParam != IntPtr.Zero)
			{
				base.WndProc(ref m);
				return;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			int num = -this.displayRect.X;
			int oldValue = num;
			int num2 = -(clientRectangle.Width - this.displayRect.Width);
			if (!this.AutoScroll)
			{
				num2 = this.HorizontalScroll.Maximum;
			}
			switch (NativeMethods.Util.LOWORD(m.WParam))
			{
			case 0:
				if (num > this.HorizontalScroll.SmallChange)
				{
					num -= this.HorizontalScroll.SmallChange;
				}
				else
				{
					num = 0;
				}
				break;
			case 1:
				if (num < num2 - this.HorizontalScroll.SmallChange)
				{
					num += this.HorizontalScroll.SmallChange;
				}
				else
				{
					num = num2;
				}
				break;
			case 2:
				if (num > this.HorizontalScroll.LargeChange)
				{
					num -= this.HorizontalScroll.LargeChange;
				}
				else
				{
					num = 0;
				}
				break;
			case 3:
				if (num < num2 - this.HorizontalScroll.LargeChange)
				{
					num += this.HorizontalScroll.LargeChange;
				}
				else
				{
					num = num2;
				}
				break;
			case 4:
			case 5:
				num = this.ScrollThumbPosition(0);
				break;
			case 6:
				num = 0;
				break;
			case 7:
				num = num2;
				break;
			}
			if (this.GetScrollState(16) || NativeMethods.Util.LOWORD(m.WParam) != 5)
			{
				this.SetScrollState(8, true);
				this.SetDisplayRectLocation(-num, this.displayRect.Y);
				this.SyncScrollbars(this.AutoScroll);
			}
			this.WmOnScroll(ref m, oldValue, num, ScrollOrientation.HorizontalScroll);
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x000F13F8 File Offset: 0x000EF5F8
		private void WmOnScroll(ref Message m, int oldValue, int value, ScrollOrientation scrollOrientation)
		{
			ScrollEventType scrollEventType = (ScrollEventType)NativeMethods.Util.LOWORD(m.WParam);
			if (scrollEventType != ScrollEventType.EndScroll)
			{
				ScrollEventArgs se = new ScrollEventArgs(scrollEventType, oldValue, value, scrollOrientation);
				this.OnScroll(se);
			}
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x000F1427 File Offset: 0x000EF627
		private void WmSettingChange(ref Message m)
		{
			base.WndProc(ref m);
			this.UpdateFullDrag();
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x000F1438 File Offset: 0x000EF638
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 26)
			{
				this.WmSettingChange(ref m);
				return;
			}
			if (msg == 276)
			{
				this.WmHScroll(ref m);
				return;
			}
			if (msg == 277)
			{
				this.WmVScroll(ref m);
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x04002052 RID: 8274
		internal static readonly TraceSwitch AutoScrolling;

		// Token: 0x04002053 RID: 8275
		protected const int ScrollStateAutoScrolling = 1;

		// Token: 0x04002054 RID: 8276
		protected const int ScrollStateHScrollVisible = 2;

		// Token: 0x04002055 RID: 8277
		protected const int ScrollStateVScrollVisible = 4;

		// Token: 0x04002056 RID: 8278
		protected const int ScrollStateUserHasScrolled = 8;

		// Token: 0x04002057 RID: 8279
		protected const int ScrollStateFullDrag = 16;

		// Token: 0x04002058 RID: 8280
		private Size userAutoScrollMinSize = Size.Empty;

		// Token: 0x04002059 RID: 8281
		private Rectangle displayRect = Rectangle.Empty;

		// Token: 0x0400205A RID: 8282
		private Size scrollMargin = Size.Empty;

		// Token: 0x0400205B RID: 8283
		private Size requestedScrollMargin = Size.Empty;

		// Token: 0x0400205C RID: 8284
		internal Point scrollPosition = Point.Empty;

		// Token: 0x0400205D RID: 8285
		private ScrollableControl.DockPaddingEdges dockPadding;

		// Token: 0x0400205E RID: 8286
		private int scrollState;

		// Token: 0x0400205F RID: 8287
		private VScrollProperties verticalScroll;

		// Token: 0x04002060 RID: 8288
		private HScrollProperties horizontalScroll;

		// Token: 0x04002061 RID: 8289
		private static readonly object EVENT_SCROLL = new object();

		// Token: 0x04002062 RID: 8290
		private bool resetRTLHScrollValue;

		// Token: 0x02000712 RID: 1810
		[TypeConverter(typeof(ScrollableControl.DockPaddingEdgesConverter))]
		public class DockPaddingEdges : ICloneable
		{
			// Token: 0x06006012 RID: 24594 RVA: 0x0018A40A File Offset: 0x0018860A
			internal DockPaddingEdges(ScrollableControl owner)
			{
				this.owner = owner;
			}

			// Token: 0x06006013 RID: 24595 RVA: 0x0018A419 File Offset: 0x00188619
			internal DockPaddingEdges(int left, int right, int top, int bottom)
			{
				this.left = left;
				this.right = right;
				this.top = top;
				this.bottom = bottom;
			}

			// Token: 0x170016FB RID: 5883
			// (get) Token: 0x06006014 RID: 24596 RVA: 0x0018A440 File Offset: 0x00188640
			// (set) Token: 0x06006015 RID: 24597 RVA: 0x0018A50B File Offset: 0x0018870B
			[RefreshProperties(RefreshProperties.All)]
			[SRDescription("PaddingAllDescr")]
			public int All
			{
				get
				{
					if (this.owner == null)
					{
						if (this.left == this.right && this.top == this.bottom && this.left == this.top)
						{
							return this.left;
						}
						return 0;
					}
					else
					{
						if (this.owner.Padding.All == -1 && (this.owner.Padding.Left != -1 || this.owner.Padding.Top != -1 || this.owner.Padding.Right != -1 || this.owner.Padding.Bottom != -1))
						{
							return 0;
						}
						return this.owner.Padding.All;
					}
				}
				set
				{
					if (this.owner == null)
					{
						this.left = value;
						this.top = value;
						this.right = value;
						this.bottom = value;
						return;
					}
					this.owner.Padding = new Padding(value);
				}
			}

			// Token: 0x170016FC RID: 5884
			// (get) Token: 0x06006016 RID: 24598 RVA: 0x0018A544 File Offset: 0x00188744
			// (set) Token: 0x06006017 RID: 24599 RVA: 0x0018A574 File Offset: 0x00188774
			[RefreshProperties(RefreshProperties.All)]
			[SRDescription("PaddingBottomDescr")]
			public int Bottom
			{
				get
				{
					if (this.owner == null)
					{
						return this.bottom;
					}
					return this.owner.Padding.Bottom;
				}
				set
				{
					if (this.owner == null)
					{
						this.bottom = value;
						return;
					}
					Padding padding = this.owner.Padding;
					padding.Bottom = value;
					this.owner.Padding = padding;
				}
			}

			// Token: 0x170016FD RID: 5885
			// (get) Token: 0x06006018 RID: 24600 RVA: 0x0018A5B4 File Offset: 0x001887B4
			// (set) Token: 0x06006019 RID: 24601 RVA: 0x0018A5E4 File Offset: 0x001887E4
			[RefreshProperties(RefreshProperties.All)]
			[SRDescription("PaddingLeftDescr")]
			public int Left
			{
				get
				{
					if (this.owner == null)
					{
						return this.left;
					}
					return this.owner.Padding.Left;
				}
				set
				{
					if (this.owner == null)
					{
						this.left = value;
						return;
					}
					Padding padding = this.owner.Padding;
					padding.Left = value;
					this.owner.Padding = padding;
				}
			}

			// Token: 0x170016FE RID: 5886
			// (get) Token: 0x0600601A RID: 24602 RVA: 0x0018A624 File Offset: 0x00188824
			// (set) Token: 0x0600601B RID: 24603 RVA: 0x0018A654 File Offset: 0x00188854
			[RefreshProperties(RefreshProperties.All)]
			[SRDescription("PaddingRightDescr")]
			public int Right
			{
				get
				{
					if (this.owner == null)
					{
						return this.right;
					}
					return this.owner.Padding.Right;
				}
				set
				{
					if (this.owner == null)
					{
						this.right = value;
						return;
					}
					Padding padding = this.owner.Padding;
					padding.Right = value;
					this.owner.Padding = padding;
				}
			}

			// Token: 0x170016FF RID: 5887
			// (get) Token: 0x0600601C RID: 24604 RVA: 0x0018A694 File Offset: 0x00188894
			// (set) Token: 0x0600601D RID: 24605 RVA: 0x0018A6C4 File Offset: 0x001888C4
			[RefreshProperties(RefreshProperties.All)]
			[SRDescription("PaddingTopDescr")]
			public int Top
			{
				get
				{
					if (this.owner == null)
					{
						return this.bottom;
					}
					return this.owner.Padding.Top;
				}
				set
				{
					if (this.owner == null)
					{
						this.top = value;
						return;
					}
					Padding padding = this.owner.Padding;
					padding.Top = value;
					this.owner.Padding = padding;
				}
			}

			// Token: 0x0600601E RID: 24606 RVA: 0x0018A704 File Offset: 0x00188904
			public override bool Equals(object other)
			{
				ScrollableControl.DockPaddingEdges dockPaddingEdges = other as ScrollableControl.DockPaddingEdges;
				return dockPaddingEdges != null && this.owner.Padding.Equals(dockPaddingEdges.owner.Padding);
			}

			// Token: 0x0600601F RID: 24607 RVA: 0x001574D9 File Offset: 0x001556D9
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06006020 RID: 24608 RVA: 0x0018A746 File Offset: 0x00188946
			private void ResetAll()
			{
				this.All = 0;
			}

			// Token: 0x06006021 RID: 24609 RVA: 0x0018A74F File Offset: 0x0018894F
			private void ResetBottom()
			{
				this.Bottom = 0;
			}

			// Token: 0x06006022 RID: 24610 RVA: 0x0018A758 File Offset: 0x00188958
			private void ResetLeft()
			{
				this.Left = 0;
			}

			// Token: 0x06006023 RID: 24611 RVA: 0x0018A761 File Offset: 0x00188961
			private void ResetRight()
			{
				this.Right = 0;
			}

			// Token: 0x06006024 RID: 24612 RVA: 0x0018A76A File Offset: 0x0018896A
			private void ResetTop()
			{
				this.Top = 0;
			}

			// Token: 0x06006025 RID: 24613 RVA: 0x0018A774 File Offset: 0x00188974
			internal void Scale(float dx, float dy)
			{
				this.owner.Padding.Scale(dx, dy);
			}

			// Token: 0x06006026 RID: 24614 RVA: 0x000E93BC File Offset: 0x000E75BC
			public override string ToString()
			{
				return "";
			}

			// Token: 0x06006027 RID: 24615 RVA: 0x0018A798 File Offset: 0x00188998
			object ICloneable.Clone()
			{
				return new ScrollableControl.DockPaddingEdges(this.Left, this.Right, this.Top, this.Bottom);
			}

			// Token: 0x04004136 RID: 16694
			private ScrollableControl owner;

			// Token: 0x04004137 RID: 16695
			private int left;

			// Token: 0x04004138 RID: 16696
			private int right;

			// Token: 0x04004139 RID: 16697
			private int top;

			// Token: 0x0400413A RID: 16698
			private int bottom;
		}

		// Token: 0x02000713 RID: 1811
		public class DockPaddingEdgesConverter : TypeConverter
		{
			// Token: 0x06006028 RID: 24616 RVA: 0x0018A7C4 File Offset: 0x001889C4
			public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(typeof(ScrollableControl.DockPaddingEdges), attributes);
				return properties.Sort(new string[]
				{
					"All",
					"Left",
					"Top",
					"Right",
					"Bottom"
				});
			}

			// Token: 0x06006029 RID: 24617 RVA: 0x0000E244 File Offset: 0x0000C444
			public override bool GetPropertiesSupported(ITypeDescriptorContext context)
			{
				return true;
			}
		}
	}
}
