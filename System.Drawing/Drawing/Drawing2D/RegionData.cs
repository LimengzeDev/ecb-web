using System;

namespace System.Drawing.Drawing2D
{
	// Token: 0x020000D3 RID: 211
	public sealed class RegionData
	{
		// Token: 0x06000B68 RID: 2920 RVA: 0x00029D2D File Offset: 0x00027F2D
		internal RegionData(byte[] data)
		{
			this.data = data;
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00029D3C File Offset: 0x00027F3C
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00029D44 File Offset: 0x00027F44
		public byte[] Data
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x04000A14 RID: 2580
		private byte[] data;
	}
}
