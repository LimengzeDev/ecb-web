using System;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020000C0 RID: 192
	[Serializable]
	public abstract class RefPtgBase : OperandPtg
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x0000E918 File Offset: 0x0000CB18
		protected RefPtgBase()
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0000E920 File Offset: 0x0000CB20
		protected RefPtgBase(string cellref)
		{
			CellReference cellReference = new CellReference(cellref);
			this.Row = cellReference.Row;
			this.Column = (int)cellReference.Col;
			this.IsColRelative = !cellReference.IsColAbsolute;
			this.IsRowRelative = !cellReference.IsRowAbsolute;
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0000E970 File Offset: 0x0000CB70
		protected RefPtgBase(CellReference c)
		{
			this.Row = c.Row;
			this.Column = (int)c.Col;
			this.IsColRelative = !c.IsColAbsolute;
			this.IsRowRelative = !c.IsRowAbsolute;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0000E9AE File Offset: 0x0000CBAE
		protected RefPtgBase(int row, int column, bool isRowRelative, bool isColumnRelative)
		{
			this.Row = row;
			this.Column = column;
			this.IsRowRelative = isRowRelative;
			this.IsColRelative = isColumnRelative;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0000E9D3 File Offset: 0x0000CBD3
		protected RefPtgBase(LittleEndianInput in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = in1.ReadUShort();
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0000E9F3 File Offset: 0x0000CBF3
		protected void ReadCoordinates(LittleEndianInput in1)
		{
			this.field_1_row = in1.ReadUShort();
			this.field_2_col = in1.ReadUShort();
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0000EA0D File Offset: 0x0000CC0D
		protected void WriteCoordinates(LittleEndianOutput out1)
		{
			out1.WriteShort(this.field_1_row);
			out1.WriteShort(this.field_2_col);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0000EA27 File Offset: 0x0000CC27
		protected void WriteCoordinates(byte[] array, int offset)
		{
			LittleEndian.PutUShort(array, offset, this.field_1_row);
			LittleEndian.PutUShort(array, offset + 2, this.field_2_col);
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000EA45 File Offset: 0x0000CC45
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0000EA4D File Offset: 0x0000CC4D
		public int Row
		{
			get
			{
				return this.field_1_row;
			}
			set
			{
				if (value < 0 || value >= RefPtgBase.MAX_ROW_NUMBER)
				{
					throw new ArgumentException("The row number, when specified as an integer, must be between 0 and " + RefPtgBase.MAX_ROW_NUMBER);
				}
				this.field_1_row = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000EA7C File Offset: 0x0000CC7C
		public int RowAsInt
		{
			get
			{
				return this.field_1_row;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0000EA84 File Offset: 0x0000CC84
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0000EA96 File Offset: 0x0000CC96
		public bool IsRowRelative
		{
			get
			{
				return RefPtgBase.rowRelative.IsSet(this.field_2_col);
			}
			set
			{
				this.field_2_col = RefPtgBase.rowRelative.SetBoolean(this.field_2_col, value);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0000EAAF File Offset: 0x0000CCAF
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0000EAC1 File Offset: 0x0000CCC1
		public bool IsColRelative
		{
			get
			{
				return RefPtgBase.colRelative.IsSet(this.field_2_col);
			}
			set
			{
				this.field_2_col = RefPtgBase.colRelative.SetBoolean(this.field_2_col, value);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0000EADA File Offset: 0x0000CCDA
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0000EAE2 File Offset: 0x0000CCE2
		public int ColumnRawX
		{
			get
			{
				return this.field_2_col;
			}
			set
			{
				this.field_2_col = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0000EAEB File Offset: 0x0000CCEB
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0000EAFD File Offset: 0x0000CCFD
		public int Column
		{
			get
			{
				return RefPtgBase.column.GetValue(this.field_2_col);
			}
			set
			{
				if (value < 0 || value >= 256)
				{
					throw new ArgumentException("Specified colIx (" + value + ") is out of range");
				}
				this.field_2_col = RefPtgBase.column.SetValue(this.field_2_col, value);
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0000EB40 File Offset: 0x0000CD40
		protected string FormatReferenceAsString()
		{
			CellReference cellReference = new CellReference(this.Row, this.Column, !this.IsRowRelative, !this.IsColRelative);
			return cellReference.FormatAsString();
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0000EB77 File Offset: 0x0000CD77
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040002CC RID: 716
		private static int MAX_ROW_NUMBER = 65536;

		// Token: 0x040002CD RID: 717
		private int field_1_row;

		// Token: 0x040002CE RID: 718
		private int field_2_col;

		// Token: 0x040002CF RID: 719
		private static BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x040002D0 RID: 720
		private static BitField colRelative = BitFieldFactory.GetInstance(16384);

		// Token: 0x040002D1 RID: 721
		private static BitField column = BitFieldFactory.GetInstance(255);
	}
}
