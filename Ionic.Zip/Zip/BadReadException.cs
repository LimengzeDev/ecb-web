using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x0200001D RID: 29
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000A")]
	[Serializable]
	public class BadReadException : ZipException
	{
		// Token: 0x060000EC RID: 236 RVA: 0x00005C7C File Offset: 0x00003E7C
		public BadReadException()
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005C84 File Offset: 0x00003E84
		public BadReadException(string message) : base(message)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005C90 File Offset: 0x00003E90
		public BadReadException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005C9C File Offset: 0x00003E9C
		protected BadReadException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
