using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000D4 RID: 212
	[SecurityCritical]
	internal class SafeCustomLineCapHandle : SafeHandle
	{
		// Token: 0x06000B6B RID: 2923 RVA: 0x00029D4D File Offset: 0x00027F4D
		internal SafeCustomLineCapHandle(IntPtr h) : base(IntPtr.Zero, true)
		{
			base.SetHandle(h);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00029D64 File Offset: 0x00027F64
		[SecurityCritical]
		protected override bool ReleaseHandle()
		{
			int num = 0;
			if (!this.IsInvalid)
			{
				try
				{
					num = SafeNativeMethods.Gdip.GdipDeleteCustomLineCap(new HandleRef(this, this.handle));
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				finally
				{
					this.handle = IntPtr.Zero;
				}
			}
			return num == 0;
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x00029DC8 File Offset: 0x00027FC8
		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00029DDA File Offset: 0x00027FDA
		public static implicit operator IntPtr(SafeCustomLineCapHandle handle)
		{
			if (handle != null)
			{
				return handle.handle;
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00029DEB File Offset: 0x00027FEB
		public static explicit operator SafeCustomLineCapHandle(IntPtr handle)
		{
			return new SafeCustomLineCapHandle(handle);
		}
	}
}
