using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x020000DA RID: 218
	[__DynamicallyInvokable]
	[Serializable]
	public class CookieException : FormatException, ISerializable
	{
		// Token: 0x0600076F RID: 1903 RVA: 0x0002975A File Offset: 0x0002795A
		[__DynamicallyInvokable]
		public CookieException()
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00029762 File Offset: 0x00027962
		internal CookieException(string message) : base(message)
		{
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0002976B File Offset: 0x0002796B
		internal CookieException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00029775 File Offset: 0x00027975
		protected CookieException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0002977F File Offset: 0x0002797F
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00029789 File Offset: 0x00027989
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
