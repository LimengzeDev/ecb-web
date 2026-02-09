using System;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000157 RID: 343
	public class EscherDgRecord : EscherRecord
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x00020234 File Offset: 0x0001E434
		public override int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory)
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

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0002027C File Offset: 0x0001E47C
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

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x000202F9 File Offset: 0x0001E4F9
		public override int RecordSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000202FD File Offset: 0x0001E4FD
		public override short RecordId
		{
			get
			{
				return -4088;
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x00020304 File Offset: 0x0001E504
		public override string RecordName
		{
			get
			{
				return "Dg";
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0002030C File Offset: 0x0001E50C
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
				"  Options: 0x",
				HexDump.ToHex(this.Options),
				newLine,
				"  NumShapes: ",
				this.field_1_numShapes,
				newLine,
				"  LastMSOSPID: ",
				this.field_2_lastMSOSPID,
				newLine
			});
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x000203B4 File Offset: 0x0001E5B4
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x000203BC File Offset: 0x0001E5BC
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

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x000203C5 File Offset: 0x0001E5C5
		// (set) Token: 0x06000CDB RID: 3291 RVA: 0x000203CD File Offset: 0x0001E5CD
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

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x000203D6 File Offset: 0x0001E5D6
		public short DrawingGroupId
		{
			get
			{
				return (short)(this.Options >> 4);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000203E1 File Offset: 0x0001E5E1
		public void IncrementShapeCount()
		{
			this.field_1_numShapes++;
		}

		// Token: 0x040004CB RID: 1227
		public const short RECORD_ID = -4088;

		// Token: 0x040004CC RID: 1228
		public const string RECORD_DESCRIPTION = "MsofbtDg";

		// Token: 0x040004CD RID: 1229
		private int field_1_numShapes;

		// Token: 0x040004CE RID: 1230
		private int field_2_lastMSOSPID;
	}
}
