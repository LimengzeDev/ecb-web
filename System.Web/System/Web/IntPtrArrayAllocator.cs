using System;

namespace System.Web
{
	// Token: 0x02000042 RID: 66
	internal class IntPtrArrayAllocator : BufferAllocator
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x0000675F File Offset: 0x0000495F
		internal IntPtrArrayAllocator(int arraySize, int maxFree) : base(maxFree)
		{
			this._arraySize = arraySize;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000676F File Offset: 0x0000496F
		protected override object AllocBuffer()
		{
			return new IntPtr[this._arraySize];
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000677C File Offset: 0x0000497C
		public override int BufferSize
		{
			get
			{
				return this._arraySize;
			}
		}

		// Token: 0x04000124 RID: 292
		private int _arraySize;
	}
}
