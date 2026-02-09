using System;
using System.Security.Authentication.ExtendedProtection;

namespace System.Web
{
	// Token: 0x0200008D RID: 141
	internal sealed class HttpChannelBindingToken : ChannelBinding
	{
		// Token: 0x060008AA RID: 2218 RVA: 0x000134F5 File Offset: 0x000116F5
		internal HttpChannelBindingToken(IntPtr token, int tokenSize)
		{
			base.SetHandle(token);
			this._size = tokenSize;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0001350B File Offset: 0x0001170B
		protected override bool ReleaseHandle()
		{
			base.SetHandle(IntPtr.Zero);
			this._size = 0;
			return true;
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00013520 File Offset: 0x00011720
		public override int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x04000321 RID: 801
		private int _size;
	}
}
