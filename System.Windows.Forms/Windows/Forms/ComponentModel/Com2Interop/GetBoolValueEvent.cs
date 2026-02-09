using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004B8 RID: 1208
	internal class GetBoolValueEvent : EventArgs
	{
		// Token: 0x06005129 RID: 20777 RVA: 0x001502AA File Offset: 0x0014E4AA
		public GetBoolValueEvent(bool defValue)
		{
			this.value = defValue;
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x0600512A RID: 20778 RVA: 0x001502B9 File Offset: 0x0014E4B9
		// (set) Token: 0x0600512B RID: 20779 RVA: 0x001502C1 File Offset: 0x0014E4C1
		public bool Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04003452 RID: 13394
		private bool value;
	}
}
