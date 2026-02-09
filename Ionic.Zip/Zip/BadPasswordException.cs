using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x0200001C RID: 28
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000B")]
	[Serializable]
	public class BadPasswordException : ZipException
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00005C50 File Offset: 0x00003E50
		public BadPasswordException()
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005C58 File Offset: 0x00003E58
		public BadPasswordException(string message) : base(message)
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005C64 File Offset: 0x00003E64
		public BadPasswordException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005C70 File Offset: 0x00003E70
		protected BadPasswordException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
