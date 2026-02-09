using System;

namespace System.Web.Configuration
{
	// Token: 0x0200070C RID: 1804
	internal sealed class ImpersonateTokenRef : IDisposable
	{
		// Token: 0x06005709 RID: 22281 RVA: 0x0013015B File Offset: 0x0012E35B
		internal ImpersonateTokenRef(IntPtr token)
		{
			this._handle = token;
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x0600570A RID: 22282 RVA: 0x0013016A File Offset: 0x0012E36A
		internal IntPtr Handle
		{
			get
			{
				return this._handle;
			}
		}

		// Token: 0x0600570B RID: 22283 RVA: 0x00130174 File Offset: 0x0012E374
		~ImpersonateTokenRef()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
		}

		// Token: 0x0600570C RID: 22284 RVA: 0x001301C4 File Offset: 0x0012E3C4
		void IDisposable.Dispose()
		{
			if (this._handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.CloseHandle(this._handle);
				this._handle = IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x04002E34 RID: 11828
		private IntPtr _handle;
	}
}
