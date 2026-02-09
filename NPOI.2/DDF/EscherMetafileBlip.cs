using System;
using System.Drawing;
using System.IO;
using Ionic.Zlib;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020003B3 RID: 947
	public class EscherMetafileBlip : EscherBlipRecord
	{
		// Token: 0x0600225E RID: 8798 RVA: 0x00064818 File Offset: 0x00062A18
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			this.field_1_UID = new byte[16];
			Array.Copy(data, num2, this.field_1_UID, 0, 16);
			num2 += 16;
			if ((this.Options ^ this.Signature) == 16)
			{
				this.field_2_UID = new byte[16];
				Array.Copy(data, num2, this.field_2_UID, 0, 16);
				num2 += 16;
			}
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
				this.field_pictureData = EscherMetafileBlip.InflatePictureData(this.raw_pictureData);
			}
			else
			{
				this.field_pictureData = this.raw_pictureData;
			}
			return num + 8;
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x00064978 File Offset: 0x00062B78
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			LittleEndian.PutInt(data, num, this.RecordSize - 8);
			num += 4;
			Array.Copy(this.field_1_UID, 0, data, num, this.field_1_UID.Length);
			num += this.field_1_UID.Length;
			if ((this.Options ^ this.Signature) == 16)
			{
				Array.Copy(this.field_2_UID, 0, data, num, this.field_2_UID.Length);
				num += this.field_2_UID.Length;
			}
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
			return this.RecordSize;
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x00064AF8 File Offset: 0x00062CF8
		private static byte[] InflatePictureData(byte[] data)
		{
			MemoryStream memoryStream = null;
			MemoryStream memoryStream2 = null;
			byte[] result;
			try
			{
				memoryStream = new MemoryStream(data);
				memoryStream2 = new MemoryStream();
				ZlibStream zlibStream = new ZlibStream(memoryStream, CompressionMode.Decompress, true);
				byte[] array = new byte[4096];
				int count;
				while ((count = zlibStream.Read(array, 0, array.Length)) > 0)
				{
					memoryStream2.Write(array, 0, count);
				}
				result = memoryStream2.ToArray();
			}
			catch (IOException exception)
			{
				EscherMetafileBlip.log.Log(POILogger.WARN, "Possibly corrupt compression or non-compressed data", exception);
				result = data;
			}
			finally
			{
				if (memoryStream != null)
				{
					memoryStream.Close();
				}
				if (memoryStream2 != null)
				{
					memoryStream2.Close();
				}
			}
			return result;
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x00064BA4 File Offset: 0x00062DA4
		public override int RecordSize
		{
			get
			{
				int num = 58 + this.raw_pictureData.Length;
				if ((this.Options ^ this.Signature) == 16)
				{
					num += this.field_2_UID.Length;
				}
				return num;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x00064BDA File Offset: 0x00062DDA
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x00064BE2 File Offset: 0x00062DE2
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

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x00064BEB File Offset: 0x00062DEB
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x00064BF3 File Offset: 0x00062DF3
		public byte[] PrimaryUID
		{
			get
			{
				return this.field_2_UID;
			}
			set
			{
				this.field_2_UID = value;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x00064BFC File Offset: 0x00062DFC
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x00064C04 File Offset: 0x00062E04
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

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x00064C0D File Offset: 0x00062E0D
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x00064C3C File Offset: 0x00062E3C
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

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x00064C8D File Offset: 0x00062E8D
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x00064CA0 File Offset: 0x00062EA0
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

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x00064CBC File Offset: 0x00062EBC
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x00064CC4 File Offset: 0x00062EC4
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

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x00064CCD File Offset: 0x00062ECD
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x00064CD8 File Offset: 0x00062ED8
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

		// Token: 0x06002270 RID: 8816 RVA: 0x00064CEC File Offset: 0x00062EEC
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
				(this.field_2_UID == null) ? "" : ("  UID2: 0x" + HexDump.ToHex(this.field_2_UID) + newLine),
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

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06002271 RID: 8817 RVA: 0x00064EC0 File Offset: 0x000630C0
		public short Signature
		{
			get
			{
				short result = 0;
				switch (this.RecordId)
				{
				case -4070:
					result = 15680;
					break;
				case -4069:
					result = 8544;
					break;
				case -4068:
					result = 21536;
					break;
				default:
					EscherMetafileBlip.log.Log(POILogger.WARN, "Unknown metafile: " + this.RecordId);
					break;
				}
				return result;
			}
		}

		// Token: 0x04001032 RID: 4146
		public const short RECORD_ID_EMF = -4070;

		// Token: 0x04001033 RID: 4147
		public const short RECORD_ID_WMF = -4069;

		// Token: 0x04001034 RID: 4148
		public const short RECORD_ID_PICT = -4068;

		// Token: 0x04001035 RID: 4149
		public const short SIGNATURE_EMF = 15680;

		// Token: 0x04001036 RID: 4150
		public const short SIGNATURE_WMF = 8544;

		// Token: 0x04001037 RID: 4151
		public const short SIGNATURE_PICT = 21536;

		// Token: 0x04001038 RID: 4152
		private const int HEADER_SIZE = 8;

		// Token: 0x04001039 RID: 4153
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherMetafileBlip));

		// Token: 0x0400103A RID: 4154
		private byte[] field_1_UID;

		// Token: 0x0400103B RID: 4155
		private byte[] field_2_UID;

		// Token: 0x0400103C RID: 4156
		private int field_2_cb;

		// Token: 0x0400103D RID: 4157
		private int field_3_rcBounds_x1;

		// Token: 0x0400103E RID: 4158
		private int field_3_rcBounds_y1;

		// Token: 0x0400103F RID: 4159
		private int field_3_rcBounds_x2;

		// Token: 0x04001040 RID: 4160
		private int field_3_rcBounds_y2;

		// Token: 0x04001041 RID: 4161
		private int field_4_ptSize_w;

		// Token: 0x04001042 RID: 4162
		private int field_4_ptSize_h;

		// Token: 0x04001043 RID: 4163
		private int field_5_cbSave;

		// Token: 0x04001044 RID: 4164
		private byte field_6_fCompression;

		// Token: 0x04001045 RID: 4165
		private byte field_7_fFilter;

		// Token: 0x04001046 RID: 4166
		private byte[] raw_pictureData;
	}
}
