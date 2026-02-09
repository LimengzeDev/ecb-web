using System;
using NPOI.DDF;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x0200034E RID: 846
	public class HSSFClientAnchor : HSSFAnchor, IClientAnchor
	{
		// Token: 0x060020DD RID: 8413 RVA: 0x0006FC23 File Offset: 0x0006DE23
		public HSSFClientAnchor(EscherClientAnchorRecord escherClientAnchorRecord)
		{
			this._escherClientAnchor = escherClientAnchorRecord;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0006FC32 File Offset: 0x0006DE32
		public HSSFClientAnchor()
		{
			this._escherClientAnchor = new EscherClientAnchorRecord();
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0006FC48 File Offset: 0x0006DE48
		public HSSFClientAnchor(int dx1, int dy1, int dx2, int dy2, int col1, int row1, int col2, int row2) : base(dx1, dy1, dx2, dy2)
		{
			this.CheckRange(dx1, 0, 1023, "dx1");
			this.CheckRange(dx2, 0, 1023, "dx2");
			this.CheckRange(dy1, 0, 255, "dy1");
			this.CheckRange(dy2, 0, 255, "dy2");
			this.CheckRange(col1, 0, 255, "col1");
			this.CheckRange(col2, 0, 255, "col2");
			this.CheckRange(row1, 0, 65280, "row1");
			this.CheckRange(row2, 0, 65280, "row2");
			this.Col1 = (int)((short)Math.Min(col1, col2));
			this.Col2 = (int)((short)Math.Max(col1, col2));
			this.Row1 = (int)((short)Math.Min(row1, row2));
			this.Row2 = (int)((short)Math.Max(row1, row2));
			if (col1 > col2)
			{
				this._isHorizontallyFlipped = true;
			}
			if (row1 > row2)
			{
				this._isVerticallyFlipped = true;
			}
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x0006FD50 File Offset: 0x0006DF50
		public float GetAnchorHeightInPoints(ISheet sheet)
		{
			int dy = this.Dy1;
			int dy2 = this.Dy2;
			int num = Math.Min(this.Row1, this.Row2);
			int num2 = Math.Max(this.Row1, this.Row2);
			float num3 = 0f;
			if (num == num2)
			{
				num3 = (float)(dy2 - dy) / 256f * this.GetRowHeightInPoints(sheet, num2);
			}
			else
			{
				num3 += (256f - (float)dy) / 256f * this.GetRowHeightInPoints(sheet, num);
				for (int i = num + 1; i < num2; i++)
				{
					num3 += this.GetRowHeightInPoints(sheet, i);
				}
				num3 += (float)dy2 / 256f * this.GetRowHeightInPoints(sheet, num2);
			}
			return num3;
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x0006FE08 File Offset: 0x0006E008
		private float GetRowHeightInPoints(ISheet sheet, int rowNum)
		{
			IRow row = sheet.GetRow(rowNum);
			if (row == null)
			{
				return sheet.DefaultRowHeightInPoints;
			}
			return row.HeightInPoints;
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060020E2 RID: 8418 RVA: 0x0006FE2D File Offset: 0x0006E02D
		// (set) Token: 0x060020E3 RID: 8419 RVA: 0x0006FE3A File Offset: 0x0006E03A
		public int Col1
		{
			get
			{
				return (int)this._escherClientAnchor.Col1;
			}
			set
			{
				this.CheckRange(value, 0, 255, "col1");
				this._escherClientAnchor.Col1 = (short)value;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x060020E4 RID: 8420 RVA: 0x0006FE5B File Offset: 0x0006E05B
		// (set) Token: 0x060020E5 RID: 8421 RVA: 0x0006FE68 File Offset: 0x0006E068
		public int Col2
		{
			get
			{
				return (int)this._escherClientAnchor.Col2;
			}
			set
			{
				this.CheckRange(value, 0, 255, "col2");
				this._escherClientAnchor.Col2 = (short)value;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x060020E6 RID: 8422 RVA: 0x0006FE89 File Offset: 0x0006E089
		// (set) Token: 0x060020E7 RID: 8423 RVA: 0x0006FE96 File Offset: 0x0006E096
		public int Row1
		{
			get
			{
				return (int)this._escherClientAnchor.Row1;
			}
			set
			{
				this.CheckRange(value, 0, 65536, "row1");
				this._escherClientAnchor.Row1 = (short)value;
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060020E8 RID: 8424 RVA: 0x0006FEB7 File Offset: 0x0006E0B7
		// (set) Token: 0x060020E9 RID: 8425 RVA: 0x0006FEC4 File Offset: 0x0006E0C4
		public int Row2
		{
			get
			{
				return (int)this._escherClientAnchor.Row2;
			}
			set
			{
				this.CheckRange(value, 0, 65536, "row2");
				this._escherClientAnchor.Row2 = (short)value;
			}
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0006FEE8 File Offset: 0x0006E0E8
		public void SetAnchor(short col1, int row1, int x1, int y1, short col2, int row2, int x2, int y2)
		{
			this.CheckRange(x1, 0, 1023, "dx1");
			this.CheckRange(x2, 0, 1023, "dx2");
			this.CheckRange(y1, 0, 255, "dy1");
			this.CheckRange(y2, 0, 255, "dy2");
			this.CheckRange((int)col1, 0, 255, "col1");
			this.CheckRange((int)col2, 0, 255, "col2");
			this.CheckRange(row1, 0, 65280, "row1");
			this.CheckRange(row2, 0, 65280, "row2");
			this.Col1 = (int)col1;
			this.Row1 = row1;
			this.Dx1 = x1;
			this.Dy1 = y1;
			this.Col2 = (int)col2;
			this.Row2 = row2;
			this.Dx2 = x2;
			this.Dy2 = y2;
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x0006FFC7 File Offset: 0x0006E1C7
		public override bool IsHorizontallyFlipped
		{
			get
			{
				return this._isHorizontallyFlipped;
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x0006FFCF File Offset: 0x0006E1CF
		public override bool IsVerticallyFlipped
		{
			get
			{
				return this._isVerticallyFlipped;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060020ED RID: 8429 RVA: 0x0006FFD7 File Offset: 0x0006E1D7
		// (set) Token: 0x060020EE RID: 8430 RVA: 0x0006FFE4 File Offset: 0x0006E1E4
		public AnchorType AnchorType
		{
			get
			{
				return (AnchorType)this._escherClientAnchor.Flag;
			}
			set
			{
				this._escherClientAnchor.Flag = (short)value;
			}
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0006FFF4 File Offset: 0x0006E1F4
		private void CheckRange(int value, int minRange, int maxRange, string varName)
		{
			if (value < minRange || value > maxRange)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[]
				{
					varName,
					" must be between ",
					minRange,
					" and ",
					maxRange,
					", but was: ",
					value
				}));
			}
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x00070054 File Offset: 0x0006E254
		internal override EscherRecord GetEscherAnchor()
		{
			return this._escherClientAnchor;
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0007005C File Offset: 0x0006E25C
		protected override void CreateEscherAnchor()
		{
			this._escherClientAnchor = new EscherClientAnchorRecord();
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0007006C File Offset: 0x0006E26C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (obj == this)
			{
				return true;
			}
			if (obj.GetType() != base.GetType())
			{
				return false;
			}
			HSSFClientAnchor hssfclientAnchor = (HSSFClientAnchor)obj;
			return hssfclientAnchor.Col1 == this.Col1 && hssfclientAnchor.Col2 == this.Col2 && hssfclientAnchor.Dx1 == this.Dx1 && hssfclientAnchor.Dx2 == this.Dx2 && hssfclientAnchor.Dy1 == this.Dy1 && hssfclientAnchor.Dy2 == this.Dy2 && hssfclientAnchor.Row1 == this.Row1 && hssfclientAnchor.Row2 == this.Row2 && hssfclientAnchor.AnchorType == this.AnchorType;
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x00070120 File Offset: 0x0006E320
		// (set) Token: 0x060020F4 RID: 8436 RVA: 0x0007012D File Offset: 0x0006E32D
		public override int Dx1
		{
			get
			{
				return (int)this._escherClientAnchor.Dx1;
			}
			set
			{
				this._escherClientAnchor.Dx1 = (short)value;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x0007013C File Offset: 0x0006E33C
		// (set) Token: 0x060020F6 RID: 8438 RVA: 0x00070149 File Offset: 0x0006E349
		public override int Dx2
		{
			get
			{
				return (int)this._escherClientAnchor.Dx2;
			}
			set
			{
				this._escherClientAnchor.Dx2 = (short)value;
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x00070158 File Offset: 0x0006E358
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x00070165 File Offset: 0x0006E365
		public override int Dy1
		{
			get
			{
				return (int)this._escherClientAnchor.Dy1;
			}
			set
			{
				this._escherClientAnchor.Dy1 = (short)value;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060020F9 RID: 8441 RVA: 0x00070174 File Offset: 0x0006E374
		// (set) Token: 0x060020FA RID: 8442 RVA: 0x00070181 File Offset: 0x0006E381
		public override int Dy2
		{
			get
			{
				return (int)this._escherClientAnchor.Dy2;
			}
			set
			{
				this._escherClientAnchor.Dy2 = (short)value;
			}
		}

		// Token: 0x04001189 RID: 4489
		private EscherClientAnchorRecord _escherClientAnchor;
	}
}
