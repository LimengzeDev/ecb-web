using System;
using System.Drawing;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000131 RID: 305
	public class EscherPictBlip : EscherBlipRecord
	{
		// Token: 0x0600085C RID: 2140 RVA: 0x00020868 File Offset: 0x0001EA68
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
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
			return num + 8;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00020998 File Offset: 0x0001EB98
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			int num = offset + 2;
			LittleEndian.PutShort(data, num, this.RecordId);
			num += 2;
			LittleEndian.PutInt(data, 0, this.RecordSize - 8);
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
			return 25 + this.raw_pictureData.Length;
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00020AE0 File Offset: 0x0001ECE0
		private static byte[] InflatePictureData(byte[] data)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					using (MemoryStream memoryStream2 = new MemoryStream(data))
					{
						Inflater inf = new Inflater(false);
						using (InflaterInputStream inflaterInputStream = new InflaterInputStream(memoryStream2, inf))
						{
							byte[] array = new byte[4096];
							int count;
							while ((count = inflaterInputStream.Read(array, 0, array.Length)) > 0)
							{
								memoryStream.Write(array, 0, count);
							}
							result = memoryStream.ToArray();
						}
					}
				}
				catch (IOException exception)
				{
					EscherPictBlip.log.Log(3, "Possibly corrupt compression or non-compressed data", exception);
					result = data;
				}
			}
			return result;
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00020BAC File Offset: 0x0001EDAC
		public override int RecordSize
		{
			get
			{
				return 58 + this.raw_pictureData.Length;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00020BB9 File Offset: 0x0001EDB9
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x00020BC1 File Offset: 0x0001EDC1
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00020BCA File Offset: 0x0001EDCA
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x00020BD2 File Offset: 0x0001EDD2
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00020BDB File Offset: 0x0001EDDB
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00020C08 File Offset: 0x0001EE08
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00020C59 File Offset: 0x0001EE59
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00020C6C File Offset: 0x0001EE6C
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00020C88 File Offset: 0x0001EE88
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00020C90 File Offset: 0x0001EE90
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

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00020C99 File Offset: 0x0001EE99
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x00020CA4 File Offset: 0x0001EEA4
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

		// Token: 0x0600086C RID: 2156 RVA: 0x00020CB8 File Offset: 0x0001EEB8
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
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
				result = string.Concat(new object[]
				{
					base.GetType().Name,
					":",
					newLine,
					"  RecordId: 0x",
					HexDump.ToHex(this.RecordId),
					newLine,
					"  Version: 0x",
					HexDump.ToHex(this.Version),
					'\n',
					"  Instance: 0x",
					HexDump.ToHex(this.Instance),
					'\n',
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
			return result;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00020EC0 File Offset: 0x0001F0C0
		public override string ToXml(string tab)
		{
			string value = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<UID>0x").Append(HexDump.ToHex(this.field_1_UID)).Append("</UID>\n").Append(tab).Append("\t").Append("<UncompressedSize>0x").Append(HexDump.ToHex(this.field_2_cb)).Append("</UncompressedSize>\n").Append(tab).Append("\t").Append("<Bounds>").Append(this.Bounds).Append("</Bounds>\n").Append(tab).Append("\t").Append("<SizeInEMU>").Append(this.SizeEMU).Append("</SizeInEMU>\n").Append(tab).Append("\t").Append("<CompressedSize>0x").Append(HexDump.ToHex(this.field_5_cbSave)).Append("</CompressedSize>\n").Append(tab).Append("\t").Append("<Compression>0x").Append(HexDump.ToHex(this.field_6_fCompression)).Append("</Compression>\n").Append(tab).Append("\t").Append("<Filter>0x").Append(HexDump.ToHex(this.field_7_fFilter)).Append("</Filter>\n").Append(tab).Append("\t").Append("<ExtraData>").Append(value).Append("</ExtraData>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x04000538 RID: 1336
		public const short RECORD_ID_EMF = -4070;

		// Token: 0x04000539 RID: 1337
		public const short RECORD_ID_WMF = -4069;

		// Token: 0x0400053A RID: 1338
		public const short RECORD_ID_PICT = -4068;

		// Token: 0x0400053B RID: 1339
		private const int HEADER_SIZE = 8;

		// Token: 0x0400053C RID: 1340
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherPictBlip));

		// Token: 0x0400053D RID: 1341
		private byte[] field_1_UID;

		// Token: 0x0400053E RID: 1342
		private int field_2_cb;

		// Token: 0x0400053F RID: 1343
		private int field_3_rcBounds_x1;

		// Token: 0x04000540 RID: 1344
		private int field_3_rcBounds_y1;

		// Token: 0x04000541 RID: 1345
		private int field_3_rcBounds_x2;

		// Token: 0x04000542 RID: 1346
		private int field_3_rcBounds_y2;

		// Token: 0x04000543 RID: 1347
		private int field_4_ptSize_w;

		// Token: 0x04000544 RID: 1348
		private int field_4_ptSize_h;

		// Token: 0x04000545 RID: 1349
		private int field_5_cbSave;

		// Token: 0x04000546 RID: 1350
		private byte field_6_fCompression;

		// Token: 0x04000547 RID: 1351
		private byte field_7_fFilter;

		// Token: 0x04000548 RID: 1352
		private byte[] raw_pictureData;
	}
}
