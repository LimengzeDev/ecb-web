using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000078 RID: 120
	internal class EntryPatchData
	{
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00018988 File Offset: 0x00017988
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0001899C File Offset: 0x0001799C
		public long SizePatchOffset
		{
			get
			{
				return this.sizePatchOffset_;
			}
			set
			{
				this.sizePatchOffset_ = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x000189B0 File Offset: 0x000179B0
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x000189C4 File Offset: 0x000179C4
		public long CrcPatchOffset
		{
			get
			{
				return this.crcPatchOffset_;
			}
			set
			{
				this.crcPatchOffset_ = value;
			}
		}

		// Token: 0x040002FC RID: 764
		private long sizePatchOffset_;

		// Token: 0x040002FD RID: 765
		private long crcPatchOffset_;
	}
}
