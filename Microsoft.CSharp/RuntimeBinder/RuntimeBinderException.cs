using System;
using System.Runtime;
using System.Runtime.Serialization;

namespace Microsoft.CSharp.RuntimeBinder
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class RuntimeBinderException : Exception
	{
		// Token: 0x0600000E RID: 14 RVA: 0x0000205D File Offset: 0x0000025D
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderException()
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000205E File Offset: 0x0000025E
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderException(string message)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000205F File Offset: 0x0000025F
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderException(string message, Exception innerException)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002060 File Offset: 0x00000260
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		protected RuntimeBinderException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
