using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x02000436 RID: 1078
	public sealed class WindowsFormsSynchronizationContext : SynchronizationContext, IDisposable
	{
		// Token: 0x06004B0A RID: 19210 RVA: 0x00135FCC File Offset: 0x001341CC
		public WindowsFormsSynchronizationContext()
		{
			this.DestinationThread = Thread.CurrentThread;
			Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
			if (threadContext != null)
			{
				this.controlToSendTo = threadContext.MarshalingControl;
			}
		}

		// Token: 0x06004B0B RID: 19211 RVA: 0x00135FFF File Offset: 0x001341FF
		private WindowsFormsSynchronizationContext(Control marshalingControl, Thread destinationThread)
		{
			this.controlToSendTo = marshalingControl;
			this.DestinationThread = destinationThread;
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06004B0C RID: 19212 RVA: 0x00136015 File Offset: 0x00134215
		// (set) Token: 0x06004B0D RID: 19213 RVA: 0x0013603E File Offset: 0x0013423E
		private Thread DestinationThread
		{
			get
			{
				if (this.destinationThreadRef != null && this.destinationThreadRef.IsAlive)
				{
					return this.destinationThreadRef.Target as Thread;
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.destinationThreadRef = new WeakReference(value);
				}
			}
		}

		// Token: 0x06004B0E RID: 19214 RVA: 0x0013604F File Offset: 0x0013424F
		public void Dispose()
		{
			if (this.controlToSendTo != null)
			{
				if (!this.controlToSendTo.IsDisposed)
				{
					this.controlToSendTo.Dispose();
				}
				this.controlToSendTo = null;
			}
		}

		// Token: 0x06004B0F RID: 19215 RVA: 0x00136078 File Offset: 0x00134278
		public override void Send(SendOrPostCallback d, object state)
		{
			Thread destinationThread = this.DestinationThread;
			if (destinationThread == null || !destinationThread.IsAlive)
			{
				throw new InvalidAsynchronousStateException(SR.GetString("ThreadNoLongerValid"));
			}
			if (this.controlToSendTo != null)
			{
				this.controlToSendTo.Invoke(d, new object[]
				{
					state
				});
			}
		}

		// Token: 0x06004B10 RID: 19216 RVA: 0x001360C6 File Offset: 0x001342C6
		public override void Post(SendOrPostCallback d, object state)
		{
			if (this.controlToSendTo != null)
			{
				this.controlToSendTo.BeginInvoke(d, new object[]
				{
					state
				});
			}
		}

		// Token: 0x06004B11 RID: 19217 RVA: 0x001360E7 File Offset: 0x001342E7
		public override SynchronizationContext CreateCopy()
		{
			return new WindowsFormsSynchronizationContext(this.controlToSendTo, this.DestinationThread);
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06004B12 RID: 19218 RVA: 0x001360FA File Offset: 0x001342FA
		// (set) Token: 0x06004B13 RID: 19219 RVA: 0x00136104 File Offset: 0x00134304
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static bool AutoInstall
		{
			get
			{
				return !WindowsFormsSynchronizationContext.dontAutoInstall;
			}
			set
			{
				WindowsFormsSynchronizationContext.dontAutoInstall = !value;
			}
		}

		// Token: 0x06004B14 RID: 19220 RVA: 0x00136110 File Offset: 0x00134310
		internal static void InstallIfNeeded()
		{
			if (!WindowsFormsSynchronizationContext.AutoInstall || WindowsFormsSynchronizationContext.inSyncContextInstallation)
			{
				return;
			}
			if (SynchronizationContext.Current == null)
			{
				WindowsFormsSynchronizationContext.previousSyncContext = null;
			}
			if (WindowsFormsSynchronizationContext.previousSyncContext != null)
			{
				return;
			}
			WindowsFormsSynchronizationContext.inSyncContextInstallation = true;
			try
			{
				SynchronizationContext synchronizationContext = AsyncOperationManager.SynchronizationContext;
				if (synchronizationContext == null || synchronizationContext.GetType() == typeof(SynchronizationContext))
				{
					WindowsFormsSynchronizationContext.previousSyncContext = synchronizationContext;
					new PermissionSet(PermissionState.Unrestricted).Assert();
					try
					{
						AsyncOperationManager.SynchronizationContext = new WindowsFormsSynchronizationContext();
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			finally
			{
				WindowsFormsSynchronizationContext.inSyncContextInstallation = false;
			}
		}

		// Token: 0x06004B15 RID: 19221 RVA: 0x001361B0 File Offset: 0x001343B0
		public static void Uninstall()
		{
			WindowsFormsSynchronizationContext.Uninstall(true);
		}

		// Token: 0x06004B16 RID: 19222 RVA: 0x001361B8 File Offset: 0x001343B8
		internal static void Uninstall(bool turnOffAutoInstall)
		{
			if (WindowsFormsSynchronizationContext.AutoInstall)
			{
				WindowsFormsSynchronizationContext windowsFormsSynchronizationContext = AsyncOperationManager.SynchronizationContext as WindowsFormsSynchronizationContext;
				if (windowsFormsSynchronizationContext != null)
				{
					try
					{
						new PermissionSet(PermissionState.Unrestricted).Assert();
						if (WindowsFormsSynchronizationContext.previousSyncContext == null)
						{
							AsyncOperationManager.SynchronizationContext = new SynchronizationContext();
						}
						else
						{
							AsyncOperationManager.SynchronizationContext = WindowsFormsSynchronizationContext.previousSyncContext;
						}
					}
					finally
					{
						WindowsFormsSynchronizationContext.previousSyncContext = null;
						CodeAccessPermission.RevertAssert();
					}
				}
			}
			if (turnOffAutoInstall)
			{
				WindowsFormsSynchronizationContext.AutoInstall = false;
			}
		}

		// Token: 0x0400275A RID: 10074
		private Control controlToSendTo;

		// Token: 0x0400275B RID: 10075
		private WeakReference destinationThreadRef;

		// Token: 0x0400275C RID: 10076
		[ThreadStatic]
		private static bool dontAutoInstall;

		// Token: 0x0400275D RID: 10077
		[ThreadStatic]
		private static bool inSyncContextInstallation;

		// Token: 0x0400275E RID: 10078
		[ThreadStatic]
		private static SynchronizationContext previousSyncContext;
	}
}
