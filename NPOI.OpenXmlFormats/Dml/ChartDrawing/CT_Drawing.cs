using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.ChartDrawing
{
	// Token: 0x02000010 RID: 16
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chartDrawing", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Drawing
	{
		// Token: 0x06000074 RID: 116 RVA: 0x0000295D File Offset: 0x00000B5D
		public CT_Drawing()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00002978 File Offset: 0x00000B78
		[XmlElement("absSizeAnchor", typeof(CT_AbsSizeAnchor), Order = 0)]
		[XmlElement("relSizeAnchor", typeof(CT_RelSizeAnchor), Order = 0)]
		public List<object> Items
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

		// Token: 0x04000032 RID: 50
		private List<object> itemsField;
	}
}
