using System;

namespace System.Net.Sockets
{
	// Token: 0x02000383 RID: 899
	public struct SocketReceiveMessageFromResult
	{
		// Token: 0x04001F18 RID: 7960
		public int ReceivedBytes;

		// Token: 0x04001F19 RID: 7961
		public SocketFlags SocketFlags;

		// Token: 0x04001F1A RID: 7962
		public EndPoint RemoteEndPoint;

		// Token: 0x04001F1B RID: 7963
		public IPPacketInformation PacketInformation;
	}
}
