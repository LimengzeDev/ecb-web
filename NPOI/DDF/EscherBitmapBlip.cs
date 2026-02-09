using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000121 RID: 289
	public class EscherBitmapBlip : EscherBlipRecord
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x0001A9A4 File Offset: 0x00018BA4
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int num2 = offset + 8;
			this.field_1_UID = new byte[16];
			Array.Copy(data, num2, this.field_1_UID, 0, 16);
			num2 += 16;
			this.field_2_marker = data[num2];
			num2++;
			this.field_pictureData = new byte[num - 17];
			Array.Copy(data, num2, this.field_pictureData, 0, this.field_pictureData.Length);
			return num + 8;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0001AA18 File Offset: 0x00018C18
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, this.RecordSize - 8);
			int num = offset + 8;
			Array.Copy(this.field_1_UID, 0, data, num, 16);
			data[num + 16] = this.field_2_marker;
			Array.Copy(this.field_pictureData, 0, data, num + 17, this.field_pictureData.Length);
			listener.AfterRecordSerialize(offset + this.RecordSize, this.RecordId, this.RecordSize, this);
			return 25 + this.field_pictureData.Length;
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0001AABF File Offset: 0x00018CBF
		public override int RecordSize
		{
			get
			{
				return 25 + this.field_pictureData.Length;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0001AACC File Offset: 0x00018CCC
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x0001AAD4 File Offset: 0x00018CD4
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

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0001AADD File Offset: 0x00018CDD
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x0001AAE5 File Offset: 0x00018CE5
		public byte Marker
		{
			get
			{
				return this.field_2_marker;
			}
			set
			{
				this.field_2_marker = value;
			}
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x0001AAF0 File Offset: 0x00018CF0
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
					text = HexDump.ToHex(memoryStream.ToArray());
				}
				catch (Exception ex)
				{
					text = ex.ToString();
				}
				result = string.Concat(new string[]
				{
					base.GetType().Name,
					":",
					newLine,
					"  RecordId: 0x",
					HexDump.ToHex(this.RecordId),
					newLine,
					"  Version: 0x",
					HexDump.ToHex(this.Version),
					newLine,
					"  Instance: 0x",
					HexDump.ToHex(this.Instance),
					newLine,
					"  UID: 0x",
					HexDump.ToHex(this.field_1_UID),
					newLine,
					"  Marker: 0x",
					HexDump.ToHex(this.field_2_marker),
					newLine,
					"  Extra Data:",
					newLine,
					text
				});
			}
			return result;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x0001AC54 File Offset: 0x00018E54
		public override string ToXml(string tab)
		{
			string value;
			try
			{
				value = HexDump.ToHex(this.field_pictureData);
			}
			catch (Exception ex)
			{
				value = ex.ToString();
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<UID>0x").Append(HexDump.ToHex(this.field_1_UID)).Append("</UID>\n").Append(tab).Append("\t").Append("<Marker>0x").Append(HexDump.ToHex(this.field_2_marker)).Append("</Marker>\n").Append(tab).Append("\t").Append("<ExtraData>").Append(value).Append("</ExtraData>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040004D4 RID: 1236
		public const short RECORD_ID_JPEG = -4067;

		// Token: 0x040004D5 RID: 1237
		public const short RECORD_ID_PNG = -4066;

		// Token: 0x040004D6 RID: 1238
		public const short RECORD_ID_DIB = -4065;

		// Token: 0x040004D7 RID: 1239
		private const int HEADER_SIZE = 8;

		// Token: 0x040004D8 RID: 1240
		private byte[] field_1_UID;

		// Token: 0x040004D9 RID: 1241
		private byte field_2_marker = byte.MaxValue;
	}
}
