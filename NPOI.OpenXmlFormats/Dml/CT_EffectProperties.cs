using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200046D RID: 1133
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_EffectProperties
	{
		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x00075AAE File Offset: 0x00073CAE
		// (set) Token: 0x06002CB2 RID: 11442 RVA: 0x00075AB6 File Offset: 0x00073CB6
		[XmlElement(Order = 0)]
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

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x00075ABF File Offset: 0x00073CBF
		// (set) Token: 0x06002CB4 RID: 11444 RVA: 0x00075AC7 File Offset: 0x00073CC7
		[XmlElement(Order = 1)]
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

		// Token: 0x04001C95 RID: 7317
		private CT_EffectList effectLstField;

		// Token: 0x04001C96 RID: 7318
		private CT_EffectContainer effectDagField;
	}
}
