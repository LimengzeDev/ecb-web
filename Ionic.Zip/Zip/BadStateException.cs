using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x02000020 RID: 32
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00007")]
	[Serializable]
	public class BadStateException : ZipException
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x00005CE8 File Offset: 0x00003EE8
		public BadStateException()
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005CF0 File Offset: 0x00003EF0
		public BadStateException(string message) : base(message)
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005CFC File Offset: 0x00003EFC
		public BadStateException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005D08 File Offset: 0x00003F08
		protected BadStateException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
