using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Data.SqlClient
{
	// Token: 0x02000229 RID: 553
	internal sealed class SNIHandle : SafeHandle
	{
		// Token: 0x0600224D RID: 8781 RVA: 0x000EE970 File Offset: 0x000EDD70
		internal SNIHandle(SNINativeMethodWrapper.ConsumerInfo myInfo, string serverName, byte[] spnBuffer, bool ignoreSniOpenTimeout, int timeout, out byte[] instanceName, bool flushCache, bool fSync, bool fParallel, TransparentNetworkResolutionState transparentNetworkResolutionState, int totalTimeout) : base(IntPtr.Zero, true)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this._fSync = fSync;
				instanceName = new byte[256];
				if (ignoreSniOpenTimeout)
				{
					timeout = -1;
				}
				this._status = SNINativeMethodWrapper.SNIOpenSyncEx(myInfo, serverName, ref this.handle, spnBuffer, instanceName, flushCache, fSync, timeout, fParallel, (int)transparentNetworkResolutionState, totalTimeout, ADP.IsAzureSqlServerEndpoint(serverName));
			}
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x000EE9FC File Offset: 0x000EDDFC
		internal SNIHandle(SNINativeMethodWrapper.ConsumerInfo myInfo, SNIHandle parent) : base(IntPtr.Zero, true)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				this._status = SNINativeMethodWrapper.SNIOpenMarsSession(myInfo, parent, ref this.handle, parent._fSync);
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x000EEA5C File Offset: 0x000EDE5C
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000EEA7C File Offset: 0x000EDE7C
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			return !(IntPtr.Zero != handle) || SNINativeMethodWrapper.SNIClose(handle) == 0U;
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x000EEAB4 File Offset: 0x000EDEB4
		internal uint Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x040014B3 RID: 5299
		private readonly uint _status = uint.MaxValue;

		// Token: 0x040014B4 RID: 5300
		private readonly bool _fSync;
	}
}
