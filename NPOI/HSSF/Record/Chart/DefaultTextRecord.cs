using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.Chart
{
	// Token: 0x02000055 RID: 85
	public class DefaultTextRecord : StandardRecord
	{
		// Token: 0x060001C3 RID: 451 RVA: 0x00009542 File Offset: 0x00007742
		public DefaultTextRecord()
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000954A File Offset: 0x0000774A
		public DefaultTextRecord(RecordInputStream in1)
		{
			this.field_1_categoryDataType = in1.ReadShort();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00009560 File Offset: 0x00007760
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[DEFAULTTEXT]\n");
			stringBuilder.Append("    .categoryDataType     = ").Append("0x").Append(HexDump.ToHex((short)this.FormatType)).Append(" (").Append(this.FormatType).Append(" )");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("[/DEFAULTTEXT]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000095E7 File Offset: 0x000077E7
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort((int)this.field_1_categoryDataType);
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x000095F5 File Offset: 0x000077F5
		protected override int DataSize
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000095F8 File Offset: 0x000077F8
		public override short Sid
		{
			get
			{
				return 4132;
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009600 File Offset: 0x00007800
		public override object Clone()
		{
			return new DefaultTextRecord
			{
				field_1_categoryDataType = this.field_1_categoryDataType
			};
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00009620 File Offset: 0x00007820
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00009628 File Offset: 0x00007828
		public TextFormatInfo FormatType
		{
			get
			{
				return (TextFormatInfo)this.field_1_categoryDataType;
			}
			set
			{
				this.field_1_categoryDataType = (short)value;
			}
		}

		// Token: 0x04000176 RID: 374
		public const short sid = 4132;

		// Token: 0x04000177 RID: 375
		private short field_1_categoryDataType;
	}
}
