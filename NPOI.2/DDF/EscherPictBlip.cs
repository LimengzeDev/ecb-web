using System;
using System.Drawing;
using System.IO;
using Ionic.Zlib;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000156 RID: 342
	public class EscherPictBlip : EscherBlipRecord
	{
		// Token: 0x06000CBF RID: 3263 RVA: 0x0001FC14 File Offset: 0x0001DE14
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + EscherPictBlip.HEADER_SIZE;
			this.field_1_UID = new byte[16];
			Array.Copy(data, num2, this.field_1_UID, 0, 16);
			num2 += 16;
			this.field_2_cb = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_3_rcBounds_x1 = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_3_rcBounds_y1 = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_3_rcBounds_x2 = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_3_rcBounds_y2 = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_4_ptSize_w = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_4_ptSize_h = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_5_cbSave = LittleEndian.GetInt(data, num2);
			num2 += 4;
			this.field_6_fCompression = data[num2];
			num2++;
			this.field_7_fFilter = data[num2];
			num2++;
			this.raw_pictureData = new byte[this.field_5_cbSave];
			Array.Copy(data, num2, this.raw_pictureData, 0, this.field_5_cbSave);
			if (this.field_6_fCompression == 0)
			{
				this.field_pictureData = EscherPictBlip.InflatePictureData(this.raw_pictureData);
			}
			else
			{
				this.field_pictureData = this.raw_pictureData;
			}
			return num + EscherPictBlip.HEADER_SIZE;
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0001FD4C File Offset: 0x0001DF4C
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			LittleEndian.PutInt(data, this.RecordSize - EscherPictBlip.HEADER_SIZE);
			num += 4;
			Array.Copy(this.field_1_UID, 0, data, num, 16);
			num += 16;
			LittleEndian.PutInt(data, num, this.field_2_cb);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_rcBounds_x1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_rcBounds_y1);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_rcBounds_x2);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_3_rcBounds_y2);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_ptSize_w);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_4_ptSize_h);
			num += 4;
			LittleEndian.PutInt(data, num, this.field_5_cbSave);
			num += 4;
			data[num] = this.field_6_fCompression;
			num++;
			data[num] = this.field_7_fFilter;
			num++;
			Array.Copy(this.raw_pictureData, 0, data, num, this.raw_pictureData.Length);
			listener.AfterRecordSerialize(offset + this.RecordSize, this.RecordId, this.RecordSize, this);
			return EscherPictBlip.HEADER_SIZE + 16 + 1 + this.raw_pictureData.Length;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0001FE9C File Offset: 0x0001E09C
		private static byte[] InflatePictureData(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream();
			ZlibStream zlibStream = null;
			byte[] result;
			try
			{
				zlibStream = new ZlibStream(new MemoryStream(data), CompressionMode.Decompress);
				byte[] array = new byte[4096];
				int count;
				while ((count = zlibStream.Read(array, 0, array.Length)) > 0)
				{
					memoryStream.Write(array, 0, count);
				}
				result = memoryStream.ToArray();
			}
			catch (IOException exception)
			{
				EscherPictBlip.log.Log(POILogger.INFO, "Possibly corrupt compression or non-compressed data", exception);
				result = data;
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0001FF3C File Offset: 0x0001E13C
		public override int RecordSize
		{
			get
			{
				return 58 + this.raw_pictureData.Length;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0001FF49 File Offset: 0x0001E149
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x0001FF51 File Offset: 0x0001E151
		public byte[] UID
		{
			get
			{
				return this.field_1_UID;
			}
			set
			{
				this.field_1_UID = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x0001FF5A File Offset: 0x0001E15A
		// (set) Token: 0x06000CC6 RID: 3270 RVA: 0x0001FF62 File Offset: 0x0001E162
		public int UncompressedSize
		{
			get
			{
				return this.field_2_cb;
			}
			set
			{
				this.field_2_cb = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x0001FF6B File Offset: 0x0001E16B
		// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x0001FF98 File Offset: 0x0001E198
		public Rectangle Bounds
		{
			get
			{
				return new Rectangle(this.field_3_rcBounds_x1, this.field_3_rcBounds_y1, this.field_3_rcBounds_x2 - this.field_3_rcBounds_x1, this.field_3_rcBounds_y2 - this.field_3_rcBounds_y1);
			}
			set
			{
				this.field_3_rcBounds_x1 = value.X;
				this.field_3_rcBounds_y1 = value.Y;
				this.field_3_rcBounds_x2 = value.X + value.Width;
				this.field_3_rcBounds_y2 = value.Y + value.Height;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x0001FFE9 File Offset: 0x0001E1E9
		// (set) Token: 0x06000CCA RID: 3274 RVA: 0x0001FFFC File Offset: 0x0001E1FC
		public Size SizeEMU
		{
			get
			{
				return new Size(this.field_4_ptSize_w, this.field_4_ptSize_h);
			}
			set
			{
				this.field_4_ptSize_w = value.Width;
				this.field_4_ptSize_h = value.Height;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x00020018 File Offset: 0x0001E218
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x00020020 File Offset: 0x0001E220
		public int CompressedSize
		{
			get
			{
				return this.field_5_cbSave;
			}
			set
			{
				this.field_5_cbSave = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00020029 File Offset: 0x0001E229
		// (set) Token: 0x06000CCE RID: 3278 RVA: 0x00020034 File Offset: 0x0001E234
		public bool IsCompressed
		{
			get
			{
				return this.field_6_fCompression == 0;
			}
			set
			{
				this.field_6_fCompression = (value ? 0 : 254);
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00020048 File Offset: 0x0001E248
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			string text;
			try
			{
				HexDump.Dump(this.field_pictureData, 0L, memoryStream, 0);
				text = memoryStream.ToString();
			}
			catch (Exception ex)
			{
				text = ex.ToString();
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
				"  UID: 0x",
				HexDump.ToHex(this.field_1_UID),
				newLine,
				"  Uncompressed Size: ",
				HexDump.ToHex(this.field_2_cb),
				newLine,
				"  Bounds: ",
				this.Bounds,
				newLine,
				"  Size in EMU: ",
				this.SizeEMU,
				newLine,
				"  Compressed Size: ",
				HexDump.ToHex(this.field_5_cbSave),
				newLine,
				"  Compression: ",
				HexDump.ToHex(this.field_6_fCompression),
				newLine,
				"  Filter: ",
				HexDump.ToHex(this.field_7_fFilter),
				newLine,
				"  Extra Data:",
				newLine,
				text
			});
		}

		// Token: 0x040004BA RID: 1210
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherPictBlip));

		// Token: 0x040004BB RID: 1211
		public static short RECORD_ID_EMF = -4070;

		// Token: 0x040004BC RID: 1212
		public static short RECORD_ID_WMF = -4069;

		// Token: 0x040004BD RID: 1213
		public static short RECORD_ID_PICT = -4068;

		// Token: 0x040004BE RID: 1214
		private static int HEADER_SIZE = 8;

		// Token: 0x040004BF RID: 1215
		private byte[] field_1_UID;

		// Token: 0x040004C0 RID: 1216
		private int field_2_cb;

		// Token: 0x040004C1 RID: 1217
		private int field_3_rcBounds_x1;

		// Token: 0x040004C2 RID: 1218
		private int field_3_rcBounds_y1;

		// Token: 0x040004C3 RID: 1219
		private int field_3_rcBounds_x2;

		// Token: 0x040004C4 RID: 1220
		private int field_3_rcBounds_y2;

		// Token: 0x040004C5 RID: 1221
		private int field_4_ptSize_w;

		// Token: 0x040004C6 RID: 1222
		private int field_4_ptSize_h;

		// Token: 0x040004C7 RID: 1223
		private int field_5_cbSave;

		// Token: 0x040004C8 RID: 1224
		private byte field_6_fCompression;

		// Token: 0x040004C9 RID: 1225
		private byte field_7_fFilter;

		// Token: 0x040004CA RID: 1226
		private byte[] raw_pictureData;
	}
}
