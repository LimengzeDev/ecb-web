using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x02000156 RID: 342
	[__DynamicallyInvokable]
	[Serializable]
	public class ProtocolViolationException : InvalidOperationException, ISerializable
	{
		// Token: 0x06000C05 RID: 3077 RVA: 0x00040F8C File Offset: 0x0003F18C
		[__DynamicallyInvokable]
		public ProtocolViolationException()
		{
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x00040F94 File Offset: 0x0003F194
		[__DynamicallyInvokable]
		public ProtocolViolationException(string message) : base(message)
		{
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x00040F9D File Offset: 0x0003F19D
		protected ProtocolViolationException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x00040FA7 File Offset: 0x0003F1A7
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x00040FB1 File Offset: 0x0003F1B1
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
