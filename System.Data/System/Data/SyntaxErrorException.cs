using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020000F2 RID: 242
	[Serializable]
	public class SyntaxErrorException : InvalidExpressionException
	{
		// Token: 0x06000FA5 RID: 4005 RVA: 0x0007F868 File Offset: 0x0007EC68
		protected SyntaxErrorException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0007F880 File Offset: 0x0007EC80
		public SyntaxErrorException()
		{
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0007F894 File Offset: 0x0007EC94
		public SyntaxErrorException(string s) : base(s)
		{
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0007F8A8 File Offset: 0x0007ECA8
		public SyntaxErrorException(string message, Exception innerException) : base(message, innerException)
		{
		}
	}
}
