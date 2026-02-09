using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000570 RID: 1392
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class InvalidAsynchronousStateException : ArgumentException
	{
		// Token: 0x060033C6 RID: 13254 RVA: 0x000E3750 File Offset: 0x000E1950
		public InvalidAsynchronousStateException() : this(null)
		{
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x000E3759 File Offset: 0x000E1959
		public InvalidAsynchronousStateException(string message) : base(message)
		{
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x000E3762 File Offset: 0x000E1962
		public InvalidAsynchronousStateException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x000E376C File Offset: 0x000E196C
		protected InvalidAsynchronousStateException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
