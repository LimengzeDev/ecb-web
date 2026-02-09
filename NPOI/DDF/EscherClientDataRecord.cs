using System;
using System.IO;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000127 RID: 295
	public class EscherClientDataRecord : EscherRecord
	{
		// Token: 0x060007EA RID: 2026 RVA: 0x0001C6D0 File Offset: 0x0001A8D0
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			int num = base.ReadHeader(data, offset);
			int sourceIndex = offset + 8;
			this.remainingData = new byte[num];
			Array.Copy(data, sourceIndex, this.remainingData, 0, num);
			return 8 + num;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x0001C708 File Offset: 0x0001A908
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			if (this.remainingData == null)
			{
				this.remainingData = new byte[0];
			}
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, this.remainingData.Length);
			Array.Copy(this.remainingData, 0, data, offset + 8, this.remainingData.Length);
			int num = offset + 8 + this.remainingData.Length;
			listener.AfterRecordSerialize(num, this.RecordId, num - offset, this);
			return num - offset;
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0001C79D File Offset: 0x0001A99D
		public override int RecordSize
		{
			get
			{
				return 8 + ((this.remainingData == null) ? 0 : this.remainingData.Length);
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x0001C7B4 File Offset: 0x0001A9B4
		public override short RecordId
		{
			get
			{
				return -4079;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0001C7BB File Offset: 0x0001A9BB
		public override string RecordName
		{
			get
			{
				return "ClientData";
			}
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x0001C7C4 File Offset: 0x0001A9C4
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				string text;
				try
				{
					HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
					text = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
				catch (Exception)
				{
					text = "error\n";
				}
				result = string.Concat(new string[]
				{
					base.GetType().Name,
					":",
					newLine,
					"  RecordId: 0x",
					HexDump.ToHex(-4079),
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

		// Token: 0x060007F0 RID: 2032 RVA: 0x0001C8D0 File Offset: 0x0001AAD0
		public override string ToXml(string tab)
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				string text;
				try
				{
					HexDump.Dump(this.remainingData, 0L, memoryStream, 0);
					text = HexDump.ToHex(memoryStream.ToArray());
				}
				catch (Exception)
				{
					text = "error";
				}
				if (text.Contains("No Data"))
				{
					text = "No Data";
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<ExtraData>").Append(text).Append("</ExtraData>\n");
				stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0001C9E8 File Offset: 0x0001ABE8
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0001C9F0 File Offset: 0x0001ABF0
		public byte[] RemainingData
		{
			get
			{
				return this.remainingData;
			}
			set
			{
				this.remainingData = value;
			}
		}

		// Token: 0x04000505 RID: 1285
		public const short RECORD_ID = -4079;

		// Token: 0x04000506 RID: 1286
		public const string RECORD_DESCRIPTION = "MsofbtClientData";

		// Token: 0x04000507 RID: 1287
		private byte[] remainingData;
	}
}
