using System;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004B6 RID: 1206
	internal class GetNameItemEvent : EventArgs
	{
		// Token: 0x06005121 RID: 20769 RVA: 0x0015026F File Offset: 0x0014E46F
		public GetNameItemEvent(object defName)
		{
			this.nameItem = defName;
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06005122 RID: 20770 RVA: 0x0015027E File Offset: 0x0014E47E
		// (set) Token: 0x06005123 RID: 20771 RVA: 0x00150286 File Offset: 0x0014E486
		public object Name
		{
			get
			{
				return this.nameItem;
			}
			set
			{
				this.nameItem = value;
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06005124 RID: 20772 RVA: 0x0015028F File Offset: 0x0014E48F
		public string NameString
		{
			get
			{
				if (this.nameItem != null)
				{
					return this.nameItem.ToString();
				}
				return "";
			}
		}

		// Token: 0x04003451 RID: 13393
		private object nameItem;
	}
}
