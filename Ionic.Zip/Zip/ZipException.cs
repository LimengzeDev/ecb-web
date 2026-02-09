using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x0200001B RID: 27
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00006")]
	[Serializable]
	public class ZipException : Exception
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x00005C24 File Offset: 0x00003E24
		public ZipException()
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005C2C File Offset: 0x00003E2C
		public ZipException(string message) : base(message)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005C38 File Offset: 0x00003E38
		public ZipException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005C44 File Offset: 0x00003E44
		protected ZipException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
