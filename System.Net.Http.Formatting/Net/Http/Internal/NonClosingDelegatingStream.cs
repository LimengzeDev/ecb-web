using System;
using System.IO;

namespace System.Net.Http.Internal
{
	// Token: 0x0200002E RID: 46
	internal class NonClosingDelegatingStream : DelegatingStream
	{
		// Token: 0x06000145 RID: 325 RVA: 0x00006A8B File Offset: 0x00004C8B
		public NonClosingDelegatingStream(Stream innerStream) : base(innerStream)
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006A94 File Offset: 0x00004C94
		public override void Close()
		{
		}
	}
}
