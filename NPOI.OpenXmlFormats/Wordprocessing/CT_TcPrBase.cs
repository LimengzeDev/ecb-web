using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200066F RID: 1647
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_TcPrInner))]
	[XmlInclude(typeof(CT_TcPr))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TcPrBase
	{
		// Token: 0x17001A5E RID: 6750
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x000A833F File Offset: 0x000A653F
		// (set) Token: 0x0600458B RID: 17803 RVA: 0x000A8347 File Offset: 0x000A6547
		[XmlElement(Order = 0)]
		public CT_Cnf cnfStyle
		{
			get
			{
				return this.cnfStyleField;
			}
			set
			{
				this.cnfStyleField = value;
			}
		}

		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x000A8350 File Offset: 0x000A6550
		// (set) Token: 0x0600458D RID: 17805 RVA: 0x000A8358 File Offset: 0x000A6558
		[XmlElement(Order = 1)]
		public CT_TblWidth tcW
		{
			get
			{
				return this.tcWField;
			}
			set
			{
				this.tcWField = value;
			}
		}

		// Token: 0x17001A60 RID: 6752
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x000A8361 File Offset: 0x000A6561
		// (set) Token: 0x0600458F RID: 17807 RVA: 0x000A8369 File Offset: 0x000A6569
		[XmlElement(Order = 2)]
		public CT_DecimalNumber gridSpan
		{
			get
			{
				return this.gridSpanField;
			}
			set
			{
				this.gridSpanField = value;
			}
		}

		// Token: 0x17001A61 RID: 6753
		// (get) Token: 0x06004590 RID: 17808 RVA: 0x000A8372 File Offset: 0x000A6572
		// (set) Token: 0x06004591 RID: 17809 RVA: 0x000A837A File Offset: 0x000A657A
		[XmlElement(Order = 3)]
		public CT_HMerge hMerge
		{
			get
			{
				return this.hMergeField;
			}
			set
			{
				this.hMergeField = value;
			}
		}

		// Token: 0x17001A62 RID: 6754
		// (get) Token: 0x06004592 RID: 17810 RVA: 0x000A8383 File Offset: 0x000A6583
		// (set) Token: 0x06004593 RID: 17811 RVA: 0x000A838B File Offset: 0x000A658B
		[XmlElement(Order = 4)]
		public CT_VMerge vMerge
		{
			get
			{
				return this.vMergeField;
			}
			set
			{
				this.vMergeField = value;
			}
		}

		// Token: 0x17001A63 RID: 6755
		// (get) Token: 0x06004594 RID: 17812 RVA: 0x000A8394 File Offset: 0x000A6594
		// (set) Token: 0x06004595 RID: 17813 RVA: 0x000A839C File Offset: 0x000A659C
		[XmlElement(Order = 5)]
		public CT_TcBorders tcBorders
		{
			get
			{
				return this.tcBordersField;
			}
			set
			{
				this.tcBordersField = value;
			}
		}

		// Token: 0x17001A64 RID: 6756
		// (get) Token: 0x06004596 RID: 17814 RVA: 0x000A83A5 File Offset: 0x000A65A5
		// (set) Token: 0x06004597 RID: 17815 RVA: 0x000A83AD File Offset: 0x000A65AD
		[XmlElement(Order = 6)]
		public CT_Shd shd
		{
			get
			{
				return this.shdField;
			}
			set
			{
				this.shdField = value;
			}
		}

		// Token: 0x17001A65 RID: 6757
		// (get) Token: 0x06004598 RID: 17816 RVA: 0x000A83B6 File Offset: 0x000A65B6
		// (set) Token: 0x06004599 RID: 17817 RVA: 0x000A83BE File Offset: 0x000A65BE
		[XmlElement(Order = 7)]
		public CT_OnOff noWrap
		{
			get
			{
				return this.noWrapField;
			}
			set
			{
				this.noWrapField = value;
			}
		}

		// Token: 0x17001A66 RID: 6758
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x000A83C7 File Offset: 0x000A65C7
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x000A83CF File Offset: 0x000A65CF
		[XmlElement(Order = 8)]
		public CT_TcMar tcMar
		{
			get
			{
				return this.tcMarField;
			}
			set
			{
				this.tcMarField = value;
			}
		}

		// Token: 0x17001A67 RID: 6759
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x000A83D8 File Offset: 0x000A65D8
		// (set) Token: 0x0600459D RID: 17821 RVA: 0x000A83E0 File Offset: 0x000A65E0
		[XmlElement(Order = 9)]
		public CT_TextDirection textDirection
		{
			get
			{
				return this.textDirectionField;
			}
			set
			{
				this.textDirectionField = value;
			}
		}

		// Token: 0x17001A68 RID: 6760
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x000A83E9 File Offset: 0x000A65E9
		// (set) Token: 0x0600459F RID: 17823 RVA: 0x000A83F1 File Offset: 0x000A65F1
		[XmlElement(Order = 10)]
		public CT_OnOff tcFitText
		{
			get
			{
				return this.tcFitTextField;
			}
			set
			{
				this.tcFitTextField = value;
			}
		}

		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x000A83FA File Offset: 0x000A65FA
		// (set) Token: 0x060045A1 RID: 17825 RVA: 0x000A8402 File Offset: 0x000A6602
		[XmlElement(Order = 11)]
		public CT_VerticalJc vAlign
		{
			get
			{
				return this.vAlignField;
			}
			set
			{
				this.vAlignField = value;
			}
		}

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x060045A2 RID: 17826 RVA: 0x000A840B File Offset: 0x000A660B
		// (set) Token: 0x060045A3 RID: 17827 RVA: 0x000A8413 File Offset: 0x000A6613
		[XmlElement(Order = 12)]
		public CT_OnOff hideMark
		{
			get
			{
				return this.hideMarkField;
			}
			set
			{
				this.hideMarkField = value;
			}
		}

		// Token: 0x060045A4 RID: 17828 RVA: 0x000A841C File Offset: 0x000A661C
		public CT_Shd AddNewShd()
		{
			this.shdField = new CT_Shd();
			return this.shdField;
		}

		// Token: 0x060045A5 RID: 17829 RVA: 0x000A842F File Offset: 0x000A662F
		public bool IsSetShd()
		{
			return this.shdField != null;
		}

		// Token: 0x060045A6 RID: 17830 RVA: 0x000A843D File Offset: 0x000A663D
		public CT_VerticalJc AddNewVAlign()
		{
			this.vAlign = new CT_VerticalJc();
			return this.vAlign;
		}

		// Token: 0x060045A7 RID: 17831 RVA: 0x000A8450 File Offset: 0x000A6650
		public CT_VMerge AddNewVMerge()
		{
			this.vMerge = new CT_VMerge();
			return this.vMerge;
		}

		// Token: 0x060045A8 RID: 17832 RVA: 0x000A8463 File Offset: 0x000A6663
		public CT_TcBorders AddNewTcBorders()
		{
			this.tcBorders = new CT_TcBorders();
			return this.tcBorders;
		}

		// Token: 0x060045A9 RID: 17833 RVA: 0x000A8476 File Offset: 0x000A6676
		public CT_HMerge AddNewHMerge()
		{
			this.hMerge = new CT_HMerge();
			return this.hMerge;
		}

		// Token: 0x060045AA RID: 17834 RVA: 0x000A8489 File Offset: 0x000A6689
		public CT_DecimalNumber AddNewGridspan()
		{
			this.gridSpanField = new CT_DecimalNumber();
			return this.gridSpanField;
		}

		// Token: 0x04002BC7 RID: 11207
		private CT_Cnf cnfStyleField;

		// Token: 0x04002BC8 RID: 11208
		private CT_TblWidth tcWField;

		// Token: 0x04002BC9 RID: 11209
		private CT_DecimalNumber gridSpanField;

		// Token: 0x04002BCA RID: 11210
		private CT_HMerge hMergeField;

		// Token: 0x04002BCB RID: 11211
		private CT_VMerge vMergeField;

		// Token: 0x04002BCC RID: 11212
		private CT_TcBorders tcBordersField;

		// Token: 0x04002BCD RID: 11213
		private CT_Shd shdField;

		// Token: 0x04002BCE RID: 11214
		private CT_OnOff noWrapField;

		// Token: 0x04002BCF RID: 11215
		private CT_TcMar tcMarField;

		// Token: 0x04002BD0 RID: 11216
		private CT_TextDirection textDirectionField;

		// Token: 0x04002BD1 RID: 11217
		private CT_OnOff tcFitTextField;

		// Token: 0x04002BD2 RID: 11218
		private CT_VerticalJc vAlignField;

		// Token: 0x04002BD3 RID: 11219
		private CT_OnOff hideMarkField;
	}
}
