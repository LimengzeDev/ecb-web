using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000153 RID: 339
	[ToolboxItemFilter("System.Windows.Forms")]
	public abstract class CommonDialog : Component
	{
		// Token: 0x06000B6B RID: 2923 RVA: 0x0002420A File Offset: 0x0002240A
		public CommonDialog()
		{
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x00024212 File Offset: 0x00022412
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x0002421A File Offset: 0x0002241A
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

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x06000B6E RID: 2926 RVA: 0x00024223 File Offset: 0x00022423
		// (remove) Token: 0x06000B6F RID: 2927 RVA: 0x00024236 File Offset: 0x00022436
		[SRDescription("CommonDialogHelpRequested")]
		public event EventHandler HelpRequest
		{
			add
			{
				base.Events.AddHandler(CommonDialog.EventHelpRequest, value);
			}
			remove
			{
				base.Events.RemoveHandler(CommonDialog.EventHelpRequest, value);
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0002424C File Offset: 0x0002244C
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected virtual IntPtr HookProc(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (msg == 272)
			{
				CommonDialog.MoveToScreenCenter(hWnd);
				this.defaultControlHwnd = wparam;
				UnsafeNativeMethods.SetFocus(new HandleRef(null, wparam));
			}
			else if (msg == 7)
			{
				UnsafeNativeMethods.PostMessage(new HandleRef(null, hWnd), 1105, 0, 0);
			}
			else if (msg == 1105)
			{
				UnsafeNativeMethods.SetFocus(new HandleRef(this, this.defaultControlHwnd));
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000242B8 File Offset: 0x000224B8
		internal static void MoveToScreenCenter(IntPtr hWnd)
		{
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			UnsafeNativeMethods.GetWindowRect(new HandleRef(null, hWnd), ref rect);
			Rectangle workingArea = Screen.GetWorkingArea(Control.MousePosition);
			int x = workingArea.X + (workingArea.Width - rect.right + rect.left) / 2;
			int y = workingArea.Y + (workingArea.Height - rect.bottom + rect.top) / 3;
			SafeNativeMethods.SetWindowPos(new HandleRef(null, hWnd), NativeMethods.NullHandleRef, x, y, 0, 0, 21);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x00024340 File Offset: 0x00022540
		protected virtual void OnHelpRequest(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[CommonDialog.EventHelpRequest];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x00024370 File Offset: 0x00022570
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected virtual IntPtr OwnerWndProc(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (msg == CommonDialog.helpMsg)
			{
				if (NativeWindow.WndProcShouldBeDebuggable)
				{
					this.OnHelpRequest(EventArgs.Empty);
				}
				else
				{
					try
					{
						this.OnHelpRequest(EventArgs.Empty);
					}
					catch (Exception t)
					{
						Application.OnThreadException(t);
					}
				}
				return IntPtr.Zero;
			}
			return UnsafeNativeMethods.CallWindowProc(this.defOwnerWndProc, hWnd, msg, wparam, lparam);
		}

		// Token: 0x06000B74 RID: 2932
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public abstract void Reset();

		// Token: 0x06000B75 RID: 2933
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected abstract bool RunDialog(IntPtr hwndOwner);

		// Token: 0x06000B76 RID: 2934 RVA: 0x000243D8 File Offset: 0x000225D8
		public DialogResult ShowDialog()
		{
			return this.ShowDialog(null);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000243E4 File Offset: 0x000225E4
		public DialogResult ShowDialog(IWin32Window owner)
		{
			IntSecurity.SafeSubWindows.Demand();
			if (!SystemInformation.UserInteractive)
			{
				throw new InvalidOperationException(SR.GetString("CantShowModalOnNonInteractive"));
			}
			NativeWindow nativeWindow = null;
			IntPtr intPtr = IntPtr.Zero;
			DialogResult result = DialogResult.Cancel;
			try
			{
				if (owner != null)
				{
					intPtr = Control.GetSafeHandle(owner);
				}
				if (intPtr == IntPtr.Zero)
				{
					intPtr = UnsafeNativeMethods.GetActiveWindow();
				}
				if (intPtr == IntPtr.Zero)
				{
					nativeWindow = new NativeWindow();
					nativeWindow.CreateHandle(new CreateParams());
					intPtr = nativeWindow.Handle;
				}
				if (CommonDialog.helpMsg == 0)
				{
					CommonDialog.helpMsg = SafeNativeMethods.RegisterWindowMessage("commdlg_help");
				}
				NativeMethods.WndProc wndProc = new NativeMethods.WndProc(this.OwnerWndProc);
				this.hookedWndProc = Marshal.GetFunctionPointerForDelegate(wndProc);
				IntPtr userCookie = IntPtr.Zero;
				try
				{
					this.defOwnerWndProc = UnsafeNativeMethods.SetWindowLong(new HandleRef(this, intPtr), -4, wndProc);
					if (Application.UseVisualStyles)
					{
						userCookie = UnsafeNativeMethods.ThemingScope.Activate();
					}
					Application.BeginModalMessageLoop();
					try
					{
						result = (this.RunDialog(intPtr) ? DialogResult.OK : DialogResult.Cancel);
					}
					finally
					{
						Application.EndModalMessageLoop();
					}
				}
				finally
				{
					IntPtr windowLong = UnsafeNativeMethods.GetWindowLong(new HandleRef(this, intPtr), -4);
					if (IntPtr.Zero != this.defOwnerWndProc || windowLong != this.hookedWndProc)
					{
						UnsafeNativeMethods.SetWindowLong(new HandleRef(this, intPtr), -4, new HandleRef(this, this.defOwnerWndProc));
					}
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
					this.defOwnerWndProc = IntPtr.Zero;
					this.hookedWndProc = IntPtr.Zero;
					GC.KeepAlive(wndProc);
				}
			}
			finally
			{
				if (nativeWindow != null)
				{
					nativeWindow.DestroyHandle();
				}
			}
			return result;
		}

		// Token: 0x0400073F RID: 1855
		private static readonly object EventHelpRequest = new object();

		// Token: 0x04000740 RID: 1856
		private const int CDM_SETDEFAULTFOCUS = 1105;

		// Token: 0x04000741 RID: 1857
		private static int helpMsg;

		// Token: 0x04000742 RID: 1858
		private IntPtr defOwnerWndProc;

		// Token: 0x04000743 RID: 1859
		private IntPtr hookedWndProc;

		// Token: 0x04000744 RID: 1860
		private IntPtr defaultControlHwnd;

		// Token: 0x04000745 RID: 1861
		private object userData;
	}
}
