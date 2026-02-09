using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x02000458 RID: 1112
	internal sealed class SafeCryptProvHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002963 RID: 10595 RVA: 0x000BC17E File Offset: 0x000BA37E
		private SafeCryptProvHandle() : base(true)
		{
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x000BC187 File Offset: 0x000BA387
		internal SafeCryptProvHandle(IntPtr handle) : base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002965 RID: 10597 RVA: 0x000BC198 File Offset: 0x000BA398
		internal static SafeCryptProvHandle InvalidHandle
		{
			get
			{
				SafeCryptProvHandle safeCryptProvHandle = new SafeCryptProvHandle(IntPtr.Zero);
				GC.SuppressFinalize(safeCryptProvHandle);
				return safeCryptProvHandle;
			}
		}

		// Token: 0x06002966 RID: 10598
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool CryptReleaseContext(IntPtr hCryptProv, uint dwFlags);

		// Token: 0x06002967 RID: 10599 RVA: 0x000BC1B7 File Offset: 0x000BA3B7
		protected override bool ReleaseHandle()
		{
			return SafeCryptProvHandle.CryptReleaseContext(this.handle, 0U);
		}
	}
}
