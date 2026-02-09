using System;

namespace System.Web
{
	// Token: 0x02000041 RID: 65
	internal class IntegerArrayAllocator : BufferAllocator
	{
		// Token: 0x06000513 RID: 1299 RVA: 0x0000673A File Offset: 0x0000493A
		internal IntegerArrayAllocator(int arraySize, int maxFree) : base(maxFree)
		{
			this._arraySize = arraySize;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000674A File Offset: 0x0000494A
		protected override object AllocBuffer()
		{
			return new int[this._arraySize];
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00006757 File Offset: 0x00004957
		public override int BufferSize
		{
			get
			{
				return this._arraySize;
			}
		}

		// Token: 0x04000123 RID: 291
		private int _arraySize;
	}
}
