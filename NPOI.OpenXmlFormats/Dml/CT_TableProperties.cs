using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000123 RID: 291
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TableProperties
	{
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x0001986C File Offset: 0x00017A6C
		// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00019874 File Offset: 0x00017A74
		[XmlElement(Order = 0)]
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

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x0001987D File Offset: 0x00017A7D
		// (set) Token: 0x06000AEB RID: 2795 RVA: 0x00019885 File Offset: 0x00017A85
		[XmlElement(Order = 1)]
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

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x0001988E File Offset: 0x00017A8E
		// (set) Token: 0x06000AED RID: 2797 RVA: 0x00019896 File Offset: 0x00017A96
		[XmlElement(Order = 2)]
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

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000AEE RID: 2798 RVA: 0x0001989F File Offset: 0x00017A9F
		// (set) Token: 0x06000AEF RID: 2799 RVA: 0x000198A7 File Offset: 0x00017AA7
		[XmlElement(Order = 3)]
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

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x000198B0 File Offset: 0x00017AB0
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x000198B8 File Offset: 0x00017AB8
		[XmlElement(Order = 4)]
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

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x000198C1 File Offset: 0x00017AC1
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x000198C9 File Offset: 0x00017AC9
		[XmlElement(Order = 5)]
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

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x000198D2 File Offset: 0x00017AD2
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x000198DA File Offset: 0x00017ADA
		[XmlElement(Order = 6)]
		public CT_EffectList effectLst
		{
			get
			{
				return this.effectLstField;
			}
			set
			{
				this.effectLstField = value;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x000198E3 File Offset: 0x00017AE3
		// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x000198EB File Offset: 0x00017AEB
		[XmlElement(Order = 7)]
		public CT_EffectContainer effectDag
		{
			get
			{
				return this.effectDagField;
			}
			set
			{
				this.effectDagField = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x000198F4 File Offset: 0x00017AF4
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x000198FC File Offset: 0x00017AFC
		[XmlElement("tableStyleId", typeof(string), DataType = "token", Order = 8)]
		[XmlElement("tableStyle", typeof(CT_TableStyle), Order = 8)]
		public object Item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00019905 File Offset: 0x00017B05
		// (set) Token: 0x06000AFB RID: 2811 RVA: 0x0001990D File Offset: 0x00017B0D
		[XmlElement(Order = 9)]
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00019916 File Offset: 0x00017B16
		// (set) Token: 0x06000AFD RID: 2813 RVA: 0x0001991E File Offset: 0x00017B1E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool rtl
		{
			get
			{
				return this.rtlField;
			}
			set
			{
				this.rtlField = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00019927 File Offset: 0x00017B27
		// (set) Token: 0x06000AFF RID: 2815 RVA: 0x0001992F File Offset: 0x00017B2F
		[XmlAttribute]
		[DefaultValue(false)]
		public bool firstRow
		{
			get
			{
				return this.firstRowField;
			}
			set
			{
				this.firstRowField = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00019938 File Offset: 0x00017B38
		// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00019940 File Offset: 0x00017B40
		[XmlAttribute]
		[DefaultValue(false)]
		public bool firstCol
		{
			get
			{
				return this.firstColField;
			}
			set
			{
				this.firstColField = value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00019949 File Offset: 0x00017B49
		// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00019951 File Offset: 0x00017B51
		[DefaultValue(false)]
		[XmlAttribute]
		public bool lastRow
		{
			get
			{
				return this.lastRowField;
			}
			set
			{
				this.lastRowField = value;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000B04 RID: 2820 RVA: 0x0001995A File Offset: 0x00017B5A
		// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00019962 File Offset: 0x00017B62
		[DefaultValue(false)]
		[XmlAttribute]
		public bool lastCol
		{
			get
			{
				return this.lastColField;
			}
			set
			{
				this.lastColField = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000B06 RID: 2822 RVA: 0x0001996B File Offset: 0x00017B6B
		// (set) Token: 0x06000B07 RID: 2823 RVA: 0x00019973 File Offset: 0x00017B73
		[DefaultValue(false)]
		[XmlAttribute]
		public bool bandRow
		{
			get
			{
				return this.bandRowField;
			}
			set
			{
				this.bandRowField = value;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x0001997C File Offset: 0x00017B7C
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x00019984 File Offset: 0x00017B84
		[DefaultValue(false)]
		[XmlAttribute]
		public bool bandCol
		{
			get
			{
				return this.bandColField;
			}
			set
			{
				this.bandColField = value;
			}
		}

		// Token: 0x0400059C RID: 1436
		private CT_NoFillProperties noFillField;

		// Token: 0x0400059D RID: 1437
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x0400059E RID: 1438
		private CT_GradientFillProperties gradFillField;

		// Token: 0x0400059F RID: 1439
		private CT_BlipFillProperties blipFillField;

		// Token: 0x040005A0 RID: 1440
		private CT_PatternFillProperties pattFillField;

		// Token: 0x040005A1 RID: 1441
		private CT_GroupFillProperties grpFillField;

		// Token: 0x040005A2 RID: 1442
		private CT_EffectList effectLstField;

		// Token: 0x040005A3 RID: 1443
		private CT_EffectContainer effectDagField;

		// Token: 0x040005A4 RID: 1444
		private object itemField;

		// Token: 0x040005A5 RID: 1445
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x040005A6 RID: 1446
		private bool rtlField;

		// Token: 0x040005A7 RID: 1447
		private bool firstRowField;

		// Token: 0x040005A8 RID: 1448
		private bool firstColField;

		// Token: 0x040005A9 RID: 1449
		private bool lastRowField;

		// Token: 0x040005AA RID: 1450
		private bool lastColField;

		// Token: 0x040005AB RID: 1451
		private bool bandRowField;

		// Token: 0x040005AC RID: 1452
		private bool bandColField;
	}
}
