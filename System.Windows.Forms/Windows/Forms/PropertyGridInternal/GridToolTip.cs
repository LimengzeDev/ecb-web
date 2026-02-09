using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000489 RID: 1161
	internal class GridToolTip : Control
	{
		// Token: 0x06004E45 RID: 20037 RVA: 0x001411B0 File Offset: 0x0013F3B0
		internal GridToolTip(Control[] controls)
		{
			this.controls = controls;
			base.SetStyle(ControlStyles.UserPaint, false);
			this.Font = controls[0].Font;
			this.toolInfos = new NativeMethods.TOOLINFO_T[controls.Length];
			for (int i = 0; i < controls.Length; i++)
			{
				controls[i].HandleCreated += this.OnControlCreateHandle;
				controls[i].HandleDestroyed += this.OnControlDestroyHandle;
				if (controls[i].IsHandleCreated)
				{
					this.SetupToolTip(controls[i]);
				}
			}
		}

		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x06004E46 RID: 20038 RVA: 0x0014124D File Offset: 0x0013F44D
		// (set) Token: 0x06004E47 RID: 20039 RVA: 0x00141258 File Offset: 0x0013F458
		public string ToolTip
		{
			get
			{
				return this.toolTipText;
			}
			set
			{
				if (base.IsHandleCreated || !string.IsNullOrEmpty(value))
				{
					this.Reset();
				}
				if (value != null && value.Length > this.maximumToolTipLength)
				{
					value = value.Substring(0, this.maximumToolTipLength) + "...";
				}
				this.toolTipText = value;
				if (base.IsHandleCreated)
				{
					bool visible = base.Visible;
					if (visible)
					{
						base.Visible = false;
					}
					if (value == null || value.Length == 0)
					{
						this.dontShow = true;
						value = "";
					}
					else
					{
						this.dontShow = false;
					}
					for (int i = 0; i < this.controls.Length; i++)
					{
						UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TTM_UPDATETIPTEXT, 0, this.GetTOOLINFO(this.controls[i]));
					}
					if (visible && !this.dontShow)
					{
						base.Visible = true;
					}
				}
			}
		}

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x06004E48 RID: 20040 RVA: 0x00141334 File Offset: 0x0013F534
		protected override CreateParams CreateParams
		{
			get
			{
				SafeNativeMethods.InitCommonControlsEx(new NativeMethods.INITCOMMONCONTROLSEX
				{
					dwICC = 8
				});
				CreateParams createParams = new CreateParams();
				createParams.Parent = IntPtr.Zero;
				createParams.ClassName = "tooltips_class32";
				createParams.Style |= 3;
				createParams.ExStyle = 0;
				createParams.Caption = this.ToolTip;
				return createParams;
			}
		}

		// Token: 0x06004E49 RID: 20041 RVA: 0x00141394 File Offset: 0x0013F594
		private NativeMethods.TOOLINFO_T GetTOOLINFO(Control c)
		{
			int num = Array.IndexOf<Control>(this.controls, c);
			if (this.toolInfos[num] == null)
			{
				this.toolInfos[num] = new NativeMethods.TOOLINFO_T();
				this.toolInfos[num].cbSize = Marshal.SizeOf(typeof(NativeMethods.TOOLINFO_T));
				this.toolInfos[num].uFlags |= 273;
			}
			this.toolInfos[num].lpszText = this.toolTipText;
			this.toolInfos[num].hwnd = c.Handle;
			this.toolInfos[num].uId = c.Handle;
			return this.toolInfos[num];
		}

		// Token: 0x06004E4A RID: 20042 RVA: 0x0014143B File Offset: 0x0013F63B
		private void OnControlCreateHandle(object sender, EventArgs e)
		{
			this.SetupToolTip((Control)sender);
		}

		// Token: 0x06004E4B RID: 20043 RVA: 0x00141449 File Offset: 0x0013F649
		private void OnControlDestroyHandle(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TTM_DELTOOL, 0, this.GetTOOLINFO((Control)sender));
			}
		}

		// Token: 0x06004E4C RID: 20044 RVA: 0x00141478 File Offset: 0x0013F678
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			for (int i = 0; i < this.controls.Length; i++)
			{
				if (this.controls[i].IsHandleCreated)
				{
					this.SetupToolTip(this.controls[i]);
				}
			}
		}

		// Token: 0x06004E4D RID: 20045 RVA: 0x001414BC File Offset: 0x0013F6BC
		internal void PositionToolTip(Control parent, Rectangle itemRect)
		{
			if (this._positioned && DpiHelper.EnableDpiChangedHighDpiImprovements)
			{
				return;
			}
			base.Visible = false;
			NativeMethods.RECT rect = NativeMethods.RECT.FromXYWH(itemRect.X, itemRect.Y, itemRect.Width, itemRect.Height);
			base.SendMessage(1055, 1, ref rect);
			Point location = parent.PointToScreen(new Point(rect.left, rect.top));
			base.Location = location;
			int num = base.Location.X + base.Size.Width - SystemInformation.VirtualScreen.Width;
			if (num > 0)
			{
				location.X -= num;
				base.Location = location;
			}
			base.Visible = true;
			this._positioned = true;
		}

		// Token: 0x06004E4E RID: 20046 RVA: 0x00141588 File Offset: 0x0013F788
		private void SetupToolTip(Control c)
		{
			if (base.IsHandleCreated)
			{
				SafeNativeMethods.SetWindowPos(new HandleRef(this, base.Handle), NativeMethods.HWND_TOPMOST, 0, 0, 0, 0, 19);
				(int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TTM_ADDTOOL, 0, this.GetTOOLINFO(c));
				UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), 1048, 0, SystemInformation.MaxWindowTrackSize.Width);
			}
		}

		// Token: 0x06004E4F RID: 20047 RVA: 0x00141604 File Offset: 0x0013F804
		public void Reset()
		{
			string toolTip = this.ToolTip;
			this.toolTipText = "";
			for (int i = 0; i < this.controls.Length; i++)
			{
				(int)UnsafeNativeMethods.SendMessage(new HandleRef(this, base.Handle), NativeMethods.TTM_UPDATETIPTEXT, 0, this.GetTOOLINFO(this.controls[i]));
			}
			this.toolTipText = toolTip;
			base.SendMessage(1053, 0, 0);
			this._positioned = false;
		}

		// Token: 0x06004E50 RID: 20048 RVA: 0x00141680 File Offset: 0x0013F880
		protected override void WndProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 != 24)
			{
				if (msg2 == 132)
				{
					msg.Result = (IntPtr)(-1);
					return;
				}
			}
			else if ((int)((long)msg.WParam) != 0 && this.dontShow)
			{
				msg.WParam = IntPtr.Zero;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x04003345 RID: 13125
		private Control[] controls;

		// Token: 0x04003346 RID: 13126
		private string toolTipText;

		// Token: 0x04003347 RID: 13127
		private NativeMethods.TOOLINFO_T[] toolInfos;

		// Token: 0x04003348 RID: 13128
		private bool dontShow;

		// Token: 0x04003349 RID: 13129
		private Point lastMouseMove = Point.Empty;

		// Token: 0x0400334A RID: 13130
		private int maximumToolTipLength = 1000;

		// Token: 0x0400334B RID: 13131
		private bool _positioned;
	}
}
