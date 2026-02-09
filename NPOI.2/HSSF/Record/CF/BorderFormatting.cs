using System;
using System.Text;
using NPOI.Util;

namespace NPOI.HSSF.Record.CF
{
	// Token: 0x02000338 RID: 824
	public class BorderFormatting
	{
		// Token: 0x06001EC7 RID: 7879 RVA: 0x00058A89 File Offset: 0x00056C89
		public BorderFormatting()
		{
			this.field_13_border_styles1 = 0;
			this.field_14_border_styles2 = 0;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x00058A9F File Offset: 0x00056C9F
		public BorderFormatting(RecordInputStream in1)
		{
			this.field_13_border_styles1 = in1.ReadInt();
			this.field_14_border_styles2 = in1.ReadInt();
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x00058ABF File Offset: 0x00056CBF
		// (set) Token: 0x06001ECA RID: 7882 RVA: 0x00058AD2 File Offset: 0x00056CD2
		public short BorderLeft
		{
			get
			{
				return (short)BorderFormatting.bordLeftLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordLeftLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x00058AEB File Offset: 0x00056CEB
		// (set) Token: 0x06001ECC RID: 7884 RVA: 0x00058AFE File Offset: 0x00056CFE
		public short BorderRight
		{
			get
			{
				return (short)BorderFormatting.bordRightLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordRightLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x00058B17 File Offset: 0x00056D17
		// (set) Token: 0x06001ECE RID: 7886 RVA: 0x00058B2A File Offset: 0x00056D2A
		public short BorderTop
		{
			get
			{
				return (short)BorderFormatting.bordTopLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordTopLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x00058B43 File Offset: 0x00056D43
		// (set) Token: 0x06001ED0 RID: 7888 RVA: 0x00058B56 File Offset: 0x00056D56
		public short BorderBottom
		{
			get
			{
				return (short)BorderFormatting.bordBottomLineStyle.GetValue(this.field_13_border_styles1);
			}
			set
			{
				this.field_13_border_styles1 = BorderFormatting.bordBottomLineStyle.SetValue(this.field_13_border_styles1, (int)value);
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x00058B6F File Offset: 0x00056D6F
		// (set) Token: 0x06001ED2 RID: 7890 RVA: 0x00058B82 File Offset: 0x00056D82
		public short BorderDiagonal
		{
			get
			{
				return (short)BorderFormatting.bordDiagLineStyle.GetValue(this.field_14_border_styles2);
			}
			set
			{
				this.field_14_border_styles2 = BorderFormatting.bordDiagLineStyle.SetValue(this.field_14_border_styles2, (int)value);
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x00058B9B File Offset: 0x00056D9B
		// (set) Token: 0x06001ED4 RID: 7892 RVA: 0x00058BAE File Offset: 0x00056DAE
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

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x00058BC7 File Offset: 0x00056DC7
		// (set) Token: 0x06001ED6 RID: 7894 RVA: 0x00058BDA File Offset: 0x00056DDA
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x00058BF3 File Offset: 0x00056DF3
		// (set) Token: 0x06001ED8 RID: 7896 RVA: 0x00058C06 File Offset: 0x00056E06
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

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x00058C1F File Offset: 0x00056E1F
		// (set) Token: 0x06001EDA RID: 7898 RVA: 0x00058C32 File Offset: 0x00056E32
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

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x00058C4B File Offset: 0x00056E4B
		// (set) Token: 0x06001EDC RID: 7900 RVA: 0x00058C5E File Offset: 0x00056E5E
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

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x00058C77 File Offset: 0x00056E77
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x00058C89 File Offset: 0x00056E89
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

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x00058CA2 File Offset: 0x00056EA2
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x00058CB4 File Offset: 0x00056EB4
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

		// Token: 0x06001EE1 RID: 7905 RVA: 0x00058CD0 File Offset: 0x00056ED0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("    [Border Formatting]\n");
			stringBuilder.Append("          .lftln     = ").Append(StringUtil.ToHexString(this.BorderLeft)).Append("\n");
			stringBuilder.Append("          .rgtln     = ").Append(StringUtil.ToHexString(this.BorderRight)).Append("\n");
			stringBuilder.Append("          .topln     = ").Append(StringUtil.ToHexString(this.BorderTop)).Append("\n");
			stringBuilder.Append("          .btmln     = ").Append(StringUtil.ToHexString(this.BorderBottom)).Append("\n");
			stringBuilder.Append("          .leftborder= ").Append(StringUtil.ToHexString(this.LeftBorderColor)).Append("\n");
			stringBuilder.Append("          .rghtborder= ").Append(StringUtil.ToHexString(this.RightBorderColor)).Append("\n");
			stringBuilder.Append("          .topborder= ").Append(StringUtil.ToHexString(this.TopBorderColor)).Append("\n");
			stringBuilder.Append("          .bottomborder= ").Append(StringUtil.ToHexString(this.BottomBorderColor)).Append("\n");
			stringBuilder.Append("          .fwdiag= ").Append(this.IsForwardDiagonalOn).Append("\n");
			stringBuilder.Append("          .bwdiag= ").Append(this.IsBackwardDiagonalOn).Append("\n");
			stringBuilder.Append("    [/Border Formatting]\n");
			return stringBuilder.ToString();
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x00058E74 File Offset: 0x00057074
		public object Clone()
		{
			return new BorderFormatting
			{
				field_13_border_styles1 = this.field_13_border_styles1,
				field_14_border_styles2 = this.field_14_border_styles2
			};
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x00058EA0 File Offset: 0x000570A0
		public int Serialize(int offset, byte[] data)
		{
			LittleEndian.PutInt(data, offset, this.field_13_border_styles1);
			offset += 4;
			LittleEndian.PutInt(data, offset, this.field_14_border_styles2);
			offset += 4;
			return 8;
		}

		// Token: 0x04000EE2 RID: 3810
		public static short BORDER_NONE = 0;

		// Token: 0x04000EE3 RID: 3811
		public static short BORDER_THIN = 1;

		// Token: 0x04000EE4 RID: 3812
		public static short BORDER_MEDIUM = 2;

		// Token: 0x04000EE5 RID: 3813
		public static short BORDER_DASHED = 3;

		// Token: 0x04000EE6 RID: 3814
		public static short BORDER_HAIR = 4;

		// Token: 0x04000EE7 RID: 3815
		public static short BORDER_THICK = 5;

		// Token: 0x04000EE8 RID: 3816
		public static short BORDER_DOUBLE = 6;

		// Token: 0x04000EE9 RID: 3817
		public static short BORDER_DOTTED = 7;

		// Token: 0x04000EEA RID: 3818
		public static short BORDER_MEDIUM_DASHED = 8;

		// Token: 0x04000EEB RID: 3819
		public static short BORDER_DASH_DOT = 9;

		// Token: 0x04000EEC RID: 3820
		public static short BORDER_MEDIUM_DASH_DOT = 10;

		// Token: 0x04000EED RID: 3821
		public static short BORDER_DASH_DOT_DOT = 11;

		// Token: 0x04000EEE RID: 3822
		public static short BORDER_MEDIUM_DASH_DOT_DOT = 12;

		// Token: 0x04000EEF RID: 3823
		public static short BORDER_SLANTED_DASH_DOT = 13;

		// Token: 0x04000EF0 RID: 3824
		private int field_13_border_styles1;

		// Token: 0x04000EF1 RID: 3825
		private static BitField bordLeftLineStyle = BitFieldFactory.GetInstance(15);

		// Token: 0x04000EF2 RID: 3826
		private static BitField bordRightLineStyle = BitFieldFactory.GetInstance(240);

		// Token: 0x04000EF3 RID: 3827
		private static BitField bordTopLineStyle = BitFieldFactory.GetInstance(3840);

		// Token: 0x04000EF4 RID: 3828
		private static BitField bordBottomLineStyle = BitFieldFactory.GetInstance(61440);

		// Token: 0x04000EF5 RID: 3829
		private static BitField bordLeftLineColor = BitFieldFactory.GetInstance(8323072);

		// Token: 0x04000EF6 RID: 3830
		private static BitField bordRightLineColor = BitFieldFactory.GetInstance(1065353216);

		// Token: 0x04000EF7 RID: 3831
		private static BitField bordTlBrLineOnOff = BitFieldFactory.GetInstance(1073741824);

		// Token: 0x04000EF8 RID: 3832
		private static BitField bordBlTrtLineOnOff = BitFieldFactory.GetInstance(int.MinValue);

		// Token: 0x04000EF9 RID: 3833
		private int field_14_border_styles2;

		// Token: 0x04000EFA RID: 3834
		private static BitField bordTopLineColor = BitFieldFactory.GetInstance(127);

		// Token: 0x04000EFB RID: 3835
		private static BitField bordBottomLineColor = BitFieldFactory.GetInstance(16256);

		// Token: 0x04000EFC RID: 3836
		private static BitField bordDiagLineColor = BitFieldFactory.GetInstance(2080768);

		// Token: 0x04000EFD RID: 3837
		private static BitField bordDiagLineStyle = BitFieldFactory.GetInstance(31457280);
	}
}
