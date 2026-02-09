using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000057 RID: 87
	public class EndBlockRecord : StandardRecord
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00009652 File Offset: 0x00007852
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000965A File Offset: 0x0000785A
		public ObjectKind ObjectKind { get; set; }

		// Token: 0x060001D2 RID: 466 RVA: 0x00009663 File Offset: 0x00007863
		public EndBlockRecord()
		{
			this.rt = 2131;
			this.grbitFrt = 0;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00009680 File Offset: 0x00007880
		public EndBlockRecord(RecordInputStream in1)
		{
			this.rt = in1.ReadShort();
			this.grbitFrt = in1.ReadShort();
			this.ObjectKind = (ObjectKind)in1.ReadShort();
			if (in1.Available() == 0)
			{
				this.unused = new byte[0];
				return;
			}
			this.unused = new byte[6];
			in1.ReadFully(this.unused);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x000096E4 File Offset: 0x000078E4
		protected override int DataSize
		{
			get
			{
				return 6 + this.unused.Length;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x000096F0 File Offset: 0x000078F0
		public override short Sid
		{
			get
			{
				return 2131;
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x000096F7 File Offset: 0x000078F7
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.rt);
			out1.WriteShort((int)this.grbitFrt);
			out1.WriteShort((int)this.ObjectKind);
			out1.Write(this.unused);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000972C File Offset: 0x0000792C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[ENDBLOCK]\n");
			stringBuilder.Append("    .rt         =").Append(HexDump.ShortToHex((int)this.rt)).Append('\n');
			stringBuilder.Append("    .grbitFrt   =").Append(HexDump.ShortToHex((int)this.grbitFrt)).Append('\n');
			stringBuilder.Append("    .iObjectKind=").Append(HexDump.ShortToHex((int)this.ObjectKind)).Append('\n');
			stringBuilder.Append("[/ENDBLOCK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x000097C8 File Offset: 0x000079C8
		public EndBlockRecord clone()
		{
			return new EndBlockRecord
			{
				rt = this.rt,
				grbitFrt = this.grbitFrt,
				ObjectKind = this.ObjectKind,
				unused = (byte[])this.unused.Clone()
			};
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00009818 File Offset: 0x00007A18
		public static EndBlockRecord CreateEndBlock(ObjectKind objectKind)
		{
			return new EndBlockRecord
			{
				ObjectKind = objectKind
			};
		}

		// Token: 0x04000179 RID: 377
		public const short sid = 2131;

		// Token: 0x0400017A RID: 378
		private short rt;

		// Token: 0x0400017B RID: 379
		private short grbitFrt;

		// Token: 0x0400017C RID: 380
		private byte[] unused;
	}
}
