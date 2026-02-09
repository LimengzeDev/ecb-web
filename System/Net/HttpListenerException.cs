using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Net
{
	// Token: 0x020000F9 RID: 249
	[Serializable]
	public class HttpListenerException : Win32Exception
	{
		// Token: 0x060008F6 RID: 2294 RVA: 0x00032A80 File Offset: 0x00030C80
		public HttpListenerException() : base(Marshal.GetLastWin32Error())
		{
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00032A8D File Offset: 0x00030C8D
		public HttpListenerException(int errorCode) : base(errorCode)
		{
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00032A96 File Offset: 0x00030C96
		public HttpListenerException(int errorCode, string message) : base(errorCode, message)
		{
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00032AA0 File Offset: 0x00030CA0
		protected HttpListenerException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00032AAA File Offset: 0x00030CAA
		public override int ErrorCode
		{
			get
			{
				return base.NativeErrorCode;
			}
		}
	}
}
