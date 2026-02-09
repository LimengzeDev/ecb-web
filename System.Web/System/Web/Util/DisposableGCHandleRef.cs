using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001E3 RID: 483
	internal class DisposableGCHandleRef<T> : IDisposable where T : class, IDisposable
	{
		// Token: 0x060017C4 RID: 6084 RVA: 0x0004A7F4 File Offset: 0x000489F4
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		public DisposableGCHandleRef(T t)
		{
			this._handle = GCHandle.Alloc(t);
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060017C5 RID: 6085 RVA: 0x0004A80D File Offset: 0x00048A0D
		public T Target
		{
			[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
			get
			{
				return (T)((object)this._handle.Target);
			}
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0004A81F File Offset: 0x00048A1F
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		public void Dispose()
		{
			this.Target.Dispose();
			if (this._handle.IsAllocated)
			{
				this._handle.Free();
			}
		}

		// Token: 0x0400172F RID: 5935
		private GCHandle _handle;
	}
}
