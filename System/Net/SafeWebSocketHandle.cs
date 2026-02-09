using System;
using System.Net.WebSockets;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace System.Net
{
	// Token: 0x02000207 RID: 519
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeWebSocketHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06001362 RID: 4962 RVA: 0x00065F02 File Offset: 0x00064102
		internal SafeWebSocketHandle() : base(true)
		{
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00065F0B File Offset: 0x0006410B
		protected override bool ReleaseHandle()
		{
			if (this.IsInvalid)
			{
				return true;
			}
			WebSocketProtocolComponent.WebSocketDeleteHandle(this.handle);
			return true;
		}
	}
}
