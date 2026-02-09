using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020001F3 RID: 499
	public class ColumnInfoRecord : StandardRecord
	{
		// Token: 0x06001230 RID: 4656 RVA: 0x00042820 File Offset: 0x00040A20
		public ColumnInfoRecord()
		{
			this.ColumnWidth = 2275;
			this._options = 2;
			this._xf_index = 15;
			this.field_6_reserved = 2;
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x0004284C File Offset: 0x00040A4C
		public ColumnInfoRecord(RecordInputStream in1)
		{
			this._first_col = in1.ReadUShort();
			this._last_col = in1.ReadUShort();
			this._col_width = in1.ReadUShort();
			this._xf_index = in1.ReadUShort();
			this._options = in1.ReadUShort();
			switch (in1.Remaining)
			{
			case 0:
				this.field_6_reserved = 0;
				return;
			case 1:
				this.field_6_reserved = in1.ReadByte();
				return;
			case 2:
				this.field_6_reserved = in1.ReadUShort();
				return;
			default:
				throw new Exception("Unusual record size remaining=(" + in1.Remaining + ")");
			}
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000428F7 File Offset: 0x00040AF7
		public bool FormatMatches(ColumnInfoRecord other)
		{
			return this._xf_index == other._xf_index && this._options == other._options && this._col_width == other._col_width;
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x0004292A File Offset: 0x00040B2A
		// (set) Token: 0x06001234 RID: 4660 RVA: 0x00042932 File Offset: 0x00040B32
		public int FirstColumn
		{
			get
			{
				return this._first_col;
			}
			set
			{
				this._first_col = value;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x0004293B File Offset: 0x00040B3B
		// (set) Token: 0x06001236 RID: 4662 RVA: 0x00042943 File Offset: 0x00040B43
		public int LastColumn
		{
			get
			{
				return this._last_col;
			}
			set
			{
				this._last_col = value;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001237 RID: 4663 RVA: 0x0004294C File Offset: 0x00040B4C
		// (set) Token: 0x06001238 RID: 4664 RVA: 0x00042954 File Offset: 0x00040B54
		public int ColumnWidth
		{
			get
			{
				return this._col_width;
			}
			set
			{
				this._col_width = value;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001239 RID: 4665 RVA: 0x0004295D File Offset: 0x00040B5D
		// (set) Token: 0x0600123A RID: 4666 RVA: 0x00042965 File Offset: 0x00040B65
		public int XFIndex
		{
			get
			{
				return this._xf_index;
			}
			set
			{
				this._xf_index = value;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0004296E File Offset: 0x00040B6E
		// (set) Token: 0x0600123C RID: 4668 RVA: 0x00042976 File Offset: 0x00040B76
		public int Options
		{
			get
			{
				return this._options;
			}
			set
			{
				this._options = value;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600123D RID: 4669 RVA: 0x0004297F File Offset: 0x00040B7F
		// (set) Token: 0x0600123E RID: 4670 RVA: 0x00042991 File Offset: 0x00040B91
		public bool IsHidden
		{
			get
			{
				return ColumnInfoRecord.hidden.IsSet(this._options);
			}
			set
			{
				this._options = ColumnInfoRecord.hidden.SetBoolean(this._options, value);
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600123F RID: 4671 RVA: 0x000429AA File Offset: 0x00040BAA
		// (set) Token: 0x06001240 RID: 4672 RVA: 0x000429BC File Offset: 0x00040BBC
		public int OutlineLevel
		{
			get
			{
				return ColumnInfoRecord.outlevel.GetValue(this._options);
			}
			set
			{
				this._options = ColumnInfoRecord.outlevel.SetValue(this._options, value);
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x000429D5 File Offset: 0x00040BD5
		// (set) Token: 0x06001242 RID: 4674 RVA: 0x000429E7 File Offset: 0x00040BE7
		public bool IsCollapsed
		{
			get
			{
				return ColumnInfoRecord.collapsed.IsSet(this._options);
			}
			set
			{
				this._options = ColumnInfoRecord.collapsed.SetBoolean(this._options, value);
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00042A00 File Offset: 0x00040C00
		public override short Sid
		{
			get
			{
				return 125;
			}
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00042A04 File Offset: 0x00040C04
		public bool ContainsColumn(int columnIndex)
		{
			return this._first_col <= columnIndex && columnIndex <= this._last_col;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00042A1D File Offset: 0x00040C1D
		public bool IsAdjacentBefore(ColumnInfoRecord other)
		{
			return this._last_col == other._first_col - 1;
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x00042A2F File Offset: 0x00040C2F
		protected override int DataSize
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x00042A34 File Offset: 0x00040C34
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this.FirstColumn);
			out1.WriteShort(this.LastColumn);
			out1.WriteShort(this.ColumnWidth);
			out1.WriteShort(this.XFIndex);
			out1.WriteShort(this._options);
			out1.WriteShort(this.field_6_reserved);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00042A8C File Offset: 0x00040C8C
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

		// Token: 0x06001249 RID: 4681 RVA: 0x00042BC8 File Offset: 0x00040DC8
		public override object Clone()
		{
			return new ColumnInfoRecord
			{
				_first_col = this._first_col,
				_last_col = this._last_col,
				_col_width = this._col_width,
				_xf_index = this._xf_index,
				_options = this._options,
				field_6_reserved = this.field_6_reserved
			};
		}

		// Token: 0x04000A84 RID: 2692
		public const short sid = 125;

		// Token: 0x04000A85 RID: 2693
		private int _first_col;

		// Token: 0x04000A86 RID: 2694
		private int _last_col;

		// Token: 0x04000A87 RID: 2695
		private int _col_width;

		// Token: 0x04000A88 RID: 2696
		private int _xf_index;

		// Token: 0x04000A89 RID: 2697
		private int _options;

		// Token: 0x04000A8A RID: 2698
		private static BitField hidden = BitFieldFactory.GetInstance(1);

		// Token: 0x04000A8B RID: 2699
		private static BitField outlevel = BitFieldFactory.GetInstance(1792);

		// Token: 0x04000A8C RID: 2700
		private static BitField collapsed = BitFieldFactory.GetInstance(4096);

		// Token: 0x04000A8D RID: 2701
		private int field_6_reserved;
	}
}
