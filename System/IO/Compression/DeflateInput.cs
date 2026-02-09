using System;

namespace System.IO.Compression
{
	// Token: 0x0200041D RID: 1053
	internal class DeflateInput
	{
		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x000B5583 File Offset: 0x000B3783
		// (set) Token: 0x06002760 RID: 10080 RVA: 0x000B558B File Offset: 0x000B378B
		internal byte[] Buffer
		{
			get
			{
				return this.buffer;
			}
			set
			{
				this.buffer = value;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x000B5594 File Offset: 0x000B3794
		// (set) Token: 0x06002762 RID: 10082 RVA: 0x000B559C File Offset: 0x000B379C
		internal int Count
		{
			get
			{
				return this.count;
			}
			set
			{
				this.count = value;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x000B55A5 File Offset: 0x000B37A5
		// (set) Token: 0x06002764 RID: 10084 RVA: 0x000B55AD File Offset: 0x000B37AD
		internal int StartIndex
		{
			get
			{
				return this.startIndex;
			}
			set
			{
				this.startIndex = value;
			}
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x000B55B6 File Offset: 0x000B37B6
		internal void ConsumeBytes(int n)
		{
			this.startIndex += n;
			this.count -= n;
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x000B55D4 File Offset: 0x000B37D4
		internal DeflateInput.InputState DumpState()
		{
			DeflateInput.InputState result;
			result.count = this.count;
			result.startIndex = this.startIndex;
			return result;
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x000B55FC File Offset: 0x000B37FC
		internal void RestoreState(DeflateInput.InputState state)
		{
			this.count = state.count;
			this.startIndex = state.startIndex;
		}

		// Token: 0x04002152 RID: 8530
		private byte[] buffer;

		// Token: 0x04002153 RID: 8531
		private int count;

		// Token: 0x04002154 RID: 8532
		private int startIndex;

		// Token: 0x02000815 RID: 2069
		internal struct InputState
		{
			// Token: 0x04003576 RID: 13686
			internal int count;

			// Token: 0x04003577 RID: 13687
			internal int startIndex;
		}
	}
}
