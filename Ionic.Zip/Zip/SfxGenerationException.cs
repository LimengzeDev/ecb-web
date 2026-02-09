using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Ionic.Zip
{
	// Token: 0x0200001F RID: 31
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00008")]
	[Serializable]
	public class SfxGenerationException : ZipException
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00005CC8 File Offset: 0x00003EC8
		public SfxGenerationException()
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public SfxGenerationException(string message) : base(message)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005CDC File Offset: 0x00003EDC
		protected SfxGenerationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
