using System;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000400 RID: 1024
	[Serializable]
	public class InternalBufferOverflowException : SystemException
	{
		// Token: 0x0600268C RID: 9868 RVA: 0x000B1664 File Offset: 0x000AF864
		public InternalBufferOverflowException()
		{
			base.HResult = -2146232059;
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x000B1677 File Offset: 0x000AF877
		public InternalBufferOverflowException(string message) : base(message)
		{
			base.HResult = -2146232059;
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000B168B File Offset: 0x000AF88B
		public InternalBufferOverflowException(string message, Exception inner) : base(message, inner)
		{
			base.HResult = -2146232059;
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x000B16A0 File Offset: 0x000AF8A0
		protected InternalBufferOverflowException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
