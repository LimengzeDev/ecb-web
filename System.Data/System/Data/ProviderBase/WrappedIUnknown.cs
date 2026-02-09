using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Services;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CE RID: 718
	internal class WrappedIUnknown : SafeHandle
	{
		// Token: 0x06002B58 RID: 11096 RVA: 0x0011EA28 File Offset: 0x0011DE28
		internal WrappedIUnknown() : base(IntPtr.Zero, true)
		{
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0011EA44 File Offset: 0x0011DE44
		internal WrappedIUnknown(object unknown) : this()
		{
			if (unknown != null)
			{
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					this.handle = Marshal.GetIUnknownForObject(unknown);
				}
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x0011EA8C File Offset: 0x0011DE8C
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle;
			}
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x0011EAAC File Offset: 0x0011DEAC
		internal object ComWrapper()
		{
			object result = null;
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				base.DangerousAddRef(ref flag);
				IntPtr punk = base.DangerousGetHandle();
				result = EnterpriseServicesHelper.WrapIUnknownWithComObject(punk);
			}
			finally
			{
				if (flag)
				{
					base.DangerousRelease();
				}
			}
			return result;
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x0011EB04 File Offset: 0x0011DF04
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				Marshal.Release(handle);
			}
			return true;
		}
	}
}
