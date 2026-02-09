using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200006B RID: 107
	public class StartBlockRecord : StandardRecord
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000A381 File Offset: 0x00008581
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000A389 File Offset: 0x00008589
		public ObjectKind ObjectKind { get; set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000A392 File Offset: 0x00008592
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000A39A File Offset: 0x0000859A
		public short ObjectContext { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000A3A3 File Offset: 0x000085A3
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000A3AB File Offset: 0x000085AB
		public short ObjectInstance1 { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000A3B4 File Offset: 0x000085B4
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000A3BC File Offset: 0x000085BC
		public short ObjectInstance2 { get; set; }

		// Token: 0x0600025D RID: 605 RVA: 0x0000A3C5 File Offset: 0x000085C5
		public StartBlockRecord()
		{
			this.rt = StartBlockRecord.sid;
			this.grbitFrt = 0;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A3E0 File Offset: 0x000085E0
		public StartBlockRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.ObjectKind = (ObjectKind)in1.ReadShort();
			this.ObjectContext = in1.ReadShort();
			this.ObjectInstance1 = in1.ReadShort();
			this.ObjectInstance2 = in1.ReadShort();
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000A43B File Offset: 0x0000863B
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000A43F File Offset: 0x0000863F
		public override short Sid
		{
			get
			{
				return StartBlockRecord.sid;
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000A448 File Offset: 0x00008648
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.ObjectKind);
			out1.WriteShort((int)this.ObjectContext);
			out1.WriteShort((int)this.ObjectInstance1);
			out1.WriteShort((int)this.ObjectInstance2);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000A4A0 File Offset: 0x000086A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[STARTBLOCK]\n");
			stringBuilder.Append("    .rt              =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt        =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind     =").Append(HexDump.ShortToHex((int)this.ObjectKind)).Append('\n');
			stringBuilder.Append("    .iObjectContext  =").Append(HexDump.ShortToHex((int)this.ObjectContext)).Append('\n');
			stringBuilder.Append("    .iObjectInstance1=").Append(HexDump.ShortToHex((int)this.ObjectInstance1)).Append('\n');
			stringBuilder.Append("    .iObjectInstance2=").Append(HexDump.ShortToHex((int)this.ObjectInstance2)).Append('\n');
			stringBuilder.Append("[/STARTBLOCK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000A5A4 File Offset: 0x000087A4
		public override object Clone()
		{
			return new StartBlockRecord
			{
				rt = this.rt,
				grbitFrt = this.grbitFrt,
				ObjectKind = this.ObjectKind,
				ObjectContext = this.ObjectContext,
				ObjectInstance1 = this.ObjectInstance1,
				ObjectInstance2 = this.ObjectInstance2
			};
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000A600 File Offset: 0x00008800
		public static StartBlockRecord CreateStartBlock(ObjectKind objectKind)
		{
			return StartBlockRecord.CreateStartBlock(objectKind, 0, 0, 0);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000A60B File Offset: 0x0000880B
		public static StartBlockRecord CreateStartBlock(ObjectKind objectKind, short objectContext)
		{
			return StartBlockRecord.CreateStartBlock(objectKind, objectContext, 0, 0);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000A616 File Offset: 0x00008816
		public static StartBlockRecord CreateStartBlock(ObjectKind objectKind, short objectContext, short objectInstance1)
		{
			return StartBlockRecord.CreateStartBlock(objectKind, objectContext, objectInstance1, 0);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000A624 File Offset: 0x00008824
		public static StartBlockRecord CreateStartBlock(ObjectKind objectKind, short objectContext, short objectInstance1, short objectInstance2)
		{
			return new StartBlockRecord
			{
				ObjectKind = objectKind,
				ObjectContext = objectContext,
				ObjectInstance1 = objectInstance1,
				ObjectInstance2 = objectInstance2
			};
		}

		// Token: 0x040001A4 RID: 420
		public static short sid = 2130;

		// Token: 0x040001A5 RID: 421
		private short rt;

		// Token: 0x040001A6 RID: 422
		private short grbitFrt;
	}
}
