using System;
using System.ComponentModel;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002DF RID: 735
	[__DynamicallyInvokable]
	[Serializable]
	public class NetworkInformationException : Win32Exception
	{
		// Token: 0x060019DD RID: 6621 RVA: 0x0007DEE9 File Offset: 0x0007C0E9
		[__DynamicallyInvokable]
		public NetworkInformationException() : base(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0007DEF6 File Offset: 0x0007C0F6
		[__DynamicallyInvokable]
		public NetworkInformationException(int errorCode) : base(errorCode)
		{
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0007DEFF File Offset: 0x0007C0FF
		internal NetworkInformationException(SocketError socketError) : base((int)socketError)
		{
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0007DF08 File Offset: 0x0007C108
		protected NetworkInformationException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0007DF12 File Offset: 0x0007C112
		[__DynamicallyInvokable]
		public override int ErrorCode
		{
			[__DynamicallyInvokable]
			get
			{
				return base.NativeErrorCode;
			}
		}
	}
}
