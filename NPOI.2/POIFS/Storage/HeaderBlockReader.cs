using System;
using System.IO;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000071 RID: 113
	public class HeaderBlockReader
	{
		// Token: 0x06000380 RID: 896 RVA: 0x00008D1C File Offset: 0x00006F1C
		public HeaderBlockReader(Stream stream)
		{
			stream.Position = 0L;
			byte[] array = new byte[32];
			int num = IOUtils.ReadFully(stream, array);
			if (num != 32)
			{
				this.AlertShortRead(num);
			}
			if (array[30] == 12)
			{
				this.bigBlockSize = 4096;
			}
			this._data = new byte[this.bigBlockSize];
			Array.Copy(array, 0, this._data, 0, array.Length);
			int num2 = IOUtils.ReadFully(stream, this._data, array.Length, this._data.Length - array.Length);
			if (num2 + num != this.bigBlockSize)
			{
				this.AlertShortRead(num2);
			}
			long @long = LittleEndian.GetLong(this._data, 0);
			if (@long == -2226271756974174256L)
			{
				this._bat_count = LittleEndian.GetInt(this._data, 44);
				this._property_start = LittleEndian.GetInt(this._data, 48);
				this._sbat_start = LittleEndian.GetInt(this._data, 60);
				this._xbat_start = LittleEndian.GetInt(this._data, 68);
				this._xbat_count = LittleEndian.GetInt(this._data, 72);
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
			throw new IOException(string.Concat(new object[]
			{
				"Invalid header signature; Read ",
				@long,
				", expected ",
				-2226271756974174256L
			}));
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00008EEC File Offset: 0x000070EC
		private void AlertShortRead(int Read)
		{
			if (Read == -1)
			{
				Read = 0;
			}
			string text = " byte" + ((Read == 1) ? "" : "s");
			throw new IOException(string.Concat(new object[]
			{
				"Unable to Read entire header; ",
				Read,
				text,
				" Read; expected ",
				this.bigBlockSize,
				" bytes"
			}));
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00008F60 File Offset: 0x00007160
		public int PropertyStart
		{
			get
			{
				return this._property_start;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00008F68 File Offset: 0x00007168
		public int SBATStart
		{
			get
			{
				return this._sbat_start;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00008F70 File Offset: 0x00007170
		public int BATCount
		{
			get
			{
				return this._bat_count;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00008F78 File Offset: 0x00007178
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

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00008FB1 File Offset: 0x000071B1
		public int XBATCount
		{
			get
			{
				return this._xbat_count;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00008FB9 File Offset: 0x000071B9
		public int XBATIndex
		{
			get
			{
				return this._xbat_start;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00008FC1 File Offset: 0x000071C1
		public int BigBlockSize
		{
			get
			{
				return this.bigBlockSize;
			}
		}

		// Token: 0x040001A1 RID: 417
		private int bigBlockSize = 512;

		// Token: 0x040001A2 RID: 418
		private int _bat_count;

		// Token: 0x040001A3 RID: 419
		private int _property_start;

		// Token: 0x040001A4 RID: 420
		private int _sbat_start;

		// Token: 0x040001A5 RID: 421
		private int _xbat_start;

		// Token: 0x040001A6 RID: 422
		private int _xbat_count;

		// Token: 0x040001A7 RID: 423
		private byte[] _data;
	}
}
