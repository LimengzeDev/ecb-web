using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Transactions.Oletx
{
	// Token: 0x020000B6 RID: 182
	internal sealed class CoTaskMemHandle : SafeHandle
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x0001912C File Offset: 0x0001852C
		public CoTaskMemHandle() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x00019148 File Offset: 0x00018548
		public override bool IsInvalid
		{
			get
			{
				return base.IsClosed || this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x0600052B RID: 1323
		[SuppressUnmanagedCodeSecurity]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("ole32.dll")]
		private static extern void CoTaskMemFree(IntPtr ptr);

		// Token: 0x0600052C RID: 1324 RVA: 0x00019170 File Offset: 0x00018570
		protected override bool ReleaseHandle()
		{
			CoTaskMemHandle.CoTaskMemFree(this.handle);
			return true;
		}
	}
}
