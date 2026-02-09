using System;

namespace System.Drawing.Imaging
{
	// Token: 0x020000AF RID: 175
	public sealed class PropertyItem
	{
		// Token: 0x06000A0C RID: 2572 RVA: 0x00003800 File Offset: 0x00001A00
		internal PropertyItem()
		{
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00025723 File Offset: 0x00023923
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0002572B File Offset: 0x0002392B
		public int Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00025734 File Offset: 0x00023934
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x0002573C File Offset: 0x0002393C
		public int Len
		{
			get
			{
				return this.len;
			}
			set
			{
				this.len = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00025745 File Offset: 0x00023945
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0002574D File Offset: 0x0002394D
		public short Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00025756 File Offset: 0x00023956
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0002575E File Offset: 0x0002395E
		public byte[] Value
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

		// Token: 0x0400094D RID: 2381
		private int id;

		// Token: 0x0400094E RID: 2382
		private int len;

		// Token: 0x0400094F RID: 2383
		private short type;

		// Token: 0x04000950 RID: 2384
		private byte[] value;
	}
}
