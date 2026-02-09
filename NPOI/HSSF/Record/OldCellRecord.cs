using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000074 RID: 116
	public abstract class OldCellRecord
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x0000AF00 File Offset: 0x00009100
		protected OldCellRecord(RecordInputStream in1, bool isBiff2)
		{
			this.sid = in1.Sid;
			this.isBiff2 = isBiff2;
			this.field_1_row = in1.ReadUShort();
			this.field_2_column = in1.ReadShort();
			if (isBiff2)
			{
				this.field_3_cell_attrs = in1.ReadUShort() << 8;
				this.field_3_cell_attrs += in1.ReadUByte();
				return;
			}
			this.field_3_xf_index = in1.ReadShort();
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000AF6F File Offset: 0x0000916F
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000AF77 File Offset: 0x00009177
		public short Column
		{
			get
			{
				return this.field_2_column;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0000AF7F File Offset: 0x0000917F
		public short XFIndex
		{
			get
			{
				return this.field_3_xf_index;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000AF87 File Offset: 0x00009187
		public int CellAttrs
		{
			get
			{
				return this.field_3_cell_attrs;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000AF8F File Offset: 0x0000918F
		public virtual bool IsBiff2
		{
			get
			{
				return this.isBiff2;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000AF97 File Offset: 0x00009197
		public virtual short Sid
		{
			get
			{
				return this.sid;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000AFA0 File Offset: 0x000091A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string recordName = this.RecordName;
			stringBuilder.Append("[").Append(recordName).Append("]\n");
			stringBuilder.Append("    .row    = ").Append(HexDump.ShortToHex(this.Row)).Append("\n");
			stringBuilder.Append("    .col    = ").Append(HexDump.ShortToHex((int)this.Column)).Append("\n");
			if (this.IsBiff2)
			{
				stringBuilder.Append("    .cellattrs = ").Append(HexDump.ShortToHex(this.CellAttrs)).Append("\n");
			}
			else
			{
				stringBuilder.Append("    .xFindex   = ").Append(HexDump.ShortToHex((int)this.XFIndex)).Append("\n");
			}
			this.AppendValueText(stringBuilder);
			stringBuilder.Append("\n");
			stringBuilder.Append("[/").Append(recordName).Append("]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060002AC RID: 684
		protected abstract void AppendValueText(StringBuilder sb);

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002AD RID: 685
		protected abstract string RecordName { get; }

		// Token: 0x040001CA RID: 458
		private short sid;

		// Token: 0x040001CB RID: 459
		private bool isBiff2;

		// Token: 0x040001CC RID: 460
		private int field_1_row;

		// Token: 0x040001CD RID: 461
		private short field_2_column;

		// Token: 0x040001CE RID: 462
		private int field_3_cell_attrs;

		// Token: 0x040001CF RID: 463
		private short field_3_xf_index;
	}
}
