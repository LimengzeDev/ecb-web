using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004F5 RID: 1269
	internal class MainWindowFinder
	{
		// Token: 0x0600301F RID: 12319 RVA: 0x000D9220 File Offset: 0x000D7420
		public IntPtr FindMainWindow(int processId)
		{
			this.bestHandle = (IntPtr)0;
			this.processId = processId;
			NativeMethods.EnumThreadWindowsCallback enumThreadWindowsCallback = new NativeMethods.EnumThreadWindowsCallback(this.EnumWindowsCallback);
			NativeMethods.EnumWindows(enumThreadWindowsCallback, IntPtr.Zero);
			GC.KeepAlive(enumThreadWindowsCallback);
			return this.bestHandle;
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x000D9265 File Offset: 0x000D7465
		private bool IsMainWindow(IntPtr handle)
		{
			return !(NativeMethods.GetWindow(new HandleRef(this, handle), 4) != (IntPtr)0) && NativeMethods.IsWindowVisible(new HandleRef(this, handle));
		}

		// Token: 0x06003021 RID: 12321 RVA: 0x000D9294 File Offset: 0x000D7494
		private bool EnumWindowsCallback(IntPtr handle, IntPtr extraParameter)
		{
			int num;
			NativeMethods.GetWindowThreadProcessId(new HandleRef(this, handle), out num);
			if (num == this.processId && this.IsMainWindow(handle))
			{
				this.bestHandle = handle;
				return false;
			}
			return true;
		}

		// Token: 0x04002869 RID: 10345
		private IntPtr bestHandle;

		// Token: 0x0400286A RID: 10346
		private int processId;
	}
}
