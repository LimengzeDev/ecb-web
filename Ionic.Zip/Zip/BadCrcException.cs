using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x0200001E RID: 30
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00009")]
	[Serializable]
	public class BadCrcException : ZipException
	{
		// Token: 0x060000F0 RID: 240 RVA: 0x00005CA8 File Offset: 0x00003EA8
		public BadCrcException()
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00005CB0 File Offset: 0x00003EB0
		public BadCrcException(string message) : base(message)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00005CBC File Offset: 0x00003EBC
		protected BadCrcException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
