using System;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000077 RID: 119
	public class DescriptorData
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x000188F8 File Offset: 0x000178F8
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x0001890C File Offset: 0x0001790C
		public long CompressedSize
		{
			get
			{
				return this.compressedSize;
			}
			set
			{
				this.compressedSize = value;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00018920 File Offset: 0x00017920
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00018934 File Offset: 0x00017934
		public long Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00018948 File Offset: 0x00017948
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x0001895C File Offset: 0x0001795C
		public long Crc
		{
			get
			{
				return this.crc;
			}
			set
			{
				this.crc = (value & (long)((ulong)-1));
			}
		}

		// Token: 0x040002F9 RID: 761
		private long size;

		// Token: 0x040002FA RID: 762
		private long compressedSize;

		// Token: 0x040002FB RID: 763
		private long crc;
	}
}
