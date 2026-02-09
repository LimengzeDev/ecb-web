using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200003F RID: 63
	[__DynamicallyInvokable]
	[Serializable]
	public class UriFormatException : FormatException, ISerializable
	{
		// Token: 0x060003BB RID: 955 RVA: 0x0001A878 File Offset: 0x00018A78
		[__DynamicallyInvokable]
		public UriFormatException()
		{
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0001A880 File Offset: 0x00018A80
		[__DynamicallyInvokable]
		public UriFormatException(string textString) : base(textString)
		{
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001A889 File Offset: 0x00018A89
		[__DynamicallyInvokable]
		public UriFormatException(string textString, Exception e) : base(textString, e)
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001A893 File Offset: 0x00018A93
		protected UriFormatException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001A89D File Offset: 0x00018A9D
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
			base.GetObjectData(serializationInfo, streamingContext);
		}
	}
}
