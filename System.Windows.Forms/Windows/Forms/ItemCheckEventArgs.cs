using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x0200029B RID: 667
	[ComVisible(true)]
	public class ItemCheckEventArgs : EventArgs
	{
		// Token: 0x060026FA RID: 9978 RVA: 0x000B7920 File Offset: 0x000B5B20
		public ItemCheckEventArgs(int index, CheckState newCheckValue, CheckState currentValue)
		{
			this.index = index;
			this.newValue = newCheckValue;
			this.currentValue = currentValue;
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060026FB RID: 9979 RVA: 0x000B793D File Offset: 0x000B5B3D
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x000B7945 File Offset: 0x000B5B45
		// (set) Token: 0x060026FD RID: 9981 RVA: 0x000B794D File Offset: 0x000B5B4D
		public CheckState NewValue
		{
			get
			{
				return this.newValue;
			}
			set
			{
				this.newValue = value;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x000B7956 File Offset: 0x000B5B56
		public CheckState CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		// Token: 0x04001075 RID: 4213
		private readonly int index;

		// Token: 0x04001076 RID: 4214
		private CheckState newValue;

		// Token: 0x04001077 RID: 4215
		private readonly CheckState currentValue;
	}
}
