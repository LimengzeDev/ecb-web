using System;
using NPOI.Util;

namespace NPOI.HPSF
{
	// Token: 0x02000405 RID: 1029
	public class Thumbnail
	{
		// Token: 0x06002519 RID: 9497 RVA: 0x000705C4 File Offset: 0x0006E7C4
		public Thumbnail()
		{
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000705CC File Offset: 0x0006E7CC
		public Thumbnail(byte[] thumbnailData)
		{
			this.thumbnailData = thumbnailData;
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x0600251B RID: 9499 RVA: 0x000705DB File Offset: 0x0006E7DB
		// (set) Token: 0x0600251C RID: 9500 RVA: 0x000705E3 File Offset: 0x0006E7E3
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

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x0600251D RID: 9501 RVA: 0x000705EC File Offset: 0x0006E7EC
		public long ClipboardFormatTag
		{
			get
			{
				return (long)((ulong)LittleEndian.GetUInt(this.ThumbnailData, 4));
			}
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x00070608 File Offset: 0x0006E808
		public long GetClipboardFormat()
		{
			if (this.ClipboardFormatTag != -1L)
			{
				throw new HPSFException("Clipboard Format Tag of Thumbnail must be CFTAG_WINDOWS.");
			}
			return (long)((ulong)LittleEndian.GetUInt(this.ThumbnailData, 8));
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x0007062C File Offset: 0x0006E82C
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

		// Token: 0x04001260 RID: 4704
		public const int OFFSet_CFTAG = 4;

		// Token: 0x04001261 RID: 4705
		public const int OFFSet_CF = 8;

		// Token: 0x04001262 RID: 4706
		public const int OFFSet_WMFDATA = 20;

		// Token: 0x04001263 RID: 4707
		public const int CFTAG_WINDOWS = -1;

		// Token: 0x04001264 RID: 4708
		public const int CFTAG_MACINTOSH = -2;

		// Token: 0x04001265 RID: 4709
		public const int CFTAG_FMTID = -3;

		// Token: 0x04001266 RID: 4710
		public const int CFTAG_NODATA = 0;

		// Token: 0x04001267 RID: 4711
		public const int CF_METAFILEPICT = 3;

		// Token: 0x04001268 RID: 4712
		public const int CF_DIB = 8;

		// Token: 0x04001269 RID: 4713
		public const int CF_ENHMETAFILE = 14;

		// Token: 0x0400126A RID: 4714
		[Obsolete]
		public const int CF_BITMAP = 2;

		// Token: 0x0400126B RID: 4715
		private byte[] thumbnailData;
	}
}
