using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Net.Sockets
{
	// Token: 0x02000364 RID: 868
	[__DynamicallyInvokable]
	[Serializable]
	public class SocketException : Win32Exception
	{
		// Token: 0x06001FBD RID: 8125 RVA: 0x0009499F File Offset: 0x00092B9F
		[__DynamicallyInvokable]
		public SocketException() : base(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000949AC File Offset: 0x00092BAC
		internal SocketException(EndPoint endPoint) : base(Marshal.GetLastWin32Error())
		{
			this.m_EndPoint = endPoint;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000949C0 File Offset: 0x00092BC0
		[__DynamicallyInvokable]
		public SocketException(int errorCode) : base(errorCode)
		{
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000949C9 File Offset: 0x00092BC9
		internal SocketException(int errorCode, EndPoint endPoint) : base(errorCode)
		{
			this.m_EndPoint = endPoint;
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000949D9 File Offset: 0x00092BD9
		internal SocketException(SocketError socketError) : base((int)socketError)
		{
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000949E2 File Offset: 0x00092BE2
		protected SocketException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x000949EC File Offset: 0x00092BEC
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x000949F4 File Offset: 0x00092BF4
		[__DynamicallyInvokable]
		public override string Message
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_EndPoint == null)
				{
					return base.Message;
				}
				return base.Message + " " + this.m_EndPoint.ToString();
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x00094A20 File Offset: 0x00092C20
		[__DynamicallyInvokable]
		public SocketError SocketErrorCode
		{
			[__DynamicallyInvokable]
			get
			{
				return (SocketError)base.NativeErrorCode;
			}
		}

		// Token: 0x04001D5A RID: 7514
		[NonSerialized]
		private EndPoint m_EndPoint;
	}
}
