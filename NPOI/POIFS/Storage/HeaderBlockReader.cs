using System;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x0200032A RID: 810
	public class HeaderBlockReader
	{
		// Token: 0x06001EAE RID: 7854 RVA: 0x0006A7C4 File Offset: 0x000689C4
		public HeaderBlockReader(Stream stream)
		{
			stream.Position = 0L;
			this._data = this.ReadFirst512(stream);
			long @long = LittleEndian.GetLong(this._data, 0);
			if (@long == -2226271756974174256L)
			{
				if (this._data[30] == 12)
				{
					this.bigBlockSize = POIFSConstants.LARGER_BIG_BLOCK_SIZE_DETAILS;
				}
				else
				{
					if (this._data[30] != 9)
					{
						throw new IOException("Unsupported blocksize  (2^" + this._data[30] + "). Expected 2^9 or 2^12.");
					}
					this.bigBlockSize = POIFSConstants.SMALLER_BIG_BLOCK_SIZE_DETAILS;
				}
				this._bat_count = new IntegerField(44, this._data).Value;
				this._property_start = new IntegerField(48, this._data).Value;
				this._sbat_start = new IntegerField(60, this._data).Value;
				this._sbat_count = new IntegerField(64, this._data).Value;
				this._xbat_start = new IntegerField(68, this._data).Value;
				this._xbat_count = new IntegerField(72, this._data).Value;
				if (this.bigBlockSize.GetBigBlockSize() != 512)
				{
					int num = this.bigBlockSize.GetBigBlockSize() - 512;
					byte[] b = new byte[num];
					IOUtils.ReadFully(stream, b);
				}
				return;
			}
			byte[] ooxml_FILE_HEADER = POIFSConstants.OOXML_FILE_HEADER;
			if (this._data[0] == ooxml_FILE_HEADER[0] && this._data[1] == ooxml_FILE_HEADER[1] && this._data[2] == ooxml_FILE_HEADER[2] && this._data[3] == ooxml_FILE_HEADER[3])
			{
				throw new OfficeXmlFileException("The supplied data appears to be in the Office 2007+ XML. POI only supports OLE2 Office documents");
			}
			if ((@long & -31525197391593473L) == 4503608217567241L)
			{
				throw new ArgumentException("The supplied data appears to be in BIFF2 format.  POI only supports BIFF8 format");
			}
			throw new IOException("Invalid header signature; Read " + HeaderBlockReader.LongToHex(@long) + ", expected " + HeaderBlockReader.LongToHex(-2226271756974174256L));
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x0006A9B4 File Offset: 0x00068BB4
		private byte[] ReadFirst512(Stream stream)
		{
			byte[] array = new byte[512];
			int num = IOUtils.ReadFully(stream, array);
			if (num != 512)
			{
				this.AlertShortRead(num, 512);
			}
			return array;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x0006A9E9 File Offset: 0x00068BE9
		private static string LongToHex(long value)
		{
			return new string(HexDump.LongToHex(value));
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x0006A9F8 File Offset: 0x00068BF8
		private void AlertShortRead(int read, int expectedReadSize)
		{
			if (read < 0)
			{
				read = 0;
			}
			string text = " byte" + ((read == 1) ? "" : "s");
			throw new IOException(string.Concat(new object[]
			{
				"Unable to Read entire header; ",
				read,
				text,
				" Read; expected ",
				expectedReadSize,
				" bytes"
			}));
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x0006AA67 File Offset: 0x00068C67
		public int PropertyStart
		{
			get
			{
				return this._property_start;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001EB3 RID: 7859 RVA: 0x0006AA6F File Offset: 0x00068C6F
		public int SBATStart
		{
			get
			{
				return this._sbat_start;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x0006AA77 File Offset: 0x00068C77
		public int BATCount
		{
			get
			{
				return this._bat_count;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x0006AA80 File Offset: 0x00068C80
		public int[] BATArray
		{
			get
			{
				int[] array = new int[109];
				int num = 76;
				for (int i = 0; i < 109; i++)
				{
					array[i] = LittleEndian.GetInt(this._data, num);
					num += 4;
				}
				return array;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x0006AAB9 File Offset: 0x00068CB9
		public int XBATCount
		{
			get
			{
				return this._xbat_count;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x0006AAC1 File Offset: 0x00068CC1
		public int XBATIndex
		{
			get
			{
				return this._xbat_start;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x0006AAC9 File Offset: 0x00068CC9
		public POIFSBigBlockSize BigBlockSize
		{
			get
			{
				return this.bigBlockSize;
			}
		}

		// Token: 0x04001119 RID: 4377
		private POIFSBigBlockSize bigBlockSize;

		// Token: 0x0400111A RID: 4378
		private int _bat_count;

		// Token: 0x0400111B RID: 4379
		private int _property_start;

		// Token: 0x0400111C RID: 4380
		private int _sbat_start;

		// Token: 0x0400111D RID: 4381
		private int _sbat_count;

		// Token: 0x0400111E RID: 4382
		private int _xbat_start;

		// Token: 0x0400111F RID: 4383
		private int _xbat_count;

		// Token: 0x04001120 RID: 4384
		private byte[] _data;
	}
}
