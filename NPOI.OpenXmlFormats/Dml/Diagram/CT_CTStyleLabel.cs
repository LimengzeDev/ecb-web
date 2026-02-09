using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000040 RID: 64
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_CTStyleLabel
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x00009A4C File Offset: 0x00007C4C
		public CT_CTStyleLabel()
		{
			this.txEffectClrLstField = new CT_Colors();
			this.txFillClrLstField = new CT_Colors();
			this.txLinClrLstField = new CT_Colors();
			this.effectClrLstField = new CT_Colors();
			this.linClrLstField = new CT_Colors();
			this.fillClrLstField = new CT_Colors();
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00009AA1 File Offset: 0x00007CA1
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x00009AA9 File Offset: 0x00007CA9
		[XmlElement(Order = 0)]
		public CT_Colors fillClrLst
		{
			get
			{
				return this.fillClrLstField;
			}
			set
			{
				this.fillClrLstField = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00009AB2 File Offset: 0x00007CB2
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x00009ABA File Offset: 0x00007CBA
		[XmlElement(Order = 1)]
		public CT_Colors linClrLst
		{
			get
			{
				return this.linClrLstField;
			}
			set
			{
				this.linClrLstField = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00009AC3 File Offset: 0x00007CC3
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x00009ACB File Offset: 0x00007CCB
		[XmlElement(Order = 2)]
		public CT_Colors effectClrLst
		{
			get
			{
				return this.effectClrLstField;
			}
			set
			{
				this.effectClrLstField = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x00009AD4 File Offset: 0x00007CD4
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x00009ADC File Offset: 0x00007CDC
		[XmlElement(Order = 3)]
		public CT_Colors txLinClrLst
		{
			get
			{
				return this.txLinClrLstField;
			}
			set
			{
				this.txLinClrLstField = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00009AE5 File Offset: 0x00007CE5
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00009AED File Offset: 0x00007CED
		[XmlElement(Order = 4)]
		public CT_Colors txFillClrLst
		{
			get
			{
				return this.txFillClrLstField;
			}
			set
			{
				this.txFillClrLstField = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060002DC RID: 732 RVA: 0x00009AF6 File Offset: 0x00007CF6
		// (set) Token: 0x060002DD RID: 733 RVA: 0x00009AFE File Offset: 0x00007CFE
		[XmlElement(Order = 5)]
		public CT_Colors txEffectClrLst
		{
			get
			{
				return this.txEffectClrLstField;
			}
			set
			{
				this.txEffectClrLstField = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060002DE RID: 734 RVA: 0x00009B07 File Offset: 0x00007D07
		// (set) Token: 0x060002DF RID: 735 RVA: 0x00009B0F File Offset: 0x00007D0F
		[XmlElement(Order = 6)]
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

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x00009B18 File Offset: 0x00007D18
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00009B20 File Offset: 0x00007D20
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04000140 RID: 320
		private CT_Colors fillClrLstField;

		// Token: 0x04000141 RID: 321
		private CT_Colors linClrLstField;

		// Token: 0x04000142 RID: 322
		private CT_Colors effectClrLstField;

		// Token: 0x04000143 RID: 323
		private CT_Colors txLinClrLstField;

		// Token: 0x04000144 RID: 324
		private CT_Colors txFillClrLstField;

		// Token: 0x04000145 RID: 325
		private CT_Colors txEffectClrLstField;

		// Token: 0x04000146 RID: 326
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04000147 RID: 327
		private string nameField;
	}
}
