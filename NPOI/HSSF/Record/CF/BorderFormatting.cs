using System;
using System.Text;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x020001C5 RID: 453
	public class BorderFormatting
	{
		// Token: 0x06000F61 RID: 3937 RVA: 0x0003AB1B File Offset: 0x00038D1B
		public BorderFormatting()
		{
			this.field_13_border_styles1 = 0;
			this.field_14_border_styles2 = 0;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0003AB31 File Offset: 0x00038D31
		public BorderFormatting(RecordInputStream in1)
		{
			this.field_13_border_styles1 = in1.ReadInt();
			this.field_14_border_styles2 = in1.ReadInt();
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0003AB51 File Offset: 0x00038D51
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0003AB64 File Offset: 0x00038D64
		public BorderStyle BorderLeft
		{
			get
			{
				return (BorderStyle)BorderFormatting.bordLeftLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordLeftLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0003AB7D File Offset: 0x00038D7D
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0003AB90 File Offset: 0x00038D90
		public BorderStyle BorderRight
		{
			get
			{
				return (BorderStyle)BorderFormatting.bordRightLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordRightLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0003ABA9 File Offset: 0x00038DA9
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x0003ABBC File Offset: 0x00038DBC
		public BorderStyle BorderTop
		{
			get
			{
				return (BorderStyle)BorderFormatting.bordTopLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordTopLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0003ABD5 File Offset: 0x00038DD5
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0003ABE8 File Offset: 0x00038DE8
		public BorderStyle BorderBottom
		{
			get
			{
				return (BorderStyle)BorderFormatting.bordBottomLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordBottomLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0003AC01 File Offset: 0x00038E01
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x0003AC14 File Offset: 0x00038E14
		public BorderStyle BorderDiagonal
		{
			get
			{
				return (BorderStyle)BorderFormatting.bordDiagLineStyle.GetValue(this.field_14_border_styles2);
			}
			set
			{
				this.field_14_border_styles2 = BorderFormatting.bordDiagLineStyle.SetValue(this.field_14_border_styles2, (int)value);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0003AC2D File Offset: 0x00038E2D
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x0003AC40 File Offset: 0x00038E40
		public short LeftBorderColor
		{
			get
			{
				return (short)BorderFormatting.bordLeftLineColor.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordLeftLineColor.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x0003AC59 File Offset: 0x00038E59
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x0003AC6C File Offset: 0x00038E6C
		public short RightBorderColor
		{
			get
			{
				return (short)BorderFormatting.bordRightLineColor.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordRightLineColor.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0003AC85 File Offset: 0x00038E85
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x0003AC98 File Offset: 0x00038E98
		public short TopBorderColor
		{
			get
			{
				return (short)BorderFormatting.bordTopLineColor.GetValue(this.field_14_border_styles2);
			}
			set
			{
				this.field_14_border_styles2 = BorderFormatting.bordTopLineColor.SetValue(this.field_14_border_styles2, (int)value);
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x0003ACB1 File Offset: 0x00038EB1
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x0003ACC4 File Offset: 0x00038EC4
		public short BottomBorderColor
		{
			get
			{
				return (short)BorderFormatting.bordBottomLineColor.GetValue(this.field_14_border_styles2);
			}
			set
			{
				this.field_14_border_styles2 = BorderFormatting.bordBottomLineColor.SetValue(this.field_14_border_styles2, (int)value);
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0003ACDD File Offset: 0x00038EDD
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x0003ACF0 File Offset: 0x00038EF0
		public short DiagonalBorderColor
		{
			get
			{
				return (short)BorderFormatting.bordDiagLineColor.GetValue(this.field_14_border_styles2);
			}
			set
			{
				this.field_14_border_styles2 = BorderFormatting.bordDiagLineColor.SetValue(this.field_14_border_styles2, (int)value);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x0003AD09 File Offset: 0x00038F09
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x0003AD1B File Offset: 0x00038F1B
		public bool IsForwardDiagonalOn
		{
			get
			{
				return BorderFormatting.bordBlTrtLineOnOff.IsSet(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordBlTrtLineOnOff.SetBoolean(this.field_13_border_styles1, value);
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0003AD34 File Offset: 0x00038F34
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x0003AD46 File Offset: 0x00038F46
		public bool IsBackwardDiagonalOn
		{
			get
			{
				return BorderFormatting.bordTlBrLineOnOff.IsSet(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordTlBrLineOnOff.SetBoolean(this.field_13_border_styles1, value);
			}
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x0003AD60 File Offset: 0x00038F60
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    [Border Formatting]\n");
			stringBuilder.Append("          .lftln     = ").Append(StringUtil.ToHexString((int)this.BorderLeft)).Append("\n");
			stringBuilder.Append("          .rgtln     = ").Append(StringUtil.ToHexString((int)this.BorderRight)).Append("\n");
			stringBuilder.Append("          .topln     = ").Append(StringUtil.ToHexString((int)this.BorderTop)).Append("\n");
			stringBuilder.Append("          .btmln     = ").Append(StringUtil.ToHexString((int)this.BorderBottom)).Append("\n");
			stringBuilder.Append("          .leftborder= ").Append(StringUtil.ToHexString(this.LeftBorderColor)).Append("\n");
			stringBuilder.Append("          .rghtborder= ").Append(StringUtil.ToHexString(this.RightBorderColor)).Append("\n");
			stringBuilder.Append("          .topborder= ").Append(StringUtil.ToHexString(this.TopBorderColor)).Append("\n");
			stringBuilder.Append("          .bottomborder= ").Append(StringUtil.ToHexString(this.BottomBorderColor)).Append("\n");
			stringBuilder.Append("          .fwdiag= ").Append(this.IsForwardDiagonalOn).Append("\n");
			stringBuilder.Append("          .bwdiag= ").Append(this.IsBackwardDiagonalOn).Append("\n");
			stringBuilder.Append("    [/Border Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x0003AF04 File Offset: 0x00039104
		public object Clone()
		{
			return new BorderFormatting
			{
				field_13_border_styles1 = this.field_13_border_styles1,
				field_14_border_styles2 = this.field_14_border_styles2
			};
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0003AF30 File Offset: 0x00039130
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutInt(data, offset, this.field_13_border_styles1);
			offset += 4;
			LittleEndian.PutInt(data, offset, this.field_14_border_styles2);
			offset += 4;
			return 8;
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0003AF57 File Offset: 0x00039157
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.WriteInt(this.field_13_border_styles1);
			out1.WriteInt(this.field_14_border_styles2);
		}

		// Token: 0x040008F1 RID: 2289
		private int field_13_border_styles1;

		// Token: 0x040008F2 RID: 2290
		private static BitField bordLeftLineStyle = BitFieldFactory.GetInstance(15);

		// Token: 0x040008F3 RID: 2291
		private static BitField bordRightLineStyle = BitFieldFactory.GetInstance(240);

		// Token: 0x040008F4 RID: 2292
		private static BitField bordTopLineStyle = BitFieldFactory.GetInstance(3840);

		// Token: 0x040008F5 RID: 2293
		private static BitField bordBottomLineStyle = BitFieldFactory.GetInstance(61440);

		// Token: 0x040008F6 RID: 2294
		private static BitField bordLeftLineColor = BitFieldFactory.GetInstance(8323072);

		// Token: 0x040008F7 RID: 2295
		private static BitField bordRightLineColor = BitFieldFactory.GetInstance(1065353216);

		// Token: 0x040008F8 RID: 2296
		private static BitField bordTlBrLineOnOff = BitFieldFactory.GetInstance(1073741824);

		// Token: 0x040008F9 RID: 2297
		private static BitField bordBlTrtLineOnOff = BitFieldFactory.GetInstance(int.MinValue);

		// Token: 0x040008FA RID: 2298
		private int field_14_border_styles2;

		// Token: 0x040008FB RID: 2299
		private static BitField bordTopLineColor = BitFieldFactory.GetInstance(127);

		// Token: 0x040008FC RID: 2300
		private static BitField bordBottomLineColor = BitFieldFactory.GetInstance(16256);

		// Token: 0x040008FD RID: 2301
		private static BitField bordDiagLineColor = BitFieldFactory.GetInstance(2080768);

		// Token: 0x040008FE RID: 2302
		private static BitField bordDiagLineStyle = BitFieldFactory.GetInstance(31457280);
	}
}
