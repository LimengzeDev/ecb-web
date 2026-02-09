using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x0200015D RID: 349
	public class Thumbnail
	{
		// Token: 0x06000A28 RID: 2600 RVA: 0x000278E6 File Offset: 0x00025AE6
		public Thumbnail()
		{
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000278EE File Offset: 0x00025AEE
		public Thumbnail(byte[] thumbnailData)
		{
			this.thumbnailData = thumbnailData;
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x000278FD File Offset: 0x00025AFD
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00027905 File Offset: 0x00025B05
		public byte[] ThumbnailData
		{
			get
			{
				return this.thumbnailData;
			}
			set
			{
				this.thumbnailData = value;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00027910 File Offset: 0x00025B10
		public long ClipboardFormatTag
		{
			get
			{
				return (long)LittleEndian.GetInt(this.ThumbnailData, 4);
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0002792C File Offset: 0x00025B2C
		public long GetClipboardFormat()
		{
			if (this.ClipboardFormatTag != -1L)
			{
				throw new HPSFException("Clipboard Format Tag of Thumbnail must be CFTAG_WINDOWS.");
			}
			return (long)LittleEndian.GetInt(this.ThumbnailData, 8);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00027950 File Offset: 0x00025B50
		public byte[] GetThumbnailAsWMF()
		{
			if (this.ClipboardFormatTag != -1L)
			{
				throw new HPSFException("Clipboard Format Tag of Thumbnail must be CFTAG_WINDOWS.");
			}
			if (this.GetClipboardFormat() != 3L)
			{
				throw new HPSFException("Clipboard Format of Thumbnail must be CF_METAFILEPICT.");
			}
			byte[] array = this.ThumbnailData;
			int num = array.Length - 20;
			byte[] array2 = new byte[num];
			Array.Copy(array, 20, array2, 0, num);
			return array2;
		}

		// Token: 0x040006FF RID: 1791
		public const int OFFSet_CFTAG = 4;

		// Token: 0x04000700 RID: 1792
		public const int OFFSet_CF = 8;

		// Token: 0x04000701 RID: 1793
		public const int OFFSet_WMFDATA = 20;

		// Token: 0x04000702 RID: 1794
		public const int CFTAG_WINDOWS = -1;

		// Token: 0x04000703 RID: 1795
		public const int CFTAG_MACINTOSH = -2;

		// Token: 0x04000704 RID: 1796
		public const int CFTAG_FMTID = -3;

		// Token: 0x04000705 RID: 1797
		public const int CFTAG_NODATA = 0;

		// Token: 0x04000706 RID: 1798
		public const int CF_METAFILEPICT = 3;

		// Token: 0x04000707 RID: 1799
		public const int CF_DIB = 8;

		// Token: 0x04000708 RID: 1800
		public const int CF_ENHMETAFILE = 14;

		// Token: 0x04000709 RID: 1801
		[Obsolete]
		public const int CF_BITMAP = 2;

		// Token: 0x0400070A RID: 1802
		private byte[] thumbnailData;
	}
}
