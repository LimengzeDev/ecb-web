using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x020001E6 RID: 486
	public class PosRecord : StandardRecord
	{
		// Token: 0x06001132 RID: 4402 RVA: 0x0003FBA2 File Offset: 0x0003DDA2
		public PosRecord()
		{
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0003FBAC File Offset: 0x0003DDAC
		public PosRecord(RecordInputStream in1)
		{
			this.mdTopLt = in1.ReadShort();
			this.mdBotRt = in1.ReadShort();
			this.x1 = in1.ReadShort();
			in1.ReadShort();
			this.y1 = in1.ReadShort();
			in1.ReadShort();
			this.x2 = in1.ReadShort();
			in1.ReadShort();
			this.y2 = in1.ReadShort();
			in1.ReadShort();
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x0003FC23 File Offset: 0x0003DE23
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0003FC28 File Offset: 0x0003DE28
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.mdTopLt);
			out1.WriteShort((int)this.mdBotRt);
			out1.WriteShort((int)this.x1);
			out1.WriteShort(0);
			out1.WriteShort((int)this.y1);
			out1.WriteShort(0);
			out1.WriteShort((int)this.x2);
			out1.WriteShort(0);
			out1.WriteShort((int)this.y2);
			out1.WriteShort(0);
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0003FC99 File Offset: 0x0003DE99
		public override short Sid
		{
			get
			{
				return 4175;
			}
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
		public override object Clone()
		{
			return new PosRecord
			{
				MdBotRt = this.MdBotRt,
				MDTopLt = this.MDTopLt,
				X1 = this.X1,
				X2 = this.X2,
				Y1 = this.Y1,
				Y2 = this.Y2
			};
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0003FCFC File Offset: 0x0003DEFC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[POS]\n");
			stringBuilder.Append("mdTopLt       = ").Append(HexDump.ShortToHex((int)this.mdTopLt)).Append("\n");
			stringBuilder.Append("mdBotRt       = ").Append(HexDump.ShortToHex((int)this.mdTopLt)).Append("\n");
			stringBuilder.Append("x1            = ").Append(HexDump.ShortToHex((int)this.x1)).Append("\n");
			stringBuilder.Append("x2            = ").Append(HexDump.ShortToHex((int)this.x2)).Append("\n");
			stringBuilder.Append("y1            = ").Append(HexDump.ShortToHex((int)this.y1)).Append("\n");
			stringBuilder.Append("y2            = ").Append(HexDump.ShortToHex((int)this.y2)).Append("\n");
			stringBuilder.Append("[/POS]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0003FE11 File Offset: 0x0003E011
		// (set) Token: 0x0600113A RID: 4410 RVA: 0x0003FE19 File Offset: 0x0003E019
		public PositionMode MDTopLt
		{
			get
			{
				return (PositionMode)this.mdTopLt;
			}
			set
			{
				this.mdTopLt = (short)value;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0003FE22 File Offset: 0x0003E022
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x0003FE2A File Offset: 0x0003E02A
		public PositionMode MdBotRt
		{
			get
			{
				return (PositionMode)this.mdBotRt;
			}
			set
			{
				this.mdBotRt = (short)value;
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0003FE33 File Offset: 0x0003E033
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x0003FE3B File Offset: 0x0003E03B
		public short X1
		{
			get
			{
				return this.x1;
			}
			set
			{
				this.x1 = value;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0003FE44 File Offset: 0x0003E044
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x0003FE4C File Offset: 0x0003E04C
		public short X2
		{
			get
			{
				return this.x2;
			}
			set
			{
				this.x2 = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0003FE55 File Offset: 0x0003E055
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x0003FE5D File Offset: 0x0003E05D
		public short Y1
		{
			get
			{
				return this.y1;
			}
			set
			{
				this.y1 = value;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0003FE66 File Offset: 0x0003E066
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x0003FE6E File Offset: 0x0003E06E
		public short Y2
		{
			get
			{
				return this.y2;
			}
			set
			{
				this.y2 = value;
			}
		}

		// Token: 0x040009F7 RID: 2551
		public const short sid = 4175;

		// Token: 0x040009F8 RID: 2552
		private short mdTopLt;

		// Token: 0x040009F9 RID: 2553
		private short mdBotRt;

		// Token: 0x040009FA RID: 2554
		private short x1;

		// Token: 0x040009FB RID: 2555
		private short y1;

		// Token: 0x040009FC RID: 2556
		private short x2;

		// Token: 0x040009FD RID: 2557
		private short y2;
	}
}
