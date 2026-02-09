using System;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x020003F8 RID: 1016
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class InvalidDataException : SystemException
	{
		// Token: 0x06002645 RID: 9797 RVA: 0x000B06D7 File Offset: 0x000AE8D7
		[__DynamicallyInvokable]
		public InvalidDataException() : base(SR.GetString("GenericInvalidData"))
		{
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x000B06E9 File Offset: 0x000AE8E9
		[__DynamicallyInvokable]
		public InvalidDataException(string message) : base(message)
		{
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x000B06F2 File Offset: 0x000AE8F2
		[__DynamicallyInvokable]
		public InvalidDataException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x000B06FC File Offset: 0x000AE8FC
		internal InvalidDataException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
