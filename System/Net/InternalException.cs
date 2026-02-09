using System;
using System.Runtime.Serialization;

namespace System.Net
{
	// Token: 0x02000114 RID: 276
	internal class InternalException : SystemException
	{
		// Token: 0x06000B02 RID: 2818 RVA: 0x0003CBF3 File Offset: 0x0003ADF3
		internal InternalException()
		{
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0003CBFB File Offset: 0x0003ADFB
		internal InternalException(SerializationInfo serializationInfo, StreamingContext streamingContext) : base(serializationInfo, streamingContext)
		{
		}
	}
}
