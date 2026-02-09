using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000044 RID: 68
	public class XSSFBorderFormatting : IBorderFormatting
	{
		// Token: 0x0600029D RID: 669 RVA: 0x0000C8F3 File Offset: 0x0000AAF3
		internal XSSFBorderFormatting(CT_Border border)
		{
			this._border = border;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000C902 File Offset: 0x0000AB02
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000C924 File Offset: 0x0000AB24
		public BorderStyle BorderBottom
		{
			get
			{
				if (!this._border.IsSetBottom())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)this._border.bottom.style);
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetBottom() ? this._border.bottom : this._border.AddNewBottom();
				if (value == BorderStyle.NONE)
				{
					this._border.UnsetBottom();
					return;
				}
				ct_BorderPr.style = (ST_BorderStyle)value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000C96D File Offset: 0x0000AB6D
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000C990 File Offset: 0x0000AB90
		public BorderStyle BorderDiagonal
		{
			get
			{
				if (!this._border.IsSetDiagonal())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)this._border.diagonal.style);
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetDiagonal() ? this._border.diagonal : this._border.AddNewDiagonal();
				if (value == BorderStyle.NONE)
				{
					this._border.unsetDiagonal();
					return;
				}
				ct_BorderPr.style = (ST_BorderStyle)((short)(value + 1));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000CA00 File Offset: 0x0000AC00
		public BorderStyle BorderLeft
		{
			get
			{
				if (!this._border.IsSetLeft())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)this._border.left.style);
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetLeft() ? this._border.left : this._border.AddNewLeft();
				if (value == BorderStyle.NONE)
				{
					this._border.unsetLeft();
					return;
				}
				ct_BorderPr.style = (ST_BorderStyle)value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000CA49 File Offset: 0x0000AC49
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		public BorderStyle BorderRight
		{
			get
			{
				if (!this._border.IsSetRight())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)this._border.right.style);
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetRight() ? this._border.right : this._border.AddNewRight();
				if (value == BorderStyle.NONE)
				{
					this._border.unsetRight();
					return;
				}
				ct_BorderPr.style = (ST_BorderStyle)value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000CAB5 File Offset: 0x0000ACB5
		// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000CAD8 File Offset: 0x0000ACD8
		public BorderStyle BorderTop
		{
			get
			{
				if (!this._border.IsSetTop())
				{
					return BorderStyle.NONE;
				}
				return (BorderStyle)((short)this._border.top.style);
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetTop() ? this._border.top : this._border.AddNewTop();
				if (value == BorderStyle.NONE)
				{
					this._border.unsetTop();
					return;
				}
				ct_BorderPr.style = (ST_BorderStyle)value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000CB24 File Offset: 0x0000AD24
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000CB68 File Offset: 0x0000AD68
		public short BottomBorderColor
		{
			get
			{
				if (!this._border.IsSetBottom())
				{
					return 0;
				}
				CT_BorderPr bottom = this._border.bottom;
				if (!bottom.color.indexedSpecified)
				{
					return 0;
				}
				return (short)bottom.color.indexed;
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetBottom() ? this._border.bottom : this._border.AddNewBottom();
				ct_BorderPr.color = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
		// (set) Token: 0x060002AB RID: 683 RVA: 0x0000CBFC File Offset: 0x0000ADFC
		public short DiagonalBorderColor
		{
			get
			{
				if (!this._border.IsSetDiagonal())
				{
					return 0;
				}
				CT_BorderPr diagonal = this._border.diagonal;
				if (!diagonal.color.indexedSpecified)
				{
					return 0;
				}
				return (short)diagonal.color.indexed;
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetDiagonal() ? this._border.diagonal : this._border.AddNewDiagonal();
				ct_BorderPr.color = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000CC4C File Offset: 0x0000AE4C
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000CC90 File Offset: 0x0000AE90
		public short LeftBorderColor
		{
			get
			{
				if (!this._border.IsSetLeft())
				{
					return 0;
				}
				CT_BorderPr left = this._border.left;
				if (!left.color.indexedSpecified)
				{
					return 0;
				}
				return (short)left.color.indexed;
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetLeft() ? this._border.left : this._border.AddNewLeft();
				ct_BorderPr.color = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000CD24 File Offset: 0x0000AF24
		public short RightBorderColor
		{
			get
			{
				if (!this._border.IsSetRight())
				{
					return 0;
				}
				CT_BorderPr right = this._border.right;
				if (!right.color.indexedSpecified)
				{
					return 0;
				}
				return (short)right.color.indexed;
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetRight() ? this._border.right : this._border.AddNewRight();
				ct_BorderPr.color = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000CD74 File Offset: 0x0000AF74
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		public short TopBorderColor
		{
			get
			{
				if (!this._border.IsSetTop())
				{
					return 0;
				}
				CT_BorderPr top = this._border.top;
				if (!top.color.indexedSpecified)
				{
					return 0;
				}
				return (short)top.color.indexed;
			}
			set
			{
				CT_BorderPr ct_BorderPr = this._border.IsSetTop() ? this._border.top : this._border.AddNewTop();
				ct_BorderPr.color = new CT_Color
				{
					indexed = (uint)value,
					indexedSpecified = true
				};
			}
		}

		// Token: 0x04000105 RID: 261
		private CT_Border _border;
	}
}
