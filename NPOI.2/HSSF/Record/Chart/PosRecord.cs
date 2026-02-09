using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x0200009A RID: 154
	public class PosRecord : StandardRecord
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x0000B72E File Offset: 0x0000992E
		public PosRecord()
		{
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0000B738 File Offset: 0x00009938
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

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000B7AF File Offset: 0x000099AF
		protected override int DataSize
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000B7B4 File Offset: 0x000099B4
		public override void Serialize(LittleEndianOutput out1)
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

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x0000B825 File Offset: 0x00009A25
		public override short Sid
		{
			get
			{
				return 4175;
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000B82C File Offset: 0x00009A2C
		public override string ToString()
		{
			return base.ToString();
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x0000B834 File Offset: 0x00009A34
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x0000B83C File Offset: 0x00009A3C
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0000B845 File Offset: 0x00009A45
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x0000B84D File Offset: 0x00009A4D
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

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0000B856 File Offset: 0x00009A56
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x0000B85E File Offset: 0x00009A5E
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000B867 File Offset: 0x00009A67
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0000B86F File Offset: 0x00009A6F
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000B878 File Offset: 0x00009A78
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0000B880 File Offset: 0x00009A80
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

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000B889 File Offset: 0x00009A89
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0000B891 File Offset: 0x00009A91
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

		// Token: 0x04000210 RID: 528
		public const short sid = 4175;

		// Token: 0x04000211 RID: 529
		private short mdTopLt;

		// Token: 0x04000212 RID: 530
		private short mdBotRt;

		// Token: 0x04000213 RID: 531
		private short x1;

		// Token: 0x04000214 RID: 532
		private short y1;

		// Token: 0x04000215 RID: 533
		private short x2;

		// Token: 0x04000216 RID: 534
		private short y2;
	}
}
