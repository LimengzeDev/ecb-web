using System;

namespace System.Windows.Forms
{
	// Token: 0x020002AA RID: 682
	internal class LabelImageIndexer : ImageList.Indexer
	{
		// Token: 0x060027C4 RID: 10180 RVA: 0x000B9F4C File Offset: 0x000B814C
		public LabelImageIndexer(Label owner)
		{
			this.owner = owner;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x000B9F62 File Offset: 0x000B8162
		// (set) Token: 0x060027C6 RID: 10182 RVA: 0x0000704A File Offset: 0x0000524A
		public override ImageList ImageList
		{
			get
			{
				if (this.owner != null)
				{
					return this.owner.ImageList;
				}
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x060027C7 RID: 10183 RVA: 0x000B9F79 File Offset: 0x000B8179
		// (set) Token: 0x060027C8 RID: 10184 RVA: 0x000B9F81 File Offset: 0x000B8181
		public override string Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				base.Key = value;
				this.useIntegerIndex = false;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x060027C9 RID: 10185 RVA: 0x000B9F91 File Offset: 0x000B8191
		// (set) Token: 0x060027CA RID: 10186 RVA: 0x000B9F99 File Offset: 0x000B8199
		public override int Index
		{
			get
			{
				return base.Index;
			}
			set
			{
				base.Index = value;
				this.useIntegerIndex = true;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x060027CB RID: 10187 RVA: 0x000B9FAC File Offset: 0x000B81AC
		public override int ActualIndex
		{
			get
			{
				if (this.useIntegerIndex)
				{
					if (this.Index >= this.ImageList.Images.Count)
					{
						return this.ImageList.Images.Count - 1;
					}
					return this.Index;
				}
				else
				{
					if (this.ImageList != null)
					{
						return this.ImageList.Images.IndexOfKey(this.Key);
					}
					return -1;
				}
			}
		}

		// Token: 0x0400116B RID: 4459
		private Label owner;

		// Token: 0x0400116C RID: 4460
		private bool useIntegerIndex = true;
	}
}
