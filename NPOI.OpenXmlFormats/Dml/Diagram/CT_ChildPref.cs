using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000072 RID: 114
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[Serializable]
	public class CT_ChildPref
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x0000B097 File Offset: 0x00009297
		public CT_ChildPref()
		{
			this.valField = -1;
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000B0A6 File Offset: 0x000092A6
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x0000B0AE File Offset: 0x000092AE
		[XmlAttribute]
		[DefaultValue(-1)]
		public int val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040002D3 RID: 723
		private int valField;
	}
}
