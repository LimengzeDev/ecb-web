using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000117 RID: 279
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_BackgroundFormatting
	{
		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x000186A3 File Offset: 0x000168A3
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x000186AB File Offset: 0x000168AB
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

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x000186B4 File Offset: 0x000168B4
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x000186BC File Offset: 0x000168BC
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

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x000186C5 File Offset: 0x000168C5
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x000186CD File Offset: 0x000168CD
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

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x000186D6 File Offset: 0x000168D6
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x000186DE File Offset: 0x000168DE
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

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x000186E7 File Offset: 0x000168E7
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x000186EF File Offset: 0x000168EF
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

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x000186F8 File Offset: 0x000168F8
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x00018700 File Offset: 0x00016900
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

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00018709 File Offset: 0x00016909
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x00018711 File Offset: 0x00016911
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

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x0001871A File Offset: 0x0001691A
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x00018722 File Offset: 0x00016922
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

		// Token: 0x0400056E RID: 1390
		private CT_NoFillProperties noFillField;

		// Token: 0x0400056F RID: 1391
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04000570 RID: 1392
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04000571 RID: 1393
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04000572 RID: 1394
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04000573 RID: 1395
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04000574 RID: 1396
		private CT_EffectList effectLstField;

		// Token: 0x04000575 RID: 1397
		private CT_EffectContainer effectDagField;
	}
}
