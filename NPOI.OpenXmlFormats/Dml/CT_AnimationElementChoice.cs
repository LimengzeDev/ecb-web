using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003E8 RID: 1000
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AnimationElementChoice
	{
		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06002716 RID: 10006 RVA: 0x0006A2FB File Offset: 0x000684FB
		// (set) Token: 0x06002717 RID: 10007 RVA: 0x0006A303 File Offset: 0x00068503
		[XmlElement("dgm", typeof(CT_AnimationDgmElement), Order = 0)]
		[XmlElement("chart", typeof(CT_AnimationChartElement), Order = 0)]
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

		// Token: 0x0400190A RID: 6410
		private object itemField;
	}
}
