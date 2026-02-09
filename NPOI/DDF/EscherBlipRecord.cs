using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000120 RID: 288
	public class EscherBlipRecord : EscherRecord
	{
		// Token: 0x0600077C RID: 1916 RVA: 0x0001A6E0 File Offset: 0x000188E0
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int sourceIndex = offset + 8;
			this.field_pictureData = new byte[num];
			Array.Copy(data, sourceIndex, this.field_pictureData, 0, num);
			return num + 8;
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0001A718 File Offset: 0x00018918
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			Array.Copy(this.field_pictureData, 0, data, offset + 4, this.field_pictureData.Length);
			listener.AfterRecordSerialize(offset + 4 + this.field_pictureData.Length, this.RecordId, this.field_pictureData.Length + 4, this);
			return this.field_pictureData.Length + 4;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0001A794 File Offset: 0x00018994
		public override int RecordSize
		{
			get
			{
				return this.field_pictureData.Length + 8;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0001A7A0 File Offset: 0x000189A0
		public override string RecordName
		{
			get
			{
				return "Blip";
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0001A7A7 File Offset: 0x000189A7
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x0001A7AF File Offset: 0x000189AF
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

		// Token: 0x06000782 RID: 1922 RVA: 0x0001A7B8 File Offset: 0x000189B8
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string text = string.Empty;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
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
					"  Options: 0x",
					HexDump.ToHex(this.Options),
					newLine,
					"  Version: 0x",
					HexDump.ToHex(this.Version),
					newLine,
					"  Instance: 0x",
					HexDump.ToHex(this.Instance),
					newLine,
					"  Extra Data:",
					newLine,
					text
				});
			}
			return result;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001A8E8 File Offset: 0x00018AE8
		public override string ToXml(string tab)
		{
			string value = HexDump.ToHex(this.field_pictureData, 32);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<ExtraData>").Append(value).Append("</ExtraData>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x040004CF RID: 1231
		public const short RECORD_ID_START = -4072;

		// Token: 0x040004D0 RID: 1232
		public const short RECORD_ID_END = -3817;

		// Token: 0x040004D1 RID: 1233
		public const string RECORD_DESCRIPTION = "msofbtBlip";

		// Token: 0x040004D2 RID: 1234
		private const int HEADER_SIZE = 8;

		// Token: 0x040004D3 RID: 1235
		protected byte[] field_pictureData;
	}
}
