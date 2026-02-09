using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200030C RID: 780
	public class ColumnInfoRecord : Record
	{
		// Token: 0x06001CB5 RID: 7349 RVA: 0x00051F31 File Offset: 0x00050131
		public ColumnInfoRecord()
		{
			this.ColumnWidth = 2275;
			this.field_5_options = 2;
			this.field_4_xf_index = 15;
			this.field_6_reserved = 2;
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x00051F5C File Offset: 0x0005015C
		public ColumnInfoRecord(RecordInputStream in1)
		{
			this.field_1_first_col = in1.ReadUShort();
			this.field_2_last_col = in1.ReadUShort();
			this.field_3_col_width = (int)in1.ReadShort();
			this.field_4_xf_index = (int)in1.ReadShort();
			this.field_5_options = (int)in1.ReadShort();
			switch (in1.Remaining)
			{
			case 1:
				this.field_6_reserved = in1.ReadByte();
				return;
			case 2:
				this.field_6_reserved = (int)in1.ReadShort();
				return;
			default:
				throw new Exception("Unusual record size remaining=(" + in1.Remaining + ")");
			}
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00051FFD File Offset: 0x000501FD
		public bool FormatMatches(ColumnInfoRecord other)
		{
			return this.field_4_xf_index == other.field_4_xf_index && this.field_5_options == other.field_5_options && this.field_3_col_width == other.field_3_col_width;
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001CB8 RID: 7352 RVA: 0x00052030 File Offset: 0x00050230
		// (set) Token: 0x06001CB9 RID: 7353 RVA: 0x00052038 File Offset: 0x00050238
		public int FirstColumn
		{
			get
			{
				return this.field_1_first_col;
			}
			set
			{
				this.field_1_first_col = value;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00052041 File Offset: 0x00050241
		// (set) Token: 0x06001CBB RID: 7355 RVA: 0x00052049 File Offset: 0x00050249
		public int LastColumn
		{
			get
			{
				return this.field_2_last_col;
			}
			set
			{
				this.field_2_last_col = value;
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x00052052 File Offset: 0x00050252
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x0005205A File Offset: 0x0005025A
		public int ColumnWidth
		{
			get
			{
				return this.field_3_col_width;
			}
			set
			{
				this.field_3_col_width = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x00052063 File Offset: 0x00050263
		// (set) Token: 0x06001CBF RID: 7359 RVA: 0x0005206B File Offset: 0x0005026B
		public int XFIndex
		{
			get
			{
				return this.field_4_xf_index;
			}
			set
			{
				this.field_4_xf_index = value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x00052074 File Offset: 0x00050274
		// (set) Token: 0x06001CC1 RID: 7361 RVA: 0x0005207C File Offset: 0x0005027C
		public int Options
		{
			get
			{
				return this.field_5_options;
			}
			set
			{
				this.field_5_options = value;
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x00052085 File Offset: 0x00050285
		// (set) Token: 0x06001CC3 RID: 7363 RVA: 0x00052097 File Offset: 0x00050297
		public bool IsHidden
		{
			get
			{
				return ColumnInfoRecord.hidden.IsSet(this.field_5_options);
			}
			set
			{
				this.field_5_options = ColumnInfoRecord.hidden.SetBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x000520B0 File Offset: 0x000502B0
		// (set) Token: 0x06001CC5 RID: 7365 RVA: 0x000520C2 File Offset: 0x000502C2
		public int OutlineLevel
		{
			get
			{
				return ColumnInfoRecord.outlevel.GetValue(this.field_5_options);
			}
			set
			{
				this.field_5_options = ColumnInfoRecord.outlevel.SetValue(this.field_5_options, value);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x000520DB File Offset: 0x000502DB
		// (set) Token: 0x06001CC7 RID: 7367 RVA: 0x000520ED File Offset: 0x000502ED
		public bool IsCollapsed
		{
			get
			{
				return ColumnInfoRecord.collapsed.IsSet(this.field_5_options);
			}
			set
			{
				this.field_5_options = ColumnInfoRecord.collapsed.SetBoolean(this.field_5_options, value);
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x00052106 File Offset: 0x00050306
		public override short Sid
		{
			get
			{
				return 125;
			}
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x0005210A File Offset: 0x0005030A
		public bool ContainsColumn(int columnIndex)
		{
			return this.field_1_first_col <= columnIndex && columnIndex <= this.field_2_last_col;
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x00052123 File Offset: 0x00050323
		public bool IsAdjacentBefore(ColumnInfoRecord other)
		{
			return this.field_2_last_col == other.field_1_first_col - 1;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x00052138 File Offset: 0x00050338
		public override int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutShort(data, offset, 125);
			LittleEndian.PutUShort(data, 2 + offset, 12);
			LittleEndian.PutUShort(data, 4 + offset, this.FirstColumn);
			LittleEndian.PutUShort(data, 6 + offset, this.LastColumn);
			LittleEndian.PutUShort(data, 8 + offset, this.ColumnWidth);
			LittleEndian.PutUShort(data, 10 + offset, this.XFIndex);
			LittleEndian.PutUShort(data, 12 + offset, this.field_5_options);
			LittleEndian.PutUShort(data, 14 + offset, this.field_6_reserved);
			return this.RecordSize;
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001CCC RID: 7372 RVA: 0x000521BC File Offset: 0x000503BC
		public override int RecordSize
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000521C0 File Offset: 0x000503C0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[COLINFO]\n");
			stringBuilder.Append("colfirst       = ").Append(this.FirstColumn).Append("\n");
			stringBuilder.Append("collast        = ").Append(this.LastColumn).Append("\n");
			stringBuilder.Append("colwidth       = ").Append(this.ColumnWidth).Append("\n");
			stringBuilder.Append("xFindex        = ").Append(this.XFIndex).Append("\n");
			stringBuilder.Append("options        = ").Append(this.Options).Append("\n");
			stringBuilder.Append("  hidden       = ").Append(this.IsHidden).Append("\n");
			stringBuilder.Append("  olevel       = ").Append(this.OutlineLevel).Append("\n");
			stringBuilder.Append("  collapsed    = ").Append(this.IsCollapsed).Append("\n");
			stringBuilder.Append("[/COLINFO]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000522FC File Offset: 0x000504FC
		public override object Clone()
		{
			return new ColumnInfoRecord
			{
				field_1_first_col = this.field_1_first_col,
				field_2_last_col = this.field_2_last_col,
				field_3_col_width = this.field_3_col_width,
				field_4_xf_index = this.field_4_xf_index,
				field_5_options = this.field_5_options,
				field_6_reserved = this.field_6_reserved
			};
		}

		// Token: 0x04000D95 RID: 3477
		public const short sid = 125;

		// Token: 0x04000D96 RID: 3478
		private int field_1_first_col;

		// Token: 0x04000D97 RID: 3479
		private int field_2_last_col;

		// Token: 0x04000D98 RID: 3480
		private int field_3_col_width;

		// Token: 0x04000D99 RID: 3481
		private int field_4_xf_index;

		// Token: 0x04000D9A RID: 3482
		private int field_5_options;

		// Token: 0x04000D9B RID: 3483
		private static BitField hidden = BitFieldFactory.GetInstance(1);

		// Token: 0x04000D9C RID: 3484
		private static BitField outlevel = BitFieldFactory.GetInstance(1792);

		// Token: 0x04000D9D RID: 3485
		private static BitField collapsed = BitFieldFactory.GetInstance(4096);

		// Token: 0x04000D9E RID: 3486
		private int field_6_reserved;
	}
}
