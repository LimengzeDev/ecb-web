using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.Diagnostics
{
	// Token: 0x020004F6 RID: 1270
	internal static class ProcessManager
	{
		// Token: 0x06003023 RID: 12323 RVA: 0x000D92D4 File Offset: 0x000D74D4
		static ProcessManager()
		{
			NativeMethods.LUID luid = default(NativeMethods.LUID);
			if (!NativeMethods.LookupPrivilegeValue(null, "SeDebugPrivilege", out luid))
			{
				return;
			}
			IntPtr zero = IntPtr.Zero;
			try
			{
				if (NativeMethods.OpenProcessToken(new HandleRef(null, NativeMethods.GetCurrentProcess()), 32, out zero))
				{
					NativeMethods.TokenPrivileges tokenPrivileges = new NativeMethods.TokenPrivileges();
					tokenPrivileges.PrivilegeCount = 1;
					tokenPrivileges.Luid = luid;
					tokenPrivileges.Attributes = 2;
					NativeMethods.AdjustTokenPrivileges(new HandleRef(null, zero), false, tokenPrivileges, 0, IntPtr.Zero, IntPtr.Zero);
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					SafeNativeMethods.CloseHandle(zero);
				}
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x000D9374 File Offset: 0x000D7574
		public static bool IsNt
		{
			get
			{
				return Environment.OSVersion.Platform == PlatformID.Win32NT;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x000D9383 File Offset: 0x000D7583
		public static bool IsOSOlderThanXP
		{
			get
			{
				return Environment.OSVersion.Version.Major < 5 || (Environment.OSVersion.Version.Major == 5 && Environment.OSVersion.Version.Minor == 0);
			}
		}

		// Token: 0x06003026 RID: 12326 RVA: 0x000D93C0 File Offset: 0x000D75C0
		public static ProcessInfo GetProcessInfo(int processId, string machineName)
		{
			bool flag = ProcessManager.IsRemoteMachine(machineName);
			if (!flag && ProcessManager.IsNt && Environment.OSVersion.Version.Major >= 5)
			{
				ProcessInfo[] processInfos = NtProcessInfoHelper.GetProcessInfos((int pid) => pid == processId);
				if (processInfos.Length == 1)
				{
					return processInfos[0];
				}
			}
			else
			{
				ProcessInfo[] processInfosCore = ProcessManager.GetProcessInfosCore(machineName, flag);
				foreach (ProcessInfo processInfo in processInfosCore)
				{
					if (processInfo.processId == processId)
					{
						return processInfo;
					}
				}
			}
			return null;
		}

		// Token: 0x06003027 RID: 12327 RVA: 0x000D9454 File Offset: 0x000D7654
		public static ProcessInfo[] GetProcessInfos(string machineName)
		{
			bool isRemoteMachine = ProcessManager.IsRemoteMachine(machineName);
			return ProcessManager.GetProcessInfosCore(machineName, isRemoteMachine);
		}

		// Token: 0x06003028 RID: 12328 RVA: 0x000D9470 File Offset: 0x000D7670
		private static ProcessInfo[] GetProcessInfosCore(string machineName, bool isRemoteMachine)
		{
			if (ProcessManager.IsNt)
			{
				if (!isRemoteMachine && Environment.OSVersion.Version.Major >= 5)
				{
					return NtProcessInfoHelper.GetProcessInfos(null);
				}
				return NtProcessManager.GetProcessInfos(machineName, isRemoteMachine);
			}
			else
			{
				if (isRemoteMachine)
				{
					throw new PlatformNotSupportedException(SR.GetString("WinNTRequiredForRemote"));
				}
				return WinProcessManager.GetProcessInfos();
			}
		}

		// Token: 0x06003029 RID: 12329 RVA: 0x000D94C0 File Offset: 0x000D76C0
		public static int[] GetProcessIds()
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIds();
			}
			return WinProcessManager.GetProcessIds();
		}

		// Token: 0x0600302A RID: 12330 RVA: 0x000D94D4 File Offset: 0x000D76D4
		public static int[] GetProcessIds(string machineName)
		{
			if (!ProcessManager.IsRemoteMachine(machineName))
			{
				return ProcessManager.GetProcessIds();
			}
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIds(machineName, true);
			}
			throw new PlatformNotSupportedException(SR.GetString("WinNTRequiredForRemote"));
		}

		// Token: 0x0600302B RID: 12331 RVA: 0x000D9502 File Offset: 0x000D7702
		public static bool IsProcessRunning(int processId, string machineName)
		{
			return ProcessManager.IsProcessRunning(processId, ProcessManager.GetProcessIds(machineName));
		}

		// Token: 0x0600302C RID: 12332 RVA: 0x000D9510 File Offset: 0x000D7710
		public static bool IsProcessRunning(int processId)
		{
			return ProcessManager.IsProcessRunning(processId, ProcessManager.GetProcessIds());
		}

		// Token: 0x0600302D RID: 12333 RVA: 0x000D9520 File Offset: 0x000D7720
		private static bool IsProcessRunning(int processId, int[] processIds)
		{
			for (int i = 0; i < processIds.Length; i++)
			{
				if (processIds[i] == processId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600302E RID: 12334 RVA: 0x000D9544 File Offset: 0x000D7744
		public static int GetProcessIdFromHandle(SafeProcessHandle processHandle)
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetProcessIdFromHandle(processHandle);
			}
			throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
		}

		// Token: 0x0600302F RID: 12335 RVA: 0x000D9564 File Offset: 0x000D7764
		public static IntPtr GetMainWindowHandle(int processId)
		{
			MainWindowFinder mainWindowFinder = new MainWindowFinder();
			return mainWindowFinder.FindMainWindow(processId);
		}

		// Token: 0x06003030 RID: 12336 RVA: 0x000D957E File Offset: 0x000D777E
		public static ModuleInfo[] GetModuleInfos(int processId)
		{
			if (ProcessManager.IsNt)
			{
				return NtProcessManager.GetModuleInfos(processId);
			}
			return WinProcessManager.GetModuleInfos(processId);
		}

		// Token: 0x06003031 RID: 12337 RVA: 0x000D9594 File Offset: 0x000D7794
		public static SafeProcessHandle OpenProcess(int processId, int access, bool throwIfExited)
		{
			SafeProcessHandle safeProcessHandle = NativeMethods.OpenProcess(access, false, processId);
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (!safeProcessHandle.IsInvalid)
			{
				return safeProcessHandle;
			}
			if (processId == 0)
			{
				throw new Win32Exception(5);
			}
			if (ProcessManager.IsProcessRunning(processId))
			{
				throw new Win32Exception(lastWin32Error);
			}
			if (throwIfExited)
			{
				throw new InvalidOperationException(SR.GetString("ProcessHasExited", new object[]
				{
					processId.ToString(CultureInfo.CurrentCulture)
				}));
			}
			return SafeProcessHandle.InvalidHandle;
		}

		// Token: 0x06003032 RID: 12338 RVA: 0x000D9600 File Offset: 0x000D7800
		public static SafeThreadHandle OpenThread(int threadId, int access)
		{
			SafeThreadHandle result;
			try
			{
				SafeThreadHandle safeThreadHandle = NativeMethods.OpenThread(access, false, threadId);
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (safeThreadHandle.IsInvalid)
				{
					if (lastWin32Error == 87)
					{
						throw new InvalidOperationException(SR.GetString("ThreadExited", new object[]
						{
							threadId.ToString(CultureInfo.CurrentCulture)
						}));
					}
					throw new Win32Exception(lastWin32Error);
				}
				else
				{
					result = safeThreadHandle;
				}
			}
			catch (EntryPointNotFoundException inner)
			{
				throw new PlatformNotSupportedException(SR.GetString("Win2000Required"), inner);
			}
			return result;
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x000D967C File Offset: 0x000D787C
		public static bool IsRemoteMachine(string machineName)
		{
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
			if (machineName.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidParameter", new object[]
				{
					"machineName",
					machineName
				}));
			}
			string text;
			if (machineName.StartsWith("\\", StringComparison.Ordinal))
			{
				text = machineName.Substring(2);
			}
			else
			{
				text = machineName;
			}
			if (text.Equals("."))
			{
				return false;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			SafeNativeMethods.GetComputerName(stringBuilder, new int[]
			{
				stringBuilder.Capacity
			});
			string strA = stringBuilder.ToString();
			return string.Compare(strA, text, StringComparison.OrdinalIgnoreCase) != 0;
		}
	}
}
