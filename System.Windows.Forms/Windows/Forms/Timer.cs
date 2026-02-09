using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x02000397 RID: 919
	[DefaultProperty("Interval")]
	[DefaultEvent("Tick")]
	[ToolboxItemFilter("System.Windows.Forms")]
	[SRDescription("DescriptionTimer")]
	public class Timer : Component
	{
		// Token: 0x06003A1D RID: 14877 RVA: 0x00102960 File Offset: 0x00100B60
		public Timer()
		{
			this.interval = 100;
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x0010297B File Offset: 0x00100B7B
		public Timer(IContainer container) : this()
		{
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			container.Add(this);
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003A1F RID: 14879 RVA: 0x00102998 File Offset: 0x00100B98
		// (set) Token: 0x06003A20 RID: 14880 RVA: 0x001029A0 File Offset: 0x00100BA0
		[SRCategory("CatData")]
		[Localizable(false)]
		[Bindable(true)]
		[SRDescription("ControlTagDescr")]
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		public object Tag
		{
			get
			{
				return this.userData;
			}
			set
			{
				this.userData = value;
			}
		}

		// Token: 0x140002D9 RID: 729
		// (add) Token: 0x06003A21 RID: 14881 RVA: 0x001029A9 File Offset: 0x00100BA9
		// (remove) Token: 0x06003A22 RID: 14882 RVA: 0x001029C2 File Offset: 0x00100BC2
		[SRCategory("CatBehavior")]
		[SRDescription("TimerTimerDescr")]
		public event EventHandler Tick
		{
			add
			{
				this.onTimer = (EventHandler)Delegate.Combine(this.onTimer, value);
			}
			remove
			{
				this.onTimer = (EventHandler)Delegate.Remove(this.onTimer, value);
			}
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x001029DB File Offset: 0x00100BDB
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.timerWindow != null)
				{
					this.timerWindow.StopTimer();
				}
				this.Enabled = false;
			}
			this.timerWindow = null;
			base.Dispose(disposing);
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003A24 RID: 14884 RVA: 0x00102A08 File Offset: 0x00100C08
		// (set) Token: 0x06003A25 RID: 14885 RVA: 0x00102A24 File Offset: 0x00100C24
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("TimerEnabledDescr")]
		public virtual bool Enabled
		{
			get
			{
				if (this.timerWindow == null)
				{
					return this.enabled;
				}
				return this.timerWindow.IsTimerRunning;
			}
			set
			{
				object obj = this.syncObj;
				lock (obj)
				{
					if (this.enabled != value)
					{
						this.enabled = value;
						if (!base.DesignMode)
						{
							if (value)
							{
								if (this.timerWindow == null)
								{
									this.timerWindow = new Timer.TimerNativeWindow(this);
								}
								this.timerRoot = GCHandle.Alloc(this);
								this.timerWindow.StartTimer(this.interval);
							}
							else
							{
								if (this.timerWindow != null)
								{
									this.timerWindow.StopTimer();
								}
								if (this.timerRoot.IsAllocated)
								{
									this.timerRoot.Free();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003A26 RID: 14886 RVA: 0x00102AD8 File Offset: 0x00100CD8
		// (set) Token: 0x06003A27 RID: 14887 RVA: 0x00102AE0 File Offset: 0x00100CE0
		[SRCategory("CatBehavior")]
		[DefaultValue(100)]
		[SRDescription("TimerIntervalDescr")]
		public int Interval
		{
			get
			{
				return this.interval;
			}
			set
			{
				object obj = this.syncObj;
				lock (obj)
				{
					if (value < 1)
					{
						throw new ArgumentOutOfRangeException("Interval", SR.GetString("TimerInvalidInterval", new object[]
						{
							value,
							0.ToString(CultureInfo.CurrentCulture)
						}));
					}
					if (this.interval != value)
					{
						this.interval = value;
						if (this.Enabled && !base.DesignMode && this.timerWindow != null)
						{
							this.timerWindow.RestartTimer(value);
						}
					}
				}
			}
		}

		// Token: 0x06003A28 RID: 14888 RVA: 0x00102B88 File Offset: 0x00100D88
		protected virtual void OnTick(EventArgs e)
		{
			if (this.onTimer != null)
			{
				this.onTimer(this, e);
			}
		}

		// Token: 0x06003A29 RID: 14889 RVA: 0x00102B9F File Offset: 0x00100D9F
		public void Start()
		{
			this.Enabled = true;
		}

		// Token: 0x06003A2A RID: 14890 RVA: 0x00102BA8 File Offset: 0x00100DA8
		public void Stop()
		{
			this.Enabled = false;
		}

		// Token: 0x06003A2B RID: 14891 RVA: 0x00102BB4 File Offset: 0x00100DB4
		public override string ToString()
		{
			string str = base.ToString();
			return str + ", Interval: " + this.Interval.ToString(CultureInfo.CurrentCulture);
		}

		// Token: 0x040022F7 RID: 8951
		private int interval;

		// Token: 0x040022F8 RID: 8952
		private bool enabled;

		// Token: 0x040022F9 RID: 8953
		internal EventHandler onTimer;

		// Token: 0x040022FA RID: 8954
		private GCHandle timerRoot;

		// Token: 0x040022FB RID: 8955
		private Timer.TimerNativeWindow timerWindow;

		// Token: 0x040022FC RID: 8956
		private object userData;

		// Token: 0x040022FD RID: 8957
		private object syncObj = new object();

		// Token: 0x02000727 RID: 1831
		private class TimerNativeWindow : NativeWindow
		{
			// Token: 0x060060B3 RID: 24755 RVA: 0x0018C3BD File Offset: 0x0018A5BD
			internal TimerNativeWindow(Timer owner)
			{
				this._owner = owner;
			}

			// Token: 0x060060B4 RID: 24756 RVA: 0x0018C3CC File Offset: 0x0018A5CC
			~TimerNativeWindow()
			{
				this.StopTimer();
			}

			// Token: 0x17001718 RID: 5912
			// (get) Token: 0x060060B5 RID: 24757 RVA: 0x0018C3F8 File Offset: 0x0018A5F8
			public bool IsTimerRunning
			{
				get
				{
					return this._timerID != 0 && base.Handle != IntPtr.Zero;
				}
			}

			// Token: 0x060060B6 RID: 24758 RVA: 0x0018C414 File Offset: 0x0018A614
			private bool EnsureHandle()
			{
				if (base.Handle == IntPtr.Zero)
				{
					CreateParams createParams = new CreateParams();
					createParams.Style = 0;
					createParams.ExStyle = 0;
					createParams.ClassStyle = 0;
					createParams.Caption = base.GetType().Name;
					if (Environment.OSVersion.Platform == PlatformID.Win32NT)
					{
						createParams.Parent = (IntPtr)NativeMethods.HWND_MESSAGE;
					}
					this.CreateHandle(createParams);
				}
				return base.Handle != IntPtr.Zero;
			}

			// Token: 0x060060B7 RID: 24759 RVA: 0x0018C494 File Offset: 0x0018A694
			private bool GetInvokeRequired(IntPtr hWnd)
			{
				if (hWnd != IntPtr.Zero)
				{
					int num;
					int windowThreadProcessId = SafeNativeMethods.GetWindowThreadProcessId(new HandleRef(this, hWnd), out num);
					int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
					return windowThreadProcessId != currentThreadId;
				}
				return false;
			}

			// Token: 0x060060B8 RID: 24760 RVA: 0x0018C4CC File Offset: 0x0018A6CC
			public void RestartTimer(int newInterval)
			{
				this.StopTimer(false, IntPtr.Zero);
				this.StartTimer(newInterval);
			}

			// Token: 0x060060B9 RID: 24761 RVA: 0x0018C4E4 File Offset: 0x0018A6E4
			public void StartTimer(int interval)
			{
				if (this._timerID == 0 && !this._stoppingTimer && this.EnsureHandle())
				{
					this._timerID = (int)SafeNativeMethods.SetTimer(new HandleRef(this, base.Handle), Timer.TimerNativeWindow.TimerID++, interval, IntPtr.Zero);
				}
			}

			// Token: 0x060060BA RID: 24762 RVA: 0x0018C538 File Offset: 0x0018A738
			public void StopTimer()
			{
				this.StopTimer(true, IntPtr.Zero);
			}

			// Token: 0x060060BB RID: 24763 RVA: 0x0018C548 File Offset: 0x0018A748
			public void StopTimer(bool destroyHwnd, IntPtr hWnd)
			{
				if (hWnd == IntPtr.Zero)
				{
					hWnd = base.Handle;
				}
				if (this.GetInvokeRequired(hWnd))
				{
					UnsafeNativeMethods.PostMessage(new HandleRef(this, hWnd), 16, 0, 0);
					return;
				}
				lock (this)
				{
					if (!this._stoppingTimer && !(hWnd == IntPtr.Zero) && UnsafeNativeMethods.IsWindow(new HandleRef(this, hWnd)))
					{
						if (this._timerID != 0)
						{
							try
							{
								this._stoppingTimer = true;
								SafeNativeMethods.KillTimer(new HandleRef(this, hWnd), this._timerID);
							}
							finally
							{
								this._timerID = 0;
								this._stoppingTimer = false;
							}
						}
						if (destroyHwnd)
						{
							base.DestroyHandle();
						}
					}
				}
			}

			// Token: 0x060060BC RID: 24764 RVA: 0x0018C61C File Offset: 0x0018A81C
			public override void DestroyHandle()
			{
				this.StopTimer(false, IntPtr.Zero);
				base.DestroyHandle();
			}

			// Token: 0x060060BD RID: 24765 RVA: 0x000339F1 File Offset: 0x00031BF1
			protected override void OnThreadException(Exception e)
			{
				Application.OnThreadException(e);
			}

			// Token: 0x060060BE RID: 24766 RVA: 0x0018C630 File Offset: 0x0018A830
			public override void ReleaseHandle()
			{
				this.StopTimer(false, IntPtr.Zero);
				base.ReleaseHandle();
			}

			// Token: 0x060060BF RID: 24767 RVA: 0x0018C644 File Offset: 0x0018A844
			protected override void WndProc(ref Message m)
			{
				if (m.Msg == 275)
				{
					if ((int)((long)m.WParam) == this._timerID)
					{
						this._owner.OnTick(EventArgs.Empty);
						return;
					}
				}
				else if (m.Msg == 16)
				{
					this.StopTimer(true, m.HWnd);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x0400415F RID: 16735
			private Timer _owner;

			// Token: 0x04004160 RID: 16736
			private int _timerID;

			// Token: 0x04004161 RID: 16737
			private static int TimerID = 1;

			// Token: 0x04004162 RID: 16738
			private bool _stoppingTimer;
		}
	}
}
