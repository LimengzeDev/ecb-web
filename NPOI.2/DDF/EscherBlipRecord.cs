using System;
using System.IO;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000155 RID: 341
	public class EscherBlipRecord : EscherRecord
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x0001FA94 File Offset: 0x0001DC94
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int sourceIndex = offset + 8;
			this.field_pictureData = new byte[num];
			Array.Copy(data, sourceIndex, this.field_pictureData, 0, num);
			return num + 8;
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0001FACC File Offset: 0x0001DCCC
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			Array.Copy(this.field_pictureData, 0, data, offset + 4, this.field_pictureData.Length);
			listener.AfterRecordSerialize(offset + 4 + this.field_pictureData.Length, this.RecordId, this.field_pictureData.Length + 4, this);
			return this.field_pictureData.Length + 4;
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0001FB48 File Offset: 0x0001DD48
		public override int RecordSize
		{
			get
			{
				return this.field_pictureData.Length + 8;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0001FB54 File Offset: 0x0001DD54
		public override string RecordName
		{
			get
			{
				return "Blip";
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0001FB5B File Offset: 0x0001DD5B
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0001FB63 File Offset: 0x0001DD63
		public byte[] PictureData
		{
			get
			{
				return this.field_pictureData;
			}
			set
			{
				this.field_pictureData = value;
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x0001FB6C File Offset: 0x0001DD6C
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				HexDump.Dump(this.field_pictureData, 0L, memoryStream, 0);
				memoryStream.ToString();
			}
			catch (Exception ex)
			{
				ex.ToString();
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
				newLine
			});
		}

		// Token: 0x040004B5 RID: 1205
		public const short RECORD_ID_START = -4072;

		// Token: 0x040004B6 RID: 1206
		public const short RECORD_ID_END = -3817;

		// Token: 0x040004B7 RID: 1207
		public const string RECORD_DESCRIPTION = "msofbtBlip";

		// Token: 0x040004B8 RID: 1208
		private const int HEADER_SIZE = 8;

		// Token: 0x040004B9 RID: 1209
		protected byte[] field_pictureData;
	}
}
