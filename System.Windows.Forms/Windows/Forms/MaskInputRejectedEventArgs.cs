using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x020002D8 RID: 728
	public class MaskInputRejectedEventArgs : EventArgs
	{
		// Token: 0x06002C0E RID: 11278 RVA: 0x000CD842 File Offset: 0x000CBA42
		public MaskInputRejectedEventArgs(int position, MaskedTextResultHint rejectionHint)
		{
			this.position = position;
			this.hint = rejectionHint;
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x000CD858 File Offset: 0x000CBA58
		public int Position
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002C10 RID: 11280 RVA: 0x000CD860 File Offset: 0x000CBA60
		public MaskedTextResultHint RejectionHint
		{
			get
			{
				return this.hint;
			}
		}

		// Token: 0x040012D8 RID: 4824
		private int position;

		// Token: 0x040012D9 RID: 4825
		private MaskedTextResultHint hint;
	}
}
