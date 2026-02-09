using System;
using System.IO;
using NPOI.HSSF;
using NPOI.POIFS.Common;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.POIFS.Storage
{
	// Token: 0x02000212 RID: 530
	public class HeaderBlock : HeaderBlockConstants
	{
		// Token: 0x06001399 RID: 5017 RVA: 0x00046BAC File Offset: 0x00044DAC
		public HeaderBlock(Stream stream)
		{
			try
			{
				stream.Position = 0L;
				this.PrivateHeaderBlock(HeaderBlock.ReadFirst512(stream));
				if (this.bigBlockSize.GetBigBlockSize() != 512)
				{
					int num = this.bigBlockSize.GetBigBlockSize() - 512;
					byte[] b = new byte[num];
					IOUtils.ReadFully(stream, b);
				}
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00046C1C File Offset: 0x00044E1C
		public HeaderBlock(ByteBuffer buffer) : this(IOUtils.ToByteArray(buffer, 512))
		{
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x00046C30 File Offset: 0x00044E30
		public HeaderBlock(byte[] buffer)
		{
			try
			{
				this.PrivateHeaderBlock(buffer);
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00046C60 File Offset: 0x00044E60
		public void PrivateHeaderBlock(byte[] data)
		{
			this._data = data;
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
				return;
			}
			byte[] ooxml_FILE_HEADER = POIFSConstants.OOXML_FILE_HEADER;
			if (this._data[0] == ooxml_FILE_HEADER[0] && this._data[1] == ooxml_FILE_HEADER[1] && this._data[2] == ooxml_FILE_HEADER[2] && this._data[3] == ooxml_FILE_HEADER[3])
			{
				throw new OfficeXmlFileException("The supplied data appears to be in the Office 2007+ XML. You are calling the part of POI that deals with OLE2 Office Documents. You need to call a different part of POI to process this data (eg XSSF instead of HSSF)");
			}
			if (this._data[0] == 9 && this._data[1] == 0 && this._data[2] == 4 && this._data[3] == 0 && this._data[4] == 0 && this._data[5] == 0 && (this._data[6] == 16 || this._data[6] == 32 || this._data[6] == 64) && this._data[7] == 0)
			{
				throw new OldExcelFormatException("The supplied data appears to be in BIFF2 format. HSSF only supports the BIFF8 format, try OldExcelExtractor");
			}
			if (this._data[0] == 9 && this._data[1] == 2 && this._data[2] == 6 && this._data[3] == 0 && this._data[4] == 0 && this._data[5] == 0 && (this._data[6] == 16 || this._data[6] == 32 || this._data[6] == 64) && this._data[7] == 0)
			{
				throw new OldExcelFormatException("The supplied data appears to be in BIFF3 format. HSSF only supports the BIFF8 format, try OldExcelExtractor");
			}
			if (this._data[0] == 9 && this._data[1] == 4 && this._data[2] == 6 && this._data[3] == 0 && this._data[4] == 0 && this._data[5] == 0 && (((this._data[6] == 16 || this._data[6] == 32 || this._data[6] == 64) && this._data[7] == 0) || (this._data[6] == 0 && this._data[7] == 1)))
			{
				throw new OldExcelFormatException("The supplied data appears to be in BIFF4 format. HSSF only supports the BIFF8 format, try OldExcelExtractor");
			}
			throw new NotOLE2FileException(string.Concat(new string[]
			{
				"Invalid header signature; read ",
				HeaderBlock.LongToHex(@long),
				", expected ",
				HeaderBlock.LongToHex(-2226271756974174256L),
				" - Your file appears not to be a valid OLE2 document"
			}));
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00046F84 File Offset: 0x00045184
		public HeaderBlock(POIFSBigBlockSize bigBlockSize)
		{
			this.bigBlockSize = bigBlockSize;
			this._data = new byte[512];
			for (int i = 0; i < this._data.Length; i++)
			{
				this._data[i] = HeaderBlock._default_value;
			}
			new LongField(0, -2226271756974174256L, this._data);
			new IntegerField(8, 0, this._data);
			new IntegerField(12, 0, this._data);
			new IntegerField(16, 0, this._data);
			new IntegerField(20, 0, this._data);
			new ShortField(24, 59, ref this._data);
			new ShortField(26, 3, ref this._data);
			new ShortField(28, -2, ref this._data);
			new ShortField(30, bigBlockSize.GetHeaderValue(), ref this._data);
			new IntegerField(32, 6, this._data);
			new IntegerField(36, 0, this._data);
			new IntegerField(40, 0, this._data);
			new IntegerField(52, 0, this._data);
			new IntegerField(56, 4096, this._data);
			this._bat_count = 0;
			this._sbat_count = 0;
			this._xbat_count = 0;
			this._property_start = -2;
			this._sbat_start = -2;
			this._xbat_start = -2;
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x000470E0 File Offset: 0x000452E0
		private static byte[] ReadFirst512(Stream stream)
		{
			byte[] array = new byte[512];
			int num = IOUtils.ReadFully(stream, array);
			if (num != 512)
			{
				HeaderBlock.AlertShortRead(num, 512);
			}
			return array;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00047115 File Offset: 0x00045315
		private static string LongToHex(long value)
		{
			return new string(HexDump.LongToHex(value));
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00047124 File Offset: 0x00045324
		private static IOException AlertShortRead(int read, int expectedReadSize)
		{
			if (read < 0)
			{
				read = 0;
			}
			string text = " byte" + ((read == 1) ? "" : "s");
			return new IOException(string.Concat(new object[]
			{
				"Unable to Read entire header; ",
				read,
				text,
				" Read; expected ",
				expectedReadSize,
				" bytes"
			}));
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00047193 File Offset: 0x00045393
		// (set) Token: 0x060013A2 RID: 5026 RVA: 0x0004719B File Offset: 0x0004539B
		public int PropertyStart
		{
			get
			{
				return this._property_start;
			}
			set
			{
				this._property_start = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x000471A4 File Offset: 0x000453A4
		// (set) Token: 0x060013A4 RID: 5028 RVA: 0x000471AC File Offset: 0x000453AC
		public int SBATStart
		{
			get
			{
				return this._sbat_start;
			}
			set
			{
				this._sbat_start = value;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x000471B5 File Offset: 0x000453B5
		// (set) Token: 0x060013A6 RID: 5030 RVA: 0x000471BD File Offset: 0x000453BD
		public int SBATCount
		{
			get
			{
				return this._sbat_count;
			}
			set
			{
				this._sbat_count = value;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x000471C6 File Offset: 0x000453C6
		// (set) Token: 0x060013A8 RID: 5032 RVA: 0x000471CE File Offset: 0x000453CE
		public int SBATBlockCount
		{
			get
			{
				return this._sbat_count;
			}
			set
			{
				this._sbat_count = value;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x000471D7 File Offset: 0x000453D7
		// (set) Token: 0x060013AA RID: 5034 RVA: 0x000471DF File Offset: 0x000453DF
		public int BATCount
		{
			get
			{
				return this._bat_count;
			}
			set
			{
				this._bat_count = value;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x000471E8 File Offset: 0x000453E8
		// (set) Token: 0x060013AC RID: 5036 RVA: 0x00047230 File Offset: 0x00045430
		public int[] BATArray
		{
			get
			{
				int[] array = new int[Math.Min(this._bat_count, 109)];
				int num = 76;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = LittleEndian.GetInt(this._data, num);
					num += 4;
				}
				return array;
			}
			set
			{
				int num = Math.Min(value.Length, 109);
				int num2 = 109 - num;
				int num3 = 76;
				for (int i = 0; i < num; i++)
				{
					LittleEndian.PutInt(this._data, num3, value[i]);
					num3 += 4;
				}
				for (int j = 0; j < num2; j++)
				{
					LittleEndian.PutInt(this._data, num3, -1);
					num3 += 4;
				}
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x00047290 File Offset: 0x00045490
		// (set) Token: 0x060013AE RID: 5038 RVA: 0x00047298 File Offset: 0x00045498
		public int XBATCount
		{
			get
			{
				return this._xbat_count;
			}
			set
			{
				this._xbat_count = value;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x000472A1 File Offset: 0x000454A1
		// (set) Token: 0x060013B0 RID: 5040 RVA: 0x000472A9 File Offset: 0x000454A9
		public int XBATIndex
		{
			get
			{
				return this._xbat_start;
			}
			set
			{
				this._xbat_count = value;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (set) Token: 0x060013B1 RID: 5041 RVA: 0x000472B2 File Offset: 0x000454B2
		public int XBATStart
		{
			set
			{
				this._xbat_start = value;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x000472BB File Offset: 0x000454BB
		public POIFSBigBlockSize BigBlockSize
		{
			get
			{
				return this.bigBlockSize;
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000472C4 File Offset: 0x000454C4
		public void WriteData(Stream stream)
		{
			try
			{
				new IntegerField(44, this._bat_count, this._data);
				new IntegerField(48, this._property_start, this._data);
				new IntegerField(60, this._sbat_start, this._data);
				new IntegerField(64, this._sbat_count, this._data);
				new IntegerField(68, this._xbat_start, this._data);
				new IntegerField(72, this._xbat_count, this._data);
				stream.Write(this._data, 0, 512);
				for (int i = 512; i < this.bigBlockSize.GetBigBlockSize(); i++)
				{
					stream.WriteByte(0);
				}
			}
			catch (IOException ex)
			{
				throw ex;
			}
		}

		// Token: 0x04000AF9 RID: 2809
		private static POILogger logger = POILogFactory.GetLogger(typeof(HeaderBlock));

		// Token: 0x04000AFA RID: 2810
		private POIFSBigBlockSize bigBlockSize;

		// Token: 0x04000AFB RID: 2811
		private int _bat_count;

		// Token: 0x04000AFC RID: 2812
		private int _property_start;

		// Token: 0x04000AFD RID: 2813
		private int _sbat_start;

		// Token: 0x04000AFE RID: 2814
		private int _sbat_count;

		// Token: 0x04000AFF RID: 2815
		private int _xbat_start;

		// Token: 0x04000B00 RID: 2816
		private int _xbat_count;

		// Token: 0x04000B01 RID: 2817
		private byte[] _data;

		// Token: 0x04000B02 RID: 2818
		private static byte _default_value = byte.MaxValue;
	}
}
