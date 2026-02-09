using System;

namespace System.Net
{
	// Token: 0x0200019A RID: 410
	internal class ReceiveState
	{
		// Token: 0x06000FE9 RID: 4073 RVA: 0x0005358E File Offset: 0x0005178E
		internal ReceiveState(CommandStream connection)
		{
			this.Connection = connection;
			this.Resp = new ResponseDescription();
			this.Buffer = new byte[1024];
			this.ValidThrough = 0;
		}

		// Token: 0x040012F4 RID: 4852
		private const int bufferSize = 1024;

		// Token: 0x040012F5 RID: 4853
		internal ResponseDescription Resp;

		// Token: 0x040012F6 RID: 4854
		internal int ValidThrough;

		// Token: 0x040012F7 RID: 4855
		internal byte[] Buffer;

		// Token: 0x040012F8 RID: 4856
		internal CommandStream Connection;
	}
}
