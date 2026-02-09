using System;

namespace System.Web
{
	// Token: 0x0200003F RID: 63
	internal class UbyteBufferAllocator : BufferAllocator
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x000066F0 File Offset: 0x000048F0
		internal UbyteBufferAllocator(int bufferSize, int maxFree) : base(maxFree)
		{
			this._bufferSize = bufferSize;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00006700 File Offset: 0x00004900
		protected override object AllocBuffer()
		{
			return new byte[this._bufferSize];
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000670D File Offset: 0x0000490D
		public override int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
		}

		// Token: 0x04000121 RID: 289
		private int _bufferSize;
	}
}
