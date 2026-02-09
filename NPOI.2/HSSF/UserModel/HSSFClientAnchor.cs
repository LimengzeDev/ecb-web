using System;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000204 RID: 516
	public class HSSFClientAnchor : HSSFAnchor, ClientAnchor
	{
		// Token: 0x0600127A RID: 4730 RVA: 0x0002FC32 File Offset: 0x0002DE32
		public HSSFClientAnchor()
		{
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x0002FC3C File Offset: 0x0002DE3C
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
			this.col1 = col1;
			this.row1 = row1;
			this.col2 = col2;
			this.row2 = row2;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x0002FD0C File Offset: 0x0002DF0C
		public float GetAnchorHeightInPoints(Sheet sheet)
		{
			int dy = base.Dy1;
			int dy2 = base.Dy2;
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

		// Token: 0x0600127D RID: 4733 RVA: 0x0002FDC4 File Offset: 0x0002DFC4
		private float GetRowHeightInPoints(Sheet sheet, int rowNum)
		{
			Row row = sheet.GetRow(rowNum);
			if (row == null)
			{
				return sheet.DefaultRowHeightInPoints;
			}
			return row.HeightInPoints;
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x0002FDE9 File Offset: 0x0002DFE9
		// (set) Token: 0x0600127F RID: 4735 RVA: 0x0002FDF1 File Offset: 0x0002DFF1
		public int Col1
		{
			get
			{
				return this.col1;
			}
			set
			{
				this.CheckRange(value, 0, 255, "col1");
				this.col1 = value;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x0002FE0C File Offset: 0x0002E00C
		// (set) Token: 0x06001281 RID: 4737 RVA: 0x0002FE14 File Offset: 0x0002E014
		public int Col2
		{
			get
			{
				return this.col2;
			}
			set
			{
				this.CheckRange(value, 0, 255, "col2");
				this.col2 = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x0002FE2F File Offset: 0x0002E02F
		// (set) Token: 0x06001283 RID: 4739 RVA: 0x0002FE37 File Offset: 0x0002E037
		public int Row1
		{
			get
			{
				return this.row1;
			}
			set
			{
				this.CheckRange(value, 0, 65536, "row1");
				this.row1 = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x0002FE52 File Offset: 0x0002E052
		// (set) Token: 0x06001285 RID: 4741 RVA: 0x0002FE5A File Offset: 0x0002E05A
		public int Row2
		{
			get
			{
				return this.row2;
			}
			set
			{
				this.CheckRange(value, 0, 65536, "row2");
				this.row2 = value;
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x0002FE78 File Offset: 0x0002E078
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
			this.col1 = (int)col1;
			this.row1 = row1;
			base.Dx1 = x1;
			base.Dy1 = y1;
			this.col2 = (int)col2;
			this.row2 = row2;
			base.Dx2 = x2;
			base.Dy2 = y2;
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0002FF57 File Offset: 0x0002E157
		public override bool IsHorizontallyFlipped
		{
			get
			{
				if (this.col1 == this.col2)
				{
					return base.Dx1 > base.Dx2;
				}
				return this.col1 > this.col2;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0002FF84 File Offset: 0x0002E184
		public override bool IsVerticallyFlipped
		{
			get
			{
				if (this.row1 == this.row2)
				{
					return base.Dy1 > base.Dy2;
				}
				return this.row1 > this.row2;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0002FFB1 File Offset: 0x0002E1B1
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0002FFB9 File Offset: 0x0002E1B9
		public int AnchorType
		{
			get
			{
				return this.anchorType;
			}
			set
			{
				this.anchorType = value;
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0002FFC4 File Offset: 0x0002E1C4
		private void CheckRange(int value, int minRange, int maxRange, string varName)
		{
			if (value < minRange || value > maxRange)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					varName,
					" must be between ",
					minRange,
					" and ",
					maxRange
				}));
			}
		}

		// Token: 0x0400082A RID: 2090
		private int col1;

		// Token: 0x0400082B RID: 2091
		private int row1;

		// Token: 0x0400082C RID: 2092
		private int col2;

		// Token: 0x0400082D RID: 2093
		private int row2;

		// Token: 0x0400082E RID: 2094
		private int anchorType;
	}
}
