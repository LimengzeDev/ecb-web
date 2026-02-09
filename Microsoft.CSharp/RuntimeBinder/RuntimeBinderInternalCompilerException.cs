using System;
using System.Runtime;
using System.Runtime.Serialization;

namespace Microsoft.CSharp.RuntimeBinder
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class RuntimeBinderInternalCompilerException : Exception
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00002061 File Offset: 0x00000261
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderInternalCompilerException()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002062 File Offset: 0x00000262
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderInternalCompilerException(string message)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002063 File Offset: 0x00000263
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		public RuntimeBinderInternalCompilerException(string message, Exception innerException)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002064 File Offset: 0x00000264
		[TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
		protected RuntimeBinderInternalCompilerException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
