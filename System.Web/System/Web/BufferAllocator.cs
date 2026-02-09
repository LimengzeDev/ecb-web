using System;
using System.Collections;
using System.Web.Util;

namespace System.Web
{
	// Token: 0x0200003E RID: 62
	internal abstract class BufferAllocator : IBufferAllocator
	{
		// Token: 0x06000506 RID: 1286 RVA: 0x00006575 File Offset: 0x00004775
		static BufferAllocator()
		{
			if (BufferAllocator.s_ProcsFudgeFactor < 1)
			{
				BufferAllocator.s_ProcsFudgeFactor = 1;
			}
			if (BufferAllocator.s_ProcsFudgeFactor > 4)
			{
				BufferAllocator.s_ProcsFudgeFactor = 4;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000659D File Offset: 0x0000479D
		internal BufferAllocator(int maxFree)
		{
			this._buffers = new Stack();
			this._numFree = 0;
			this._maxFree = maxFree * BufferAllocator.s_ProcsFudgeFactor;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000065C4 File Offset: 0x000047C4
		public void ReleaseAllBuffers()
		{
			if (this._numFree > 0)
			{
				lock (this)
				{
					this._buffers.Clear();
					this._numFree = 0;
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00006614 File Offset: 0x00004814
		public object GetBuffer()
		{
			object obj = null;
			if (this._numFree > 0)
			{
				lock (this)
				{
					if (this._numFree > 0)
					{
						obj = this._buffers.Pop();
						this._numFree--;
					}
				}
			}
			if (obj == null)
			{
				obj = this.AllocBuffer();
			}
			return obj;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00006684 File Offset: 0x00004884
		public void ReuseBuffer(object buffer)
		{
			if (this._numFree < this._maxFree)
			{
				lock (this)
				{
					if (this._numFree < this._maxFree)
					{
						this._buffers.Push(buffer);
						this._numFree++;
					}
				}
			}
		}

		// Token: 0x0600050B RID: 1291
		protected abstract object AllocBuffer();

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600050C RID: 1292
		public abstract int BufferSize { get; }

		// Token: 0x0400011D RID: 285
		private int _maxFree;

		// Token: 0x0400011E RID: 286
		private int _numFree;

		// Token: 0x0400011F RID: 287
		private Stack _buffers;

		// Token: 0x04000120 RID: 288
		private static int s_ProcsFudgeFactor = SystemInfo.GetNumProcessCPUs();
	}
}
