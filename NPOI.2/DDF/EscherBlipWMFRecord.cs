using System;
using System.IO;
using Ionic.Zlib;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000373 RID: 883
	public class EscherBlipWMFRecord : EscherBlipRecord
	{
		// Token: 0x0600208C RID: 8332 RVA: 0x0005E808 File Offset: 0x0005CA08
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			int num3 = 0;
			this.field_1_secondaryUID = new byte[16];
			Array.Copy(data, num2 + num3, this.field_1_secondaryUID, 0, 16);
			num3 += 16;
			this.field_2_cacheOfSize = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_3_boundaryTop = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_4_boundaryLeft = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_5_boundaryWidth = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_6_boundaryHeight = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_7_width = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_8_height = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_9_cacheOfSavedSize = LittleEndian.GetInt(data, num2 + num3);
			num3 += 4;
			this.field_10_compressionFlag = data[num2 + num3];
			num3++;
			this.field_11_filter = data[num2 + num3];
			num3++;
			int num4 = num - num3;
			this.field_12_data = new byte[num4];
			Array.Copy(data, num2 + num3, this.field_12_data, 0, num4);
			num3 += num4;
			return 8 + num3;
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x0005E928 File Offset: 0x0005CB28
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			int value = this.field_12_data.Length + 36;
			LittleEndian.PutInt(data, offset + 4, value);
			int num = offset + 8;
			Array.Copy(this.field_1_secondaryUID, 0, data, num, 16);
			num += 16;
			LittleEndian.PutInt(data, num, this.field_2_cacheOfSize);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_boundaryTop);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_boundaryLeft);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_5_boundaryWidth);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_6_boundaryHeight);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_7_width);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_8_height);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_9_cacheOfSavedSize);
			num += 4;
			data[num++] = this.field_10_compressionFlag;
			data[num++] = this.field_11_filter;
			Array.Copy(this.field_12_data, 0, data, num, this.field_12_data.Length);
			num += this.field_12_data.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x0600208E RID: 8334 RVA: 0x0005EA65 File Offset: 0x0005CC65
		public override int RecordSize
		{
			get
			{
				return 58 + this.field_12_data.Length;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x0600208F RID: 8335 RVA: 0x0005EA72 File Offset: 0x0005CC72
		public override string RecordName
		{
			get
			{
				return "Blip";
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06002090 RID: 8336 RVA: 0x0005EA79 File Offset: 0x0005CC79
		// (set) Token: 0x06002091 RID: 8337 RVA: 0x0005EA81 File Offset: 0x0005CC81
		public byte[] SecondaryUID
		{
			get
			{
				return this.field_1_secondaryUID;
			}
			set
			{
				this.field_1_secondaryUID = value;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002092 RID: 8338 RVA: 0x0005EA8A File Offset: 0x0005CC8A
		// (set) Token: 0x06002093 RID: 8339 RVA: 0x0005EA92 File Offset: 0x0005CC92
		public int CacheOfSize
		{
			get
			{
				return this.field_2_cacheOfSize;
			}
			set
			{
				this.field_2_cacheOfSize = value;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x0005EA9B File Offset: 0x0005CC9B
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x0005EAA3 File Offset: 0x0005CCA3
		public int BoundaryTop
		{
			get
			{
				return this.field_3_boundaryTop;
			}
			set
			{
				this.field_3_boundaryTop = value;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002096 RID: 8342 RVA: 0x0005EAAC File Offset: 0x0005CCAC
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x0005EAB4 File Offset: 0x0005CCB4
		public int BoundaryLeft
		{
			get
			{
				return this.field_4_boundaryLeft;
			}
			set
			{
				this.field_4_boundaryLeft = value;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x0005EABD File Offset: 0x0005CCBD
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0005EAC5 File Offset: 0x0005CCC5
		public int BoundaryWidth
		{
			get
			{
				return this.field_5_boundaryWidth;
			}
			set
			{
				this.field_5_boundaryWidth = value;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x0005EACE File Offset: 0x0005CCCE
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x0005EAD6 File Offset: 0x0005CCD6
		public int BoundaryHeight
		{
			get
			{
				return this.field_6_boundaryHeight;
			}
			set
			{
				this.field_6_boundaryHeight = value;
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x0005EADF File Offset: 0x0005CCDF
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x0005EAE7 File Offset: 0x0005CCE7
		public int Width
		{
			get
			{
				return this.field_7_width;
			}
			set
			{
				this.field_7_width = value;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0005EAF0 File Offset: 0x0005CCF0
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x0005EAF8 File Offset: 0x0005CCF8
		public int Height
		{
			get
			{
				return this.field_8_height;
			}
			set
			{
				this.field_8_height = value;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0005EB01 File Offset: 0x0005CD01
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x0005EB09 File Offset: 0x0005CD09
		public int CacheOfSavedSize
		{
			get
			{
				return this.field_9_cacheOfSavedSize;
			}
			set
			{
				this.field_9_cacheOfSavedSize = value;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0005EB12 File Offset: 0x0005CD12
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x0005EB1A File Offset: 0x0005CD1A
		public byte CompressionFlag
		{
			get
			{
				return this.field_10_compressionFlag;
			}
			set
			{
				this.field_10_compressionFlag = value;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0005EB23 File Offset: 0x0005CD23
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x0005EB2B File Offset: 0x0005CD2B
		public byte Filter
		{
			get
			{
				return this.field_11_filter;
			}
			set
			{
				this.field_11_filter = value;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x0005EB34 File Offset: 0x0005CD34
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x0005EB3C File Offset: 0x0005CD3C
		public byte[] Data
		{
			get
			{
				return this.field_12_data;
			}
			set
			{
				this.field_12_data = value;
			}
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x0005EB48 File Offset: 0x0005CD48
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				HexDump.Dump(this.field_12_data, 0L, memoryStream, 0);
				memoryStream.ToString();
			}
			catch (Exception ex)
			{
				ex.ToString();
			}
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(this.RecordId),
				newLine,
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  Secondary UID: ",
				HexDump.ToHex(this.field_1_secondaryUID),
				newLine,
				"  CacheOfSize: ",
				this.field_2_cacheOfSize,
				newLine,
				"  BoundaryTop: ",
				this.field_3_boundaryTop,
				newLine,
				"  BoundaryLeft: ",
				this.field_4_boundaryLeft,
				newLine,
				"  BoundaryWidth: ",
				this.field_5_boundaryWidth,
				newLine,
				"  BoundaryHeight: ",
				this.field_6_boundaryHeight,
				newLine,
				"  X: ",
				this.field_7_width,
				newLine,
				"  Y: ",
				this.field_8_height,
				newLine,
				"  CacheOfSavedSize: ",
				this.field_9_cacheOfSavedSize,
				newLine,
				"  CompressionFlag: ",
				this.field_10_compressionFlag,
				newLine,
				"  Filter: ",
				this.field_11_filter,
				newLine
			});
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x0005ED30 File Offset: 0x0005CF30
		public static byte[] Compress(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream();
			ZlibStream zlibStream = new ZlibStream(memoryStream, CompressionMode.Compress);
			byte[] result;
			try
			{
				zlibStream.Write(data, 0, data.Length);
				result = memoryStream.ToArray();
			}
			catch (IOException ex)
			{
				throw new RecordFormatException(ex.ToString());
			}
			finally
			{
				memoryStream.Close();
				if (zlibStream != null)
				{
					zlibStream.Close();
				}
			}
			return result;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x0005ED9C File Offset: 0x0005CF9C
		public static byte[] Decompress(byte[] data, int pos, int Length)
		{
			byte[] array = new byte[Length];
			Array.Copy(data, pos + 50, array, 0, Length);
			ZlibStream zlibStream = new ZlibStream(new MemoryStream(array), CompressionMode.Decompress);
			MemoryStream memoryStream = new MemoryStream();
			byte[] result;
			try
			{
				int num;
				while ((num = zlibStream.ReadByte()) != -1)
				{
					memoryStream.WriteByte((byte)num);
				}
				result = memoryStream.ToArray();
			}
			catch (IOException ex)
			{
				throw new RecordFormatException(ex.ToString());
			}
			finally
			{
				memoryStream.Close();
				if (zlibStream != null)
				{
					zlibStream.Close();
				}
			}
			return result;
		}

		// Token: 0x04000FA4 RID: 4004
		public new const string RECORD_DESCRIPTION = "msofbtBlip";

		// Token: 0x04000FA5 RID: 4005
		private const int HEADER_SIZE = 8;

		// Token: 0x04000FA6 RID: 4006
		private byte[] field_1_secondaryUID;

		// Token: 0x04000FA7 RID: 4007
		private int field_2_cacheOfSize;

		// Token: 0x04000FA8 RID: 4008
		private int field_3_boundaryTop;

		// Token: 0x04000FA9 RID: 4009
		private int field_4_boundaryLeft;

		// Token: 0x04000FAA RID: 4010
		private int field_5_boundaryWidth;

		// Token: 0x04000FAB RID: 4011
		private int field_6_boundaryHeight;

		// Token: 0x04000FAC RID: 4012
		private int field_7_width;

		// Token: 0x04000FAD RID: 4013
		private int field_8_height;

		// Token: 0x04000FAE RID: 4014
		private int field_9_cacheOfSavedSize;

		// Token: 0x04000FAF RID: 4015
		private byte field_10_compressionFlag;

		// Token: 0x04000FB0 RID: 4016
		private byte field_11_filter;

		// Token: 0x04000FB1 RID: 4017
		private byte[] field_12_data;
	}
}
