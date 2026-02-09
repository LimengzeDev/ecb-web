using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000277 RID: 631
	public class LabelRecord : Record, CellValueRecordInterface
	{
		// Token: 0x06001794 RID: 6036 RVA: 0x00053CBE File Offset: 0x00051EBE
		public LabelRecord()
		{
		}

		// Token: 0x06001795 RID: 6037 RVA: 0x00053CC8 File Offset: 0x00051EC8
		public LabelRecord(RecordInputStream in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_column = in1.ReadUShort();
			this.field_3_xf_index = in1.ReadShort();
			this.field_4_string_len = in1.ReadShort();
			this.field_5_unicode_flag = (byte)in1.ReadByte();
			if (this.field_4_string_len > 0)
			{
				if (this.IsUncompressedUnicode)
				{
					this.field_6_value = in1.ReadUnicodeLEString((int)this.field_4_string_len);
				}
				else
				{
					this.field_6_value = in1.ReadCompressedUnicode((int)this.field_4_string_len);
				}
			}
			else
			{
				this.field_6_value = "";
			}
			if (in1.Remaining > 0)
			{
				LabelRecord.logger.Log(3, string.Concat(new object[]
				{
					"LabelRecord data remains: ",
					in1.Remaining,
					" : ",
					HexDump.ToHex(in1.ReadRemainder())
				}));
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x00053DA9 File Offset: 0x00051FA9
		// (set) Token: 0x06001797 RID: 6039 RVA: 0x00053DB1 File Offset: 0x00051FB1
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x00053DBD File Offset: 0x00051FBD
		// (set) Token: 0x06001799 RID: 6041 RVA: 0x00053DC5 File Offset: 0x00051FC5
		public int Column
		{
			get
			{
				return this.field_2_column;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x00053DD1 File Offset: 0x00051FD1
		// (set) Token: 0x0600179B RID: 6043 RVA: 0x00053DD9 File Offset: 0x00051FD9
		public short XFIndex
		{
			get
			{
				return this.field_3_xf_index;
			}
			set
			{
				throw new NotSupportedException("Use LabelSST instead");
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x00053DE5 File Offset: 0x00051FE5
		public short StringLength
		{
			get
			{
				return this.field_4_string_len;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00053DED File Offset: 0x00051FED
		public bool IsUncompressedUnicode
		{
			get
			{
				return (this.field_5_unicode_flag & 1) != 0;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x00053DFD File Offset: 0x00051FFD
		public string Value
		{
			get
			{
				return this.field_6_value;
			}
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00053E05 File Offset: 0x00052005
		public override int Serialize(int offset, byte[] data)
		{
			throw new RecordFormatException("Label Records are supported Read ONLY...Convert to LabelSST");
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x00053E11 File Offset: 0x00052011
		public override int RecordSize
		{
			get
			{
				throw new RecordFormatException("Label Records are supported READ ONLY...convert to LabelSST");
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00053E1D File Offset: 0x0005201D
		public override short Sid
		{
			get
			{
				return 516;
			}
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00053E24 File Offset: 0x00052024
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[LABEL]\n");
			stringBuilder.Append("    .row            = ").Append(StringUtil.ToHexString(this.Row)).Append("\n");
			stringBuilder.Append("    .column         = ").Append(StringUtil.ToHexString(this.Column)).Append("\n");
			stringBuilder.Append("    .xfindex        = ").Append(StringUtil.ToHexString(this.XFIndex)).Append("\n");
			stringBuilder.Append("    .string_len       = ").Append(StringUtil.ToHexString(this.field_4_string_len)).Append("\n");
			stringBuilder.Append("    .unicode_flag       = ").Append(StringUtil.ToHexString((short)this.field_5_unicode_flag)).Append("\n");
			stringBuilder.Append("    .value       = ").Append(this.Value).Append("\n");
			stringBuilder.Append("[/LABEL]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00053F34 File Offset: 0x00052134
		public override object Clone()
		{
			return new LabelRecord
			{
				field_1_row = this.field_1_row,
				field_2_column = this.field_2_column,
				field_3_xf_index = this.field_3_xf_index,
				field_4_string_len = this.field_4_string_len,
				field_5_unicode_flag = this.field_5_unicode_flag,
				field_6_value = this.field_6_value
			};
		}

		// Token: 0x04000DCC RID: 3532
		public const short sid = 516;

		// Token: 0x04000DCD RID: 3533
		private static POILogger logger = POILogFactory.GetLogger(typeof(LabelRecord));

		// Token: 0x04000DCE RID: 3534
		private int field_1_row;

		// Token: 0x04000DCF RID: 3535
		private int field_2_column;

		// Token: 0x04000DD0 RID: 3536
		private short field_3_xf_index;

		// Token: 0x04000DD1 RID: 3537
		private short field_4_string_len;

		// Token: 0x04000DD2 RID: 3538
		private byte field_5_unicode_flag;

		// Token: 0x04000DD3 RID: 3539
		private string field_6_value;
	}
}
