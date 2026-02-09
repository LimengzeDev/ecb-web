using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D4 RID: 468
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal sealed class PinnedArraySegment<T> : IDisposable
	{
		// Token: 0x06001782 RID: 6018 RVA: 0x00049958 File Offset: 0x00047B58
		internal PinnedArraySegment(ArraySegment<T> segment)
		{
			segment = new ArraySegment<T>(segment.Array, segment.Offset, segment.Count);
			this._gcHandle = GCHandle.Alloc(segment.Array, GCHandleType.Pinned);
			this._pointer = Marshal.UnsafeAddrOfPinnedArrayElement(segment.Array, segment.Offset);
			this._count = segment.Count;
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x000499C0 File Offset: 0x00047BC0
		public int Count
		{
			get
			{
				this.ThrowIfDisposed();
				return this._count;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001784 RID: 6020 RVA: 0x000499CE File Offset: 0x00047BCE
		public IntPtr Pointer
		{
			get
			{
				this.ThrowIfDisposed();
				return this._pointer;
			}
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x000499DC File Offset: 0x00047BDC
		public void Dispose()
		{
			if (this._pointer != IntPtr.Zero)
			{
				this._pointer = IntPtr.Zero;
				this._gcHandle.Free();
			}
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x00049A06 File Offset: 0x00047C06
		private void ThrowIfDisposed()
		{
			if (this._pointer == IntPtr.Zero)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
		}

		// Token: 0x04001714 RID: 5908
		private int _count;

		// Token: 0x04001715 RID: 5909
		private GCHandle _gcHandle;

		// Token: 0x04001716 RID: 5910
		private IntPtr _pointer;
	}
}
