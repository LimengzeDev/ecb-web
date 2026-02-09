using System;

namespace System.Web
{
	// Token: 0x02000044 RID: 68
	internal class BufferAllocatorWrapper<T> : IBufferAllocator<T>, IBufferAllocator
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x00006878 File Offset: 0x00004A78
		public BufferAllocatorWrapper(IBufferAllocator allocator)
		{
			this._allocator = allocator;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00006887 File Offset: 0x00004A87
		public T[] GetBuffer()
		{
			return (T[])this._allocator.GetBuffer();
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000689C File Offset: 0x00004A9C
		public T[] GetBuffer(int minSize)
		{
			if (minSize < 0)
			{
				throw new ArgumentOutOfRangeException("minSize");
			}
			T[] result;
			if (minSize <= this.BufferSize)
			{
				result = (T[])this._allocator.GetBuffer();
			}
			else
			{
				result = new T[minSize];
			}
			return result;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000068DE File Offset: 0x00004ADE
		public void ReuseBuffer(T[] buffer)
		{
			if (buffer != null && buffer.Length == this.BufferSize)
			{
				this._allocator.ReuseBuffer(buffer);
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000068FA File Offset: 0x00004AFA
		object IBufferAllocator.GetBuffer()
		{
			return this._allocator.GetBuffer();
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00006907 File Offset: 0x00004B07
		void IBufferAllocator.ReuseBuffer(object buffer)
		{
			this.ReuseBuffer((T[])buffer);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00006915 File Offset: 0x00004B15
		public void ReleaseAllBuffers()
		{
			this._allocator.ReleaseAllBuffers();
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x00006922 File Offset: 0x00004B22
		public int BufferSize
		{
			get
			{
				return this._allocator.BufferSize;
			}
		}

		// Token: 0x04000127 RID: 295
		private IBufferAllocator _allocator;
	}
}
