using System;
using System.Runtime.InteropServices;

namespace System.Data.SqlClient
{
	// Token: 0x0200022A RID: 554
	internal sealed class SNIPacket : SafeHandle
	{
		// Token: 0x06002252 RID: 8786 RVA: 0x000EEAC8 File Offset: 0x000EDEC8
		internal SNIPacket(SafeHandle sniHandle) : base(IntPtr.Zero, true)
		{
			SNINativeMethodWrapper.SNIPacketAllocate(sniHandle, SNINativeMethodWrapper.IOType.WRITE, ref this.handle);
			if (IntPtr.Zero == this.handle)
			{
				throw SQL.SNIPacketAllocationFailure();
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x000EEB08 File Offset: 0x000EDF08
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000EEB28 File Offset: 0x000EDF28
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				SNINativeMethodWrapper.SNIPacketRelease(handle);
			}
			return true;
		}
	}
}
