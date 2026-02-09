using System;

namespace System.Web
{
	// Token: 0x02000040 RID: 64
	internal class CharBufferAllocator : BufferAllocator
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x00006715 File Offset: 0x00004915
		internal CharBufferAllocator(int bufferSize, int maxFree) : base(maxFree)
		{
			this._bufferSize = bufferSize;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00006725 File Offset: 0x00004925
		protected override object AllocBuffer()
		{
			return new char[this._bufferSize];
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x00006732 File Offset: 0x00004932
		public override int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
		}

		// Token: 0x04000122 RID: 290
		private int _bufferSize;
	}
}
