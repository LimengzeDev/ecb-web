using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000462 RID: 1122
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AlphaModulateEffect
	{
		// Token: 0x06002C79 RID: 11385 RVA: 0x00075527 File Offset: 0x00073727
		public CT_AlphaModulateEffect()
		{
			this.contField = new CT_EffectContainer();
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x0007553A File Offset: 0x0007373A
		// (set) Token: 0x06002C7B RID: 11387 RVA: 0x00075542 File Offset: 0x00073742
		[XmlElement(Order = 0)]
		public CT_EffectContainer cont
		{
			get
			{
				return this.contField;
			}
			set
			{
				this.contField = value;
			}
		}

		// Token: 0x04001C77 RID: 7287
		private CT_EffectContainer contField;
	}
}
