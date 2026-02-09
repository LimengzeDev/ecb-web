using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200017D RID: 381
	[__DynamicallyInvokable]
	[Serializable]
	public class WebException : InvalidOperationException, ISerializable
	{
		// Token: 0x06000E02 RID: 3586 RVA: 0x00049766 File Offset: 0x00047966
		[__DynamicallyInvokable]
		public WebException()
		{
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x00049776 File Offset: 0x00047976
		[__DynamicallyInvokable]
		public WebException(string message) : this(message, null)
		{
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x00049780 File Offset: 0x00047980
		[__DynamicallyInvokable]
		public WebException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x00049792 File Offset: 0x00047992
		[__DynamicallyInvokable]
		public WebException(string message, WebExceptionStatus status) : this(message, null, status, null)
		{
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0004979E File Offset: 0x0004799E
		internal WebException(string message, WebExceptionStatus status, WebExceptionInternalStatus internalStatus, Exception innerException) : this(message, innerException, status, null, internalStatus)
		{
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x000497AC File Offset: 0x000479AC
		[__DynamicallyInvokable]
		public WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response) : this(message, null, innerException, status, response)
		{
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x000497BC File Offset: 0x000479BC
		internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response) : base(message + ((data != null) ? (": '" + data + "'") : ""), innerException)
		{
			this.m_Status = status;
			this.m_Response = response;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00049808 File Offset: 0x00047A08
		internal WebException(string message, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) : this(message, null, innerException, status, response, internalStatus)
		{
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00049818 File Offset: 0x00047A18
		internal WebException(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) : base(message + ((data != null) ? (": '" + data + "'") : ""), innerException)
		{
			this.m_Status = status;
			this.m_Response = response;
			this.m_InternalStatus = internalStatus;
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0004986C File Offset: 0x00047A6C
		protected WebException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0004987E File Offset: 0x00047A7E
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			this.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00049888 File Offset: 0x00047A88
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00049892 File Offset: 0x00047A92
		[__DynamicallyInvokable]
		public WebExceptionStatus Status
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Status;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0004989A File Offset: 0x00047A9A
		[__DynamicallyInvokable]
		public WebResponse Response
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Response;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x000498A2 File Offset: 0x00047AA2
		internal WebExceptionInternalStatus InternalStatus
		{
			get
			{
				return this.m_InternalStatus;
			}
		}

		// Token: 0x0400120E RID: 4622
		private WebExceptionStatus m_Status = WebExceptionStatus.UnknownError;

		// Token: 0x0400120F RID: 4623
		private WebResponse m_Response;

		// Token: 0x04001210 RID: 4624
		[NonSerialized]
		private WebExceptionInternalStatus m_InternalStatus;
	}
}
