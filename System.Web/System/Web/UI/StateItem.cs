using System;

namespace System.Web.UI
{
	// Token: 0x02000300 RID: 768
	public sealed class StateItem
	{
		// Token: 0x06002385 RID: 9093 RVA: 0x00073A9C File Offset: 0x00071C9C
		internal StateItem(object initialValue)
		{
			this.value = initialValue;
			this.isDirty = false;
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x00073AB2 File Offset: 0x00071CB2
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x00073ABA File Offset: 0x00071CBA
		public bool IsDirty
		{
			get
			{
				return this.isDirty;
			}
			set
			{
				this.isDirty = value;
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x00073AC3 File Offset: 0x00071CC3
		// (set) Token: 0x06002389 RID: 9097 RVA: 0x00073ACB File Offset: 0x00071CCB
		public object Value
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

		// Token: 0x04001CBF RID: 7359
		private object value;

		// Token: 0x04001CC0 RID: 7360
		private bool isDirty;
	}
}
