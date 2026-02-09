using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003FE RID: 1022
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AdjustHandleList
	{
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x0006B13E File Offset: 0x0006933E
		// (set) Token: 0x060027A1 RID: 10145 RVA: 0x0006B146 File Offset: 0x00069346
		[XmlElement("ahXY", typeof(CT_XYAdjustHandle), Order = 0)]
		[XmlElement("ahPolar", typeof(CT_PolarAdjustHandle), Order = 0)]
		public object[] Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04001A2B RID: 6699
		private object[] itemsField;
	}
}
