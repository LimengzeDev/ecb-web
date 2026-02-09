using System;
using System.Net.WebSockets;
using System.Security.Permissions;
using System.Threading.Tasks;

namespace System.Web.WebSockets
{
	// Token: 0x020001BC RID: 444
	internal interface IWebSocketPipe
	{
		// Token: 0x060016FF RID: 5887
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		void CloseTcpConnection();

		// Token: 0x06001700 RID: 5888
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		Task<WebSocketReceiveResult> ReadFragmentAsync(ArraySegment<byte> buffer);

		// Token: 0x06001701 RID: 5889
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		Task WriteCloseFragmentAsync(WebSocketCloseStatus closeStatus, string statusDescription);

		// Token: 0x06001702 RID: 5890
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		Task WriteFragmentAsync(ArraySegment<byte> buffer, bool isUtf8Encoded, bool isFinalFragment);
	}
}
