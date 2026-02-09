using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200015D RID: 349
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_EffectStyleList
	{
		// Token: 0x06000DEB RID: 3563 RVA: 0x0001E92A File Offset: 0x0001CB2A
		public CT_EffectStyleList()
		{
			this.effectStyleField = new List<CT_EffectStyleItem>();
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x0001E93D File Offset: 0x0001CB3D
		// (set) Token: 0x06000DED RID: 3565 RVA: 0x0001E945 File Offset: 0x0001CB45
		[XmlElement("effectStyle", Order = 0)]
		public List<CT_EffectStyleItem> effectStyle
		{
			get
			{
				return this.effectStyleField;
			}
			set
			{
				this.effectStyleField = value;
			}
		}

		// Token: 0x0400071D RID: 1821
		private List<CT_EffectStyleItem> effectStyleField;
	}
}
