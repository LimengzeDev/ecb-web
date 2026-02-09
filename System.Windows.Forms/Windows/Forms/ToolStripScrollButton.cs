using System;
using System.Drawing;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020003ED RID: 1005
	internal class ToolStripScrollButton : ToolStripControlHost
	{
		// Token: 0x0600439E RID: 17310 RVA: 0x00121F9E File Offset: 0x0012019E
		public ToolStripScrollButton(bool up) : base(ToolStripScrollButton.CreateControlInstance(up))
		{
			this.up = up;
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x00121FBC File Offset: 0x001201BC
		private static Control CreateControlInstance(bool up)
		{
			return new ToolStripScrollButton.StickyLabel
			{
				ImageAlign = ContentAlignment.MiddleCenter,
				Image = (up ? ToolStripScrollButton.UpImage : ToolStripScrollButton.DownImage)
			};
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x060043A0 RID: 17312 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected internal override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x060043A1 RID: 17313 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected override Padding DefaultPadding
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x00121FED File Offset: 0x001201ED
		private static Image DownImage
		{
			get
			{
				if (ToolStripScrollButton.downScrollImage == null)
				{
					ToolStripScrollButton.downScrollImage = new Bitmap(typeof(ToolStripScrollButton), "ScrollButtonDown.bmp");
					ToolStripScrollButton.downScrollImage.MakeTransparent(Color.White);
				}
				return ToolStripScrollButton.downScrollImage;
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x060043A3 RID: 17315 RVA: 0x00122023 File Offset: 0x00120223
		internal ToolStripScrollButton.StickyLabel Label
		{
			get
			{
				return base.Control as ToolStripScrollButton.StickyLabel;
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x00122030 File Offset: 0x00120230
		private static Image UpImage
		{
			get
			{
				if (ToolStripScrollButton.upScrollImage == null)
				{
					ToolStripScrollButton.upScrollImage = new Bitmap(typeof(ToolStripScrollButton), "ScrollButtonUp.bmp");
					ToolStripScrollButton.upScrollImage.MakeTransparent(Color.White);
				}
				return ToolStripScrollButton.upScrollImage;
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x060043A5 RID: 17317 RVA: 0x00122066 File Offset: 0x00120266
		private Timer MouseDownTimer
		{
			get
			{
				if (this.mouseDownTimer == null)
				{
					this.mouseDownTimer = new Timer();
				}
				return this.mouseDownTimer;
			}
		}

		// Token: 0x060043A6 RID: 17318 RVA: 0x00122081 File Offset: 0x00120281
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.mouseDownTimer != null)
			{
				this.mouseDownTimer.Enabled = false;
				this.mouseDownTimer.Dispose();
				this.mouseDownTimer = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x001220B4 File Offset: 0x001202B4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.UnsubscribeAll();
			base.OnMouseDown(e);
			this.Scroll();
			this.MouseDownTimer.Interval = ToolStripScrollButton.AUTOSCROLL_PAUSE;
			this.MouseDownTimer.Tick += this.OnInitialAutoScrollMouseDown;
			this.MouseDownTimer.Enabled = true;
		}

		// Token: 0x060043A8 RID: 17320 RVA: 0x00122107 File Offset: 0x00120307
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.UnsubscribeAll();
			base.OnMouseUp(e);
		}

		// Token: 0x060043A9 RID: 17321 RVA: 0x00122116 File Offset: 0x00120316
		protected override void OnMouseLeave(EventArgs e)
		{
			this.UnsubscribeAll();
		}

		// Token: 0x060043AA RID: 17322 RVA: 0x0012211E File Offset: 0x0012031E
		private void UnsubscribeAll()
		{
			this.MouseDownTimer.Enabled = false;
			this.MouseDownTimer.Tick -= this.OnInitialAutoScrollMouseDown;
			this.MouseDownTimer.Tick -= this.OnAutoScrollAccellerate;
		}

		// Token: 0x060043AB RID: 17323 RVA: 0x0012215A File Offset: 0x0012035A
		private void OnAutoScrollAccellerate(object sender, EventArgs e)
		{
			this.Scroll();
		}

		// Token: 0x060043AC RID: 17324 RVA: 0x00122164 File Offset: 0x00120364
		private void OnInitialAutoScrollMouseDown(object sender, EventArgs e)
		{
			this.MouseDownTimer.Tick -= this.OnInitialAutoScrollMouseDown;
			this.Scroll();
			this.MouseDownTimer.Interval = 50;
			this.MouseDownTimer.Tick += this.OnAutoScrollAccellerate;
		}

		// Token: 0x060043AD RID: 17325 RVA: 0x001221B4 File Offset: 0x001203B4
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size empty = Size.Empty;
			empty.Height = ((this.Label.Image != null) ? (this.Label.Image.Height + 4) : 0);
			empty.Width = ((base.ParentInternal != null) ? (base.ParentInternal.Width - 2) : empty.Width);
			return empty;
		}

		// Token: 0x060043AE RID: 17326 RVA: 0x00122218 File Offset: 0x00120418
		private void Scroll()
		{
			ToolStripDropDownMenu toolStripDropDownMenu = base.ParentInternal as ToolStripDropDownMenu;
			if (toolStripDropDownMenu != null && this.Label.Enabled)
			{
				toolStripDropDownMenu.ScrollInternal(this.up);
			}
		}

		// Token: 0x040025AC RID: 9644
		private bool up = true;

		// Token: 0x040025AD RID: 9645
		[ThreadStatic]
		private static Bitmap upScrollImage;

		// Token: 0x040025AE RID: 9646
		[ThreadStatic]
		private static Bitmap downScrollImage;

		// Token: 0x040025AF RID: 9647
		private const int AUTOSCROLL_UPDATE = 50;

		// Token: 0x040025B0 RID: 9648
		private static readonly int AUTOSCROLL_PAUSE = SystemInformation.DoubleClickTime;

		// Token: 0x040025B1 RID: 9649
		private Timer mouseDownTimer;

		// Token: 0x0200074C RID: 1868
		internal class StickyLabel : Label
		{
			// Token: 0x17001765 RID: 5989
			// (get) Token: 0x060061FF RID: 25087 RVA: 0x00191C56 File Offset: 0x0018FE56
			public bool FreezeLocationChange
			{
				get
				{
					return this.freezeLocationChange;
				}
			}

			// Token: 0x06006200 RID: 25088 RVA: 0x00191C5E File Offset: 0x0018FE5E
			protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
			{
				if ((specified & BoundsSpecified.Location) != BoundsSpecified.None && this.FreezeLocationChange)
				{
					return;
				}
				base.SetBoundsCore(x, y, width, height, specified);
			}

			// Token: 0x06006201 RID: 25089 RVA: 0x00191C7C File Offset: 0x0018FE7C
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			protected override void WndProc(ref Message m)
			{
				if (m.Msg >= 256 && m.Msg <= 264)
				{
					this.DefWndProc(ref m);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x040041A7 RID: 16807
			private bool freezeLocationChange;
		}
	}
}
