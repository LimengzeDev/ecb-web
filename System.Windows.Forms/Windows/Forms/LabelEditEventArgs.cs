using System;

namespace System.Windows.Forms
{
	// Token: 0x020002AB RID: 683
	public class LabelEditEventArgs : EventArgs
	{
		// Token: 0x060027CC RID: 10188 RVA: 0x000BA013 File Offset: 0x000B8213
		public LabelEditEventArgs(int item)
		{
			this.item = item;
			this.label = null;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x000BA029 File Offset: 0x000B8229
		public LabelEditEventArgs(int item, string label)
		{
			this.item = item;
			this.label = label;
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x060027CE RID: 10190 RVA: 0x000BA03F File Offset: 0x000B823F
		public string Label
		{
			get
			{
				return this.label;
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000BA047 File Offset: 0x000B8247
		public int Item
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060027D0 RID: 10192 RVA: 0x000BA04F File Offset: 0x000B824F
		// (set) Token: 0x060027D1 RID: 10193 RVA: 0x000BA057 File Offset: 0x000B8257
		public bool CancelEdit
		{
			get
			{
				return this.cancelEdit;
			}
			set
			{
				this.cancelEdit = value;
			}
		}

		// Token: 0x0400116D RID: 4461
		private readonly string label;

		// Token: 0x0400116E RID: 4462
		private readonly int item;

		// Token: 0x0400116F RID: 4463
		private bool cancelEdit;
	}
}
