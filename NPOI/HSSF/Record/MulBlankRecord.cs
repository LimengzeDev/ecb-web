using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200027D RID: 637
	public class MulBlankRecord : StandardRecord
	{
		// Token: 0x060017D6 RID: 6102 RVA: 0x00054575 File Offset: 0x00052775
		public MulBlankRecord()
		{
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0005457D File Offset: 0x0005277D
		public MulBlankRecord(int row, int firstCol, short[] xfs)
		{
			this._row = row;
			this._first_col = firstCol;
			this._xfs = xfs;
			this._last_col = firstCol + xfs.Length - 1;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x000545A7 File Offset: 0x000527A7
		public MulBlankRecord(RecordInputStream in1)
		{
			this._row = in1.ReadUShort();
			this._first_col = (int)in1.ReadShort();
			this._xfs = this.ParseXFs(in1);
			this._last_col = (int)in1.ReadShort();
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060017D9 RID: 6105 RVA: 0x000545E0 File Offset: 0x000527E0
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060017DA RID: 6106 RVA: 0x000545E8 File Offset: 0x000527E8
		public int FirstColumn
		{
			get
			{
				return this._first_col;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060017DB RID: 6107 RVA: 0x000545F0 File Offset: 0x000527F0
		public int LastColumn
		{
			get
			{
				return this._last_col;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060017DC RID: 6108 RVA: 0x000545F8 File Offset: 0x000527F8
		public int NumColumns
		{
			get
			{
				return this._last_col - this._first_col + 1;
			}
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00054609 File Offset: 0x00052809
		public short GetXFAt(int coffset)
		{
			return this._xfs[coffset];
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x00054614 File Offset: 0x00052814
		private short[] ParseXFs(RecordInputStream in1)
		{
			short[] array = new short[(in1.Remaining - 2) / 2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = in1.ReadShort();
			}
			return array;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0005464C File Offset: 0x0005284C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[MULBLANK]\n");
			stringBuilder.Append("row  = ").Append(StringUtil.ToHexString(this.Row)).Append("\n");
			stringBuilder.Append("firstcol  = ").Append(StringUtil.ToHexString(this.FirstColumn)).Append("\n");
			stringBuilder.Append(" lastcol  = ").Append(StringUtil.ToHexString(this.LastColumn)).Append("\n");
			for (int i = 0; i < this.NumColumns; i++)
			{
				stringBuilder.Append("xf").Append(i).Append("        = ").Append(StringUtil.ToHexString(this.GetXFAt(i))).Append("\n");
			}
			stringBuilder.Append("[/MULBLANK]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x00054737 File Offset: 0x00052937
		public override short Sid
		{
			get
			{
				return 190;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060017E1 RID: 6113 RVA: 0x0005473E File Offset: 0x0005293E
		protected override int DataSize
		{
			get
			{
				return 6 + this._xfs.Length * 2;
			}
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0005474C File Offset: 0x0005294C
		public override void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteShort(this._row);
			out1.WriteShort(this._first_col);
			int num = this._xfs.Length;
			for (int i = 0; i < num; i++)
			{
				out1.WriteShort((int)this._xfs[i]);
			}
			out1.WriteShort(this._last_col);
		}

		// Token: 0x060017E3 RID: 6115 RVA: 0x000547A0 File Offset: 0x000529A0
		public override object Clone()
		{
			return this;
		}

		// Token: 0x04000DE0 RID: 3552
		public const short sid = 190;

		// Token: 0x04000DE1 RID: 3553
		private int _row;

		// Token: 0x04000DE2 RID: 3554
		private int _first_col;

		// Token: 0x04000DE3 RID: 3555
		private short[] _xfs;

		// Token: 0x04000DE4 RID: 3556
		private int _last_col;
	}
}
