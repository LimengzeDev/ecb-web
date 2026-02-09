using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000127 RID: 295
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TableCellProperties
	{
		// Token: 0x06000B25 RID: 2853 RVA: 0x00019AB0 File Offset: 0x00017CB0
		public CT_TableCellProperties()
		{
			this.marLField = 91440;
			this.marRField = 91440;
			this.marTField = 45720;
			this.marBField = 45720;
			this.vertField = ST_TextVerticalType.horz;
			this.anchorField = ST_TextAnchoringType.t;
			this.anchorCtrField = false;
			this.horzOverflowField = ST_TextHorzOverflowType.clip;
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00019B0B File Offset: 0x00017D0B
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00019B13 File Offset: 0x00017D13
		[XmlElement(Order = 0)]
		public CT_LineProperties lnL
		{
			get
			{
				return this.lnLField;
			}
			set
			{
				this.lnLField = value;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00019B1C File Offset: 0x00017D1C
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00019B24 File Offset: 0x00017D24
		[XmlElement(Order = 1)]
		public CT_LineProperties lnR
		{
			get
			{
				return this.lnRField;
			}
			set
			{
				this.lnRField = value;
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00019B2D File Offset: 0x00017D2D
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00019B35 File Offset: 0x00017D35
		[XmlElement(Order = 2)]
		public CT_LineProperties lnT
		{
			get
			{
				return this.lnTField;
			}
			set
			{
				this.lnTField = value;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00019B3E File Offset: 0x00017D3E
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x00019B46 File Offset: 0x00017D46
		[XmlElement(Order = 3)]
		public CT_LineProperties lnB
		{
			get
			{
				return this.lnBField;
			}
			set
			{
				this.lnBField = value;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00019B4F File Offset: 0x00017D4F
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00019B57 File Offset: 0x00017D57
		[XmlElement(Order = 4)]
		public CT_LineProperties lnTlToBr
		{
			get
			{
				return this.lnTlToBrField;
			}
			set
			{
				this.lnTlToBrField = value;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00019B60 File Offset: 0x00017D60
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00019B68 File Offset: 0x00017D68
		[XmlElement(Order = 5)]
		public CT_LineProperties lnBlToTr
		{
			get
			{
				return this.lnBlToTrField;
			}
			set
			{
				this.lnBlToTrField = value;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00019B71 File Offset: 0x00017D71
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00019B79 File Offset: 0x00017D79
		[XmlElement(Order = 6)]
		public CT_Cell3D cell3D
		{
			get
			{
				return this.cell3DField;
			}
			set
			{
				this.cell3DField = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00019B82 File Offset: 0x00017D82
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00019B8A File Offset: 0x00017D8A
		[XmlElement(Order = 7)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00019B93 File Offset: 0x00017D93
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00019B9B File Offset: 0x00017D9B
		[XmlElement(Order = 8)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00019BA4 File Offset: 0x00017DA4
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x00019BAC File Offset: 0x00017DAC
		[XmlElement(Order = 9)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00019BB5 File Offset: 0x00017DB5
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00019BBD File Offset: 0x00017DBD
		[XmlElement(Order = 10)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00019BC6 File Offset: 0x00017DC6
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00019BCE File Offset: 0x00017DCE
		[XmlElement(Order = 11)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00019BD7 File Offset: 0x00017DD7
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00019BDF File Offset: 0x00017DDF
		[XmlElement(Order = 12)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00019BE8 File Offset: 0x00017DE8
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00019BF0 File Offset: 0x00017DF0
		[XmlElement(Order = 13)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00019BF9 File Offset: 0x00017DF9
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00019C01 File Offset: 0x00017E01
		[XmlAttribute]
		[DefaultValue(91440)]
		public int marL
		{
			get
			{
				return this.marLField;
			}
			set
			{
				this.marLField = value;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00019C0A File Offset: 0x00017E0A
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00019C12 File Offset: 0x00017E12
		[DefaultValue(91440)]
		[XmlAttribute]
		public int marR
		{
			get
			{
				return this.marRField;
			}
			set
			{
				this.marRField = value;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00019C1B File Offset: 0x00017E1B
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x00019C23 File Offset: 0x00017E23
		[XmlAttribute]
		[DefaultValue(45720)]
		public int marT
		{
			get
			{
				return this.marTField;
			}
			set
			{
				this.marTField = value;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00019C2C File Offset: 0x00017E2C
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x00019C34 File Offset: 0x00017E34
		[DefaultValue(45720)]
		[XmlAttribute]
		public int marB
		{
			get
			{
				return this.marBField;
			}
			set
			{
				this.marBField = value;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00019C3D File Offset: 0x00017E3D
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x00019C45 File Offset: 0x00017E45
		[XmlAttribute]
		[DefaultValue(ST_TextVerticalType.horz)]
		public ST_TextVerticalType vert
		{
			get
			{
				return this.vertField;
			}
			set
			{
				this.vertField = value;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x00019C4E File Offset: 0x00017E4E
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x00019C56 File Offset: 0x00017E56
		[XmlAttribute]
		[DefaultValue(ST_TextAnchoringType.t)]
		public ST_TextAnchoringType anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00019C5F File Offset: 0x00017E5F
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00019C67 File Offset: 0x00017E67
		[XmlAttribute]
		[DefaultValue(false)]
		public bool anchorCtr
		{
			get
			{
				return this.anchorCtrField;
			}
			set
			{
				this.anchorCtrField = value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00019C70 File Offset: 0x00017E70
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x00019C78 File Offset: 0x00017E78
		[DefaultValue(ST_TextHorzOverflowType.clip)]
		[XmlAttribute]
		public ST_TextHorzOverflowType horzOverflow
		{
			get
			{
				return this.horzOverflowField;
			}
			set
			{
				this.horzOverflowField = value;
			}
		}

		// Token: 0x040005B9 RID: 1465
		private CT_LineProperties lnLField;

		// Token: 0x040005BA RID: 1466
		private CT_LineProperties lnRField;

		// Token: 0x040005BB RID: 1467
		private CT_LineProperties lnTField;

		// Token: 0x040005BC RID: 1468
		private CT_LineProperties lnBField;

		// Token: 0x040005BD RID: 1469
		private CT_LineProperties lnTlToBrField;

		// Token: 0x040005BE RID: 1470
		private CT_LineProperties lnBlToTrField;

		// Token: 0x040005BF RID: 1471
		private CT_Cell3D cell3DField;

		// Token: 0x040005C0 RID: 1472
		private CT_NoFillProperties noFillField;

		// Token: 0x040005C1 RID: 1473
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x040005C2 RID: 1474
		private CT_GradientFillProperties gradFillField;

		// Token: 0x040005C3 RID: 1475
		private CT_BlipFillProperties blipFillField;

		// Token: 0x040005C4 RID: 1476
		private CT_PatternFillProperties pattFillField;

		// Token: 0x040005C5 RID: 1477
		private CT_GroupFillProperties grpFillField;

		// Token: 0x040005C6 RID: 1478
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005C7 RID: 1479
		private int marLField;

		// Token: 0x040005C8 RID: 1480
		private int marRField;

		// Token: 0x040005C9 RID: 1481
		private int marTField;

		// Token: 0x040005CA RID: 1482
		private int marBField;

		// Token: 0x040005CB RID: 1483
		private ST_TextVerticalType vertField;

		// Token: 0x040005CC RID: 1484
		private ST_TextAnchoringType anchorField;

		// Token: 0x040005CD RID: 1485
		private bool anchorCtrField;

		// Token: 0x040005CE RID: 1486
		private ST_TextHorzOverflowType horzOverflowField;
	}
}
