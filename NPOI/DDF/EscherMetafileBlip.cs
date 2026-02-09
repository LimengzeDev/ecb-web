using System;
using System.Drawing;
using System.IO;
using System.Text;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200012F RID: 303
	public class EscherMetafileBlip : EscherBlipRecord
	{
		// Token: 0x0600083A RID: 2106 RVA: 0x0001FBC0 File Offset: 0x0001DDC0
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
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
			num2 += this.field_5_cbSave;
			if (this.field_6_fCompression == 0)
			{
				this.field_pictureData = EscherMetafileBlip.InflatePictureData(this.raw_pictureData);
			}
			else
			{
				this.field_pictureData = this.raw_pictureData;
			}
			int num3 = num - num2 + offset + 8;
			if (num3 > 0)
			{
				this.remainingData = new byte[num3];
				Array.Copy(data, num2, this.remainingData, 0, num3);
			}
			return num + 8;
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0001FD50 File Offset: 0x0001DF50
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
			num += this.raw_pictureData.Length;
			if (this.remainingData != null)
			{
				Array.Copy(this.remainingData, 0, data, num, this.remainingData.Length);
				num += this.remainingData.Length;
			}
			listener.AfterRecordSerialize(offset + this.RecordSize, this.RecordId, this.RecordSize, this);
			return this.RecordSize;
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x0001FF04 File Offset: 0x0001E104
		private static byte[] InflatePictureData(byte[] data)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(data))
			{
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					try
					{
						Inflater inf = new Inflater(false);
						InflaterInputStream inflaterInputStream = new InflaterInputStream(memoryStream, inf);
						byte[] array = new byte[4096];
						int count;
						while ((count = inflaterInputStream.Read(array, 0, array.Length)) > 0)
						{
							memoryStream2.Write(array, 0, count);
						}
						result = memoryStream2.ToArray();
					}
					catch (IOException exception)
					{
						EscherMetafileBlip.log.Log(5, "Possibly corrupt compression or non-compressed data", exception);
						result = data;
					}
				}
			}
			return result;
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		public override int RecordSize
		{
			get
			{
				int num = 58 + this.raw_pictureData.Length;
				if (this.remainingData != null)
				{
					num += this.remainingData.Length;
				}
				if ((this.Options ^ this.Signature) == 16)
				{
					num += this.field_2_UID.Length;
				}
				return num;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x00020005 File Offset: 0x0001E205
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x0002000D File Offset: 0x0001E20D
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

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00020016 File Offset: 0x0001E216
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x0002001E File Offset: 0x0001E21E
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

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x00020027 File Offset: 0x0001E227
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x0002002F File Offset: 0x0001E22F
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

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00020038 File Offset: 0x0001E238
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x00020068 File Offset: 0x0001E268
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

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x000200B9 File Offset: 0x0001E2B9
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x000200CC File Offset: 0x0001E2CC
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

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x000200E8 File Offset: 0x0001E2E8
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x000200F0 File Offset: 0x0001E2F0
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

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000200F9 File Offset: 0x0001E2F9
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00020104 File Offset: 0x0001E304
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

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00020117 File Offset: 0x0001E317
		public byte[] RemainingData
		{
			get
			{
				return this.remainingData;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00020120 File Offset: 0x0001E320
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
					text,
					(this.remainingData == null) ? null : ("\n Remaining Data: " + HexDump.ToHex(this.remainingData, 32))
				});
			}
			return result;
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0002037C File Offset: 0x0001E57C
		public override string ToXml(string tab)
		{
			string value = "";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<UID>0x").Append(HexDump.ToHex(this.field_1_UID) + '\n' + ((this.field_2_UID == null) ? "" : ("  UID2: 0x" + HexDump.ToHex(this.field_2_UID) + '\n'))).Append("</UID>\n").Append(tab).Append("\t").Append("<UncompressedSize>0x").Append(HexDump.ToHex(this.field_2_cb)).Append("</UncompressedSize>\n").Append(tab).Append("\t").Append("<Bounds>").Append(this.Bounds).Append("</Bounds>\n").Append(tab).Append("\t").Append("<SizeInEMU>").Append(this.SizeEMU).Append("</SizeInEMU>\n").Append(tab).Append("\t").Append("<CompressedSize>0x").Append(HexDump.ToHex(this.field_5_cbSave)).Append("</CompressedSize>\n").Append(tab).Append("\t").Append("<Compression>0x").Append(HexDump.ToHex(this.field_6_fCompression)).Append("</Compression>\n").Append(tab).Append("\t").Append("<Filter>0x").Append(HexDump.ToHex(this.field_7_fFilter)).Append("</Filter>\n").Append(tab).Append("\t").Append("<ExtraData>").Append(value).Append("</ExtraData>\n").Append(tab).Append("\t").Append("<RemainingData>0x").Append(HexDump.ToHex(this.remainingData, 32)).Append("</RemainingData>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0002060C File Offset: 0x0001E80C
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
					EscherMetafileBlip.log.Log(5, "Unknown metafile: " + this.RecordId);
					break;
				}
				return result;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00020678 File Offset: 0x0001E878
		public void SetPictureData(byte[] pictureData)
		{
			base.PictureData = pictureData;
			this.UncompressedSize = pictureData.Length;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				DeflaterOutputStream deflaterOutputStream = new DeflaterOutputStream(memoryStream);
				deflaterOutputStream.Write(pictureData, 0, pictureData.Length);
				deflaterOutputStream.Close();
				this.raw_pictureData = memoryStream.ToArray();
			}
			catch (IOException ex)
			{
				throw new RuntimeException("Can't compress metafile picture data", ex);
			}
			this.CompressedSize = this.raw_pictureData.Length;
			this.IsCompressed = true;
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x000206F4 File Offset: 0x0001E8F4
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x000206FC File Offset: 0x0001E8FC
		public byte Filter
		{
			get
			{
				return this.field_7_fFilter;
			}
			set
			{
				this.field_7_fFilter = value;
			}
		}

		// Token: 0x04000520 RID: 1312
		public const short RECORD_ID_EMF = -4070;

		// Token: 0x04000521 RID: 1313
		public const short RECORD_ID_WMF = -4069;

		// Token: 0x04000522 RID: 1314
		public const short RECORD_ID_PICT = -4068;

		// Token: 0x04000523 RID: 1315
		public const short SIGNATURE_EMF = 15680;

		// Token: 0x04000524 RID: 1316
		public const short SIGNATURE_WMF = 8544;

		// Token: 0x04000525 RID: 1317
		public const short SIGNATURE_PICT = 21536;

		// Token: 0x04000526 RID: 1318
		private const int HEADER_SIZE = 8;

		// Token: 0x04000527 RID: 1319
		private static POILogger log = POILogFactory.GetLogger(typeof(EscherMetafileBlip));

		// Token: 0x04000528 RID: 1320
		private byte[] field_1_UID;

		// Token: 0x04000529 RID: 1321
		private byte[] field_2_UID;

		// Token: 0x0400052A RID: 1322
		private int field_2_cb;

		// Token: 0x0400052B RID: 1323
		private int field_3_rcBounds_x1;

		// Token: 0x0400052C RID: 1324
		private int field_3_rcBounds_y1;

		// Token: 0x0400052D RID: 1325
		private int field_3_rcBounds_x2;

		// Token: 0x0400052E RID: 1326
		private int field_3_rcBounds_y2;

		// Token: 0x0400052F RID: 1327
		private int field_4_ptSize_w;

		// Token: 0x04000530 RID: 1328
		private int field_4_ptSize_h;

		// Token: 0x04000531 RID: 1329
		private int field_5_cbSave;

		// Token: 0x04000532 RID: 1330
		private byte field_6_fCompression;

		// Token: 0x04000533 RID: 1331
		private byte field_7_fFilter;

		// Token: 0x04000534 RID: 1332
		private byte[] raw_pictureData;

		// Token: 0x04000535 RID: 1333
		private byte[] remainingData;
	}
}
