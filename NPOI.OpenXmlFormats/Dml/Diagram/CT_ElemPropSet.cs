using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006F RID: 111
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_ElemPropSet
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x0000AD09 File Offset: 0x00008F09
		public CT_ElemPropSet()
		{
			this.styleField = new CT_ShapeStyle();
			this.presLayoutVarsField = new CT_LayoutVariablePropertySet();
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0000AD27 File Offset: 0x00008F27
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x0000AD2F File Offset: 0x00008F2F
		[XmlElement(Order = 0)]
		public CT_LayoutVariablePropertySet presLayoutVars
		{
			get
			{
				return this.presLayoutVarsField;
			}
			set
			{
				this.presLayoutVarsField = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0000AD38 File Offset: 0x00008F38
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x0000AD40 File Offset: 0x00008F40
		[XmlElement(Order = 1)]
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0000AD49 File Offset: 0x00008F49
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0000AD51 File Offset: 0x00008F51
		[XmlAttribute]
		public string presAssocID
		{
			get
			{
				return this.presAssocIDField;
			}
			set
			{
				this.presAssocIDField = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0000AD5A File Offset: 0x00008F5A
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0000AD62 File Offset: 0x00008F62
		[XmlAttribute]
		public string presName
		{
			get
			{
				return this.presNameField;
			}
			set
			{
				this.presNameField = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0000AD6B File Offset: 0x00008F6B
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0000AD73 File Offset: 0x00008F73
		[XmlAttribute]
		public string presStyleLbl
		{
			get
			{
				return this.presStyleLblField;
			}
			set
			{
				this.presStyleLblField = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0000AD7C File Offset: 0x00008F7C
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0000AD84 File Offset: 0x00008F84
		[XmlAttribute]
		public int presStyleIdx
		{
			get
			{
				return this.presStyleIdxField;
			}
			set
			{
				this.presStyleIdxField = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0000AD8D File Offset: 0x00008F8D
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0000AD95 File Offset: 0x00008F95
		[XmlIgnore]
		public bool presStyleIdxSpecified
		{
			get
			{
				return this.presStyleIdxFieldSpecified;
			}
			set
			{
				this.presStyleIdxFieldSpecified = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0000AD9E File Offset: 0x00008F9E
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0000ADA6 File Offset: 0x00008FA6
		[XmlAttribute]
		public int presStyleCnt
		{
			get
			{
				return this.presStyleCntField;
			}
			set
			{
				this.presStyleCntField = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0000ADAF File Offset: 0x00008FAF
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0000ADB7 File Offset: 0x00008FB7
		[XmlIgnore]
		public bool presStyleCntSpecified
		{
			get
			{
				return this.presStyleCntFieldSpecified;
			}
			set
			{
				this.presStyleCntFieldSpecified = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0000ADC0 File Offset: 0x00008FC0
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		[XmlAttribute]
		public string loTypeId
		{
			get
			{
				return this.loTypeIdField;
			}
			set
			{
				this.loTypeIdField = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0000ADD1 File Offset: 0x00008FD1
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x0000ADD9 File Offset: 0x00008FD9
		[XmlAttribute]
		public string loCatId
		{
			get
			{
				return this.loCatIdField;
			}
			set
			{
				this.loCatIdField = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0000ADE2 File Offset: 0x00008FE2
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x0000ADEA File Offset: 0x00008FEA
		[XmlAttribute]
		public string qsTypeId
		{
			get
			{
				return this.qsTypeIdField;
			}
			set
			{
				this.qsTypeIdField = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0000ADF3 File Offset: 0x00008FF3
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x0000ADFB File Offset: 0x00008FFB
		[XmlAttribute]
		public string qsCatId
		{
			get
			{
				return this.qsCatIdField;
			}
			set
			{
				this.qsCatIdField = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x0000AE04 File Offset: 0x00009004
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x0000AE0C File Offset: 0x0000900C
		[XmlAttribute]
		public string csTypeId
		{
			get
			{
				return this.csTypeIdField;
			}
			set
			{
				this.csTypeIdField = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0000AE15 File Offset: 0x00009015
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x0000AE1D File Offset: 0x0000901D
		[XmlAttribute]
		public string csCatId
		{
			get
			{
				return this.csCatIdField;
			}
			set
			{
				this.csCatIdField = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x0000AE26 File Offset: 0x00009026
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x0000AE2E File Offset: 0x0000902E
		[XmlAttribute]
		public bool coherent3DOff
		{
			get
			{
				return this.coherent3DOffField;
			}
			set
			{
				this.coherent3DOffField = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0000AE37 File Offset: 0x00009037
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0000AE3F File Offset: 0x0000903F
		[XmlIgnore]
		public bool coherent3DOffSpecified
		{
			get
			{
				return this.coherent3DOffFieldSpecified;
			}
			set
			{
				this.coherent3DOffFieldSpecified = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0000AE48 File Offset: 0x00009048
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0000AE50 File Offset: 0x00009050
		[XmlAttribute]
		public string phldrT
		{
			get
			{
				return this.phldrTField;
			}
			set
			{
				this.phldrTField = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0000AE59 File Offset: 0x00009059
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x0000AE61 File Offset: 0x00009061
		[XmlAttribute]
		public bool phldr
		{
			get
			{
				return this.phldrField;
			}
			set
			{
				this.phldrField = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000AE6A File Offset: 0x0000906A
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x0000AE72 File Offset: 0x00009072
		[XmlIgnore]
		public bool phldrSpecified
		{
			get
			{
				return this.phldrFieldSpecified;
			}
			set
			{
				this.phldrFieldSpecified = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0000AE7B File Offset: 0x0000907B
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x0000AE83 File Offset: 0x00009083
		[XmlAttribute]
		public int custAng
		{
			get
			{
				return this.custAngField;
			}
			set
			{
				this.custAngField = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x0000AE8C File Offset: 0x0000908C
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x0000AE94 File Offset: 0x00009094
		[XmlIgnore]
		public bool custAngSpecified
		{
			get
			{
				return this.custAngFieldSpecified;
			}
			set
			{
				this.custAngFieldSpecified = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x0000AE9D File Offset: 0x0000909D
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x0000AEA5 File Offset: 0x000090A5
		[XmlAttribute]
		public bool custFlipVert
		{
			get
			{
				return this.custFlipVertField;
			}
			set
			{
				this.custFlipVertField = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0000AEAE File Offset: 0x000090AE
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0000AEB6 File Offset: 0x000090B6
		[XmlIgnore]
		public bool custFlipVertSpecified
		{
			get
			{
				return this.custFlipVertFieldSpecified;
			}
			set
			{
				this.custFlipVertFieldSpecified = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000AEBF File Offset: 0x000090BF
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x0000AEC7 File Offset: 0x000090C7
		[XmlAttribute]
		public bool custFlipHor
		{
			get
			{
				return this.custFlipHorField;
			}
			set
			{
				this.custFlipHorField = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000AED0 File Offset: 0x000090D0
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0000AED8 File Offset: 0x000090D8
		[XmlIgnore]
		public bool custFlipHorSpecified
		{
			get
			{
				return this.custFlipHorFieldSpecified;
			}
			set
			{
				this.custFlipHorFieldSpecified = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000AEE1 File Offset: 0x000090E1
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000AEE9 File Offset: 0x000090E9
		[XmlAttribute]
		public int custSzX
		{
			get
			{
				return this.custSzXField;
			}
			set
			{
				this.custSzXField = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000AEF2 File Offset: 0x000090F2
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000AEFA File Offset: 0x000090FA
		[XmlIgnore]
		public bool custSzXSpecified
		{
			get
			{
				return this.custSzXFieldSpecified;
			}
			set
			{
				this.custSzXFieldSpecified = value;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000AF03 File Offset: 0x00009103
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x0000AF0B File Offset: 0x0000910B
		[XmlAttribute]
		public int custSzY
		{
			get
			{
				return this.custSzYField;
			}
			set
			{
				this.custSzYField = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0000AF14 File Offset: 0x00009114
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x0000AF1C File Offset: 0x0000911C
		[XmlIgnore]
		public bool custSzYSpecified
		{
			get
			{
				return this.custSzYFieldSpecified;
			}
			set
			{
				this.custSzYFieldSpecified = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x0000AF25 File Offset: 0x00009125
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0000AF2D File Offset: 0x0000912D
		[XmlAttribute]
		public int custScaleX
		{
			get
			{
				return this.custScaleXField;
			}
			set
			{
				this.custScaleXField = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x0000AF36 File Offset: 0x00009136
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x0000AF3E File Offset: 0x0000913E
		[XmlIgnore]
		public bool custScaleXSpecified
		{
			get
			{
				return this.custScaleXFieldSpecified;
			}
			set
			{
				this.custScaleXFieldSpecified = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000AF47 File Offset: 0x00009147
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x0000AF4F File Offset: 0x0000914F
		[XmlAttribute]
		public int custScaleY
		{
			get
			{
				return this.custScaleYField;
			}
			set
			{
				this.custScaleYField = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000AF58 File Offset: 0x00009158
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x0000AF60 File Offset: 0x00009160
		[XmlIgnore]
		public bool custScaleYSpecified
		{
			get
			{
				return this.custScaleYFieldSpecified;
			}
			set
			{
				this.custScaleYFieldSpecified = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x0000AF69 File Offset: 0x00009169
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x0000AF71 File Offset: 0x00009171
		[XmlAttribute]
		public bool custT
		{
			get
			{
				return this.custTField;
			}
			set
			{
				this.custTField = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000AF7A File Offset: 0x0000917A
		// (set) Token: 0x06000474 RID: 1140 RVA: 0x0000AF82 File Offset: 0x00009182
		[XmlIgnore]
		public bool custTSpecified
		{
			get
			{
				return this.custTFieldSpecified;
			}
			set
			{
				this.custTFieldSpecified = value;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x0000AF8B File Offset: 0x0000918B
		// (set) Token: 0x06000476 RID: 1142 RVA: 0x0000AF93 File Offset: 0x00009193
		[XmlAttribute]
		public int custLinFactX
		{
			get
			{
				return this.custLinFactXField;
			}
			set
			{
				this.custLinFactXField = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000AF9C File Offset: 0x0000919C
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000AFA4 File Offset: 0x000091A4
		[XmlIgnore]
		public bool custLinFactXSpecified
		{
			get
			{
				return this.custLinFactXFieldSpecified;
			}
			set
			{
				this.custLinFactXFieldSpecified = value;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0000AFAD File Offset: 0x000091AD
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x0000AFB5 File Offset: 0x000091B5
		[XmlAttribute]
		public int custLinFactY
		{
			get
			{
				return this.custLinFactYField;
			}
			set
			{
				this.custLinFactYField = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x0000AFBE File Offset: 0x000091BE
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x0000AFC6 File Offset: 0x000091C6
		[XmlIgnore]
		public bool custLinFactYSpecified
		{
			get
			{
				return this.custLinFactYFieldSpecified;
			}
			set
			{
				this.custLinFactYFieldSpecified = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x0000AFCF File Offset: 0x000091CF
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x0000AFD7 File Offset: 0x000091D7
		[XmlAttribute]
		public int custLinFactNeighborX
		{
			get
			{
				return this.custLinFactNeighborXField;
			}
			set
			{
				this.custLinFactNeighborXField = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x0000AFE0 File Offset: 0x000091E0
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x0000AFE8 File Offset: 0x000091E8
		[XmlIgnore]
		public bool custLinFactNeighborXSpecified
		{
			get
			{
				return this.custLinFactNeighborXFieldSpecified;
			}
			set
			{
				this.custLinFactNeighborXFieldSpecified = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x0000AFF1 File Offset: 0x000091F1
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x0000AFF9 File Offset: 0x000091F9
		[XmlAttribute]
		public int custLinFactNeighborY
		{
			get
			{
				return this.custLinFactNeighborYField;
			}
			set
			{
				this.custLinFactNeighborYField = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x0000B002 File Offset: 0x00009202
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x0000B00A File Offset: 0x0000920A
		[XmlIgnore]
		public bool custLinFactNeighborYSpecified
		{
			get
			{
				return this.custLinFactNeighborYFieldSpecified;
			}
			set
			{
				this.custLinFactNeighborYFieldSpecified = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0000B013 File Offset: 0x00009213
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0000B01B File Offset: 0x0000921B
		[XmlAttribute]
		public int custRadScaleRad
		{
			get
			{
				return this.custRadScaleRadField;
			}
			set
			{
				this.custRadScaleRadField = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000B024 File Offset: 0x00009224
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x0000B02C File Offset: 0x0000922C
		[XmlIgnore]
		public bool custRadScaleRadSpecified
		{
			get
			{
				return this.custRadScaleRadFieldSpecified;
			}
			set
			{
				this.custRadScaleRadFieldSpecified = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x0000B035 File Offset: 0x00009235
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x0000B03D File Offset: 0x0000923D
		[XmlAttribute]
		public int custRadScaleInc
		{
			get
			{
				return this.custRadScaleIncField;
			}
			set
			{
				this.custRadScaleIncField = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0000B046 File Offset: 0x00009246
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x0000B04E File Offset: 0x0000924E
		[XmlIgnore]
		public bool custRadScaleIncSpecified
		{
			get
			{
				return this.custRadScaleIncFieldSpecified;
			}
			set
			{
				this.custRadScaleIncFieldSpecified = value;
			}
		}

		// Token: 0x040002A1 RID: 673
		private CT_LayoutVariablePropertySet presLayoutVarsField;

		// Token: 0x040002A2 RID: 674
		private CT_ShapeStyle styleField;

		// Token: 0x040002A3 RID: 675
		private string presAssocIDField;

		// Token: 0x040002A4 RID: 676
		private string presNameField;

		// Token: 0x040002A5 RID: 677
		private string presStyleLblField;

		// Token: 0x040002A6 RID: 678
		private int presStyleIdxField;

		// Token: 0x040002A7 RID: 679
		private bool presStyleIdxFieldSpecified;

		// Token: 0x040002A8 RID: 680
		private int presStyleCntField;

		// Token: 0x040002A9 RID: 681
		private bool presStyleCntFieldSpecified;

		// Token: 0x040002AA RID: 682
		private string loTypeIdField;

		// Token: 0x040002AB RID: 683
		private string loCatIdField;

		// Token: 0x040002AC RID: 684
		private string qsTypeIdField;

		// Token: 0x040002AD RID: 685
		private string qsCatIdField;

		// Token: 0x040002AE RID: 686
		private string csTypeIdField;

		// Token: 0x040002AF RID: 687
		private string csCatIdField;

		// Token: 0x040002B0 RID: 688
		private bool coherent3DOffField;

		// Token: 0x040002B1 RID: 689
		private bool coherent3DOffFieldSpecified;

		// Token: 0x040002B2 RID: 690
		private string phldrTField;

		// Token: 0x040002B3 RID: 691
		private bool phldrField;

		// Token: 0x040002B4 RID: 692
		private bool phldrFieldSpecified;

		// Token: 0x040002B5 RID: 693
		private int custAngField;

		// Token: 0x040002B6 RID: 694
		private bool custAngFieldSpecified;

		// Token: 0x040002B7 RID: 695
		private bool custFlipVertField;

		// Token: 0x040002B8 RID: 696
		private bool custFlipVertFieldSpecified;

		// Token: 0x040002B9 RID: 697
		private bool custFlipHorField;

		// Token: 0x040002BA RID: 698
		private bool custFlipHorFieldSpecified;

		// Token: 0x040002BB RID: 699
		private int custSzXField;

		// Token: 0x040002BC RID: 700
		private bool custSzXFieldSpecified;

		// Token: 0x040002BD RID: 701
		private int custSzYField;

		// Token: 0x040002BE RID: 702
		private bool custSzYFieldSpecified;

		// Token: 0x040002BF RID: 703
		private int custScaleXField;

		// Token: 0x040002C0 RID: 704
		private bool custScaleXFieldSpecified;

		// Token: 0x040002C1 RID: 705
		private int custScaleYField;

		// Token: 0x040002C2 RID: 706
		private bool custScaleYFieldSpecified;

		// Token: 0x040002C3 RID: 707
		private bool custTField;

		// Token: 0x040002C4 RID: 708
		private bool custTFieldSpecified;

		// Token: 0x040002C5 RID: 709
		private int custLinFactXField;

		// Token: 0x040002C6 RID: 710
		private bool custLinFactXFieldSpecified;

		// Token: 0x040002C7 RID: 711
		private int custLinFactYField;

		// Token: 0x040002C8 RID: 712
		private bool custLinFactYFieldSpecified;

		// Token: 0x040002C9 RID: 713
		private int custLinFactNeighborXField;

		// Token: 0x040002CA RID: 714
		private bool custLinFactNeighborXFieldSpecified;

		// Token: 0x040002CB RID: 715
		private int custLinFactNeighborYField;

		// Token: 0x040002CC RID: 716
		private bool custLinFactNeighborYFieldSpecified;

		// Token: 0x040002CD RID: 717
		private int custRadScaleRadField;

		// Token: 0x040002CE RID: 718
		private bool custRadScaleRadFieldSpecified;

		// Token: 0x040002CF RID: 719
		private int custRadScaleIncField;

		// Token: 0x040002D0 RID: 720
		private bool custRadScaleIncFieldSpecified;
	}
}
