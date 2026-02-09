using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Cryptography
{
	// Token: 0x0200045B RID: 1115
	internal sealed class SafeCryptMsgHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002972 RID: 10610 RVA: 0x000BC255 File Offset: 0x000BA455
		private SafeCryptMsgHandle() : base(true)
		{
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000BC25E File Offset: 0x000BA45E
		internal SafeCryptMsgHandle(IntPtr handle) : base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002974 RID: 10612 RVA: 0x000BC270 File Offset: 0x000BA470
		internal static SafeCryptMsgHandle InvalidHandle
		{
			get
			{
				SafeCryptMsgHandle safeCryptMsgHandle = new SafeCryptMsgHandle(IntPtr.Zero);
				GC.SuppressFinalize(safeCryptMsgHandle);
				return safeCryptMsgHandle;
			}
		}

		// Token: 0x06002975 RID: 10613
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("crypt32.dll", SetLastError = true)]
		private static extern bool CryptMsgClose(IntPtr handle);

		// Token: 0x06002976 RID: 10614 RVA: 0x000BC28F File Offset: 0x000BA48F
		protected override bool ReleaseHandle()
		{
			return SafeCryptMsgHandle.CryptMsgClose(this.handle);
		}
	}
}
