using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Threading
{
	// Token: 0x020003D4 RID: 980
	[__DynamicallyInvokable]
	[Serializable]
	public class BarrierPostPhaseException : Exception
	{
		// Token: 0x060025B2 RID: 9650 RVA: 0x000AF0D0 File Offset: 0x000AD2D0
		[__DynamicallyInvokable]
		public BarrierPostPhaseException() : this(null)
		{
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x000AF0D9 File Offset: 0x000AD2D9
		[__DynamicallyInvokable]
		public BarrierPostPhaseException(Exception innerException) : this(null, innerException)
		{
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x000AF0E3 File Offset: 0x000AD2E3
		[__DynamicallyInvokable]
		public BarrierPostPhaseException(string message) : this(message, null)
		{
		}

		// Token: 0x060025B5 RID: 9653 RVA: 0x000AF0ED File Offset: 0x000AD2ED
		[__DynamicallyInvokable]
		public BarrierPostPhaseException(string message, Exception innerException) : base((message == null) ? SR.GetString("BarrierPostPhaseException") : message, innerException)
		{
		}

		// Token: 0x060025B6 RID: 9654 RVA: 0x000AF106 File Offset: 0x000AD306
		[SecurityCritical]
		protected BarrierPostPhaseException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
