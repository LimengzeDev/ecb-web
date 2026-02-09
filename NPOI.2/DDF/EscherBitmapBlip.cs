using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x020001C4 RID: 452
	public class EscherBitmapBlip : EscherBlipRecord
	{
		// Token: 0x0600112E RID: 4398 RVA: 0x0002DD24 File Offset: 0x0002BF24
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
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

		// Token: 0x0600112F RID: 4399 RVA: 0x0002DD98 File Offset: 0x0002BF98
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

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x0002DE3F File Offset: 0x0002C03F
		public override int RecordSize
		{
			get
			{
				return 25 + this.field_pictureData.Length;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0002DE4C File Offset: 0x0002C04C
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x0002DE54 File Offset: 0x0002C054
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

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0002DE5D File Offset: 0x0002C05D
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0002DE65 File Offset: 0x0002C065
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

		// Token: 0x06001135 RID: 4405 RVA: 0x0002DE70 File Offset: 0x0002C070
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
			return string.Concat(new string[]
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
				"  Marker: 0x",
				HexDump.ToHex(this.field_2_marker),
				newLine,
				"  Extra Data:",
				newLine,
				text
			});
		}

		// Token: 0x0400076E RID: 1902
		public const short RECORD_ID_JPEG = -4067;

		// Token: 0x0400076F RID: 1903
		public const short RECORD_ID_PNG = -4066;

		// Token: 0x04000770 RID: 1904
		public const short RECORD_ID_DIB = -4065;

		// Token: 0x04000771 RID: 1905
		private const int HEADER_SIZE = 8;

		// Token: 0x04000772 RID: 1906
		private byte[] field_1_UID;

		// Token: 0x04000773 RID: 1907
		private byte field_2_marker = byte.MaxValue;
	}
}
