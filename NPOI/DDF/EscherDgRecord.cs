using System;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x0200012C RID: 300
	public class EscherDgRecord : EscherRecord
	{
		// Token: 0x06000823 RID: 2083 RVA: 0x0001D768 File Offset: 0x0001B968
		public override int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory)
		{
			base.ReadHeader(data, offset);
			int num = offset + 8;
			int num2 = 0;
			this.field_1_numShapes = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			this.field_2_lastMSOSPID = LittleEndian.GetInt(data, num + num2);
			num2 += 4;
			return this.RecordSize;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0001D7B0 File Offset: 0x0001B9B0
		public override int Serialize(int offset, byte[] data, EscherSerializationListener listener)
		{
			listener.BeforeRecordSerialize(offset, this.RecordId, this);
			LittleEndian.PutShort(data, offset, this.Options);
			LittleEndian.PutShort(data, offset + 2, this.RecordId);
			LittleEndian.PutInt(data, offset + 4, 8);
			LittleEndian.PutInt(data, offset + 8, this.field_1_numShapes);
			LittleEndian.PutInt(data, offset + 12, this.field_2_lastMSOSPID);
			listener.AfterRecordSerialize(offset + 16, this.RecordId, this.RecordSize, this);
			return this.RecordSize;
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0001D82D File Offset: 0x0001BA2D
		public override int RecordSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0001D831 File Offset: 0x0001BA31
		public override short RecordId
		{
			get
			{
				return -4088;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x0001D838 File Offset: 0x0001BA38
		public override string RecordName
		{
			get
			{
				return "Dg";
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001D840 File Offset: 0x0001BA40
		public override string ToString()
		{
			string newLine = Environment.NewLine;
			return string.Concat(new object[]
			{
				base.GetType().Name,
				":",
				newLine,
				"  RecordId: 0x",
				HexDump.ToHex(-4088),
				newLine,
				"  Version: 0x",
				HexDump.ToHex(this.Version),
				newLine,
				"  Instance: 0x",
				HexDump.ToHex(this.Instance),
				newLine,
				"  NumShapes: ",
				this.field_1_numShapes,
				newLine,
				"  LastMSOSPID: ",
				this.field_2_lastMSOSPID,
				newLine
			});
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001D908 File Offset: 0x0001BB08
		public override string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append(base.FormatXmlRecordHeader(base.GetType().Name, HexDump.ToHex(this.RecordId), HexDump.ToHex(this.Version), HexDump.ToHex(this.Instance))).Append(tab).Append("\t").Append("<NumShapes>").Append(this.field_1_numShapes).Append("</NumShapes>\n").Append(tab).Append("\t").Append("<LastMSOSPID>").Append(this.field_2_lastMSOSPID).Append("</LastMSOSPID>\n");
			stringBuilder.Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0001D9EA File Offset: 0x0001BBEA
		// (set) Token: 0x0600082B RID: 2091 RVA: 0x0001D9F2 File Offset: 0x0001BBF2
		public int NumShapes
		{
			get
			{
				return this.field_1_numShapes;
			}
			set
			{
				this.field_1_numShapes = value;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0001D9FB File Offset: 0x0001BBFB
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0001DA03 File Offset: 0x0001BC03
		public int LastMSOSPID
		{
			get
			{
				return this.field_2_lastMSOSPID;
			}
			set
			{
				this.field_2_lastMSOSPID = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0001DA0C File Offset: 0x0001BC0C
		public short DrawingGroupId
		{
			get
			{
				return (short)(this.Options >> 4);
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0001DA17 File Offset: 0x0001BC17
		public void IncrementShapeCount()
		{
			this.field_1_numShapes++;
		}

		// Token: 0x0400051A RID: 1306
		public const short RECORD_ID = -4088;

		// Token: 0x0400051B RID: 1307
		public const string RECORD_DESCRIPTION = "MsofbtDg";

		// Token: 0x0400051C RID: 1308
		private int field_1_numShapes;

		// Token: 0x0400051D RID: 1309
		private int field_2_lastMSOSPID;
	}
}
