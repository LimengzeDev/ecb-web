using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000118 RID: 280
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_WholeE2oFormatting
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x0001872B File Offset: 0x0001692B
		public CT_WholeE2oFormatting()
		{
			this.effectDagField = new CT_EffectContainer();
			this.effectLstField = new CT_EffectList();
			this.lnField = new CT_LineProperties();
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00018754 File Offset: 0x00016954
		// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0001875C File Offset: 0x0001695C
		[XmlElement(Order = 0)]
		public CT_LineProperties ln
		{
			get
			{
				return this.lnField;
			}
			set
			{
				this.lnField = value;
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00018765 File Offset: 0x00016965
		// (set) Token: 0x06000A6B RID: 2667 RVA: 0x0001876D File Offset: 0x0001696D
		[XmlElement(Order = 1)]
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

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00018776 File Offset: 0x00016976
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0001877E File Offset: 0x0001697E
		[XmlElement(Order = 2)]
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

		// Token: 0x04000576 RID: 1398
		private CT_LineProperties lnField;

		// Token: 0x04000577 RID: 1399
		private CT_EffectList effectLstField;

		// Token: 0x04000578 RID: 1400
		private CT_EffectContainer effectDagField;
	}
}
