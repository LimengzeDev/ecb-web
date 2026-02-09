using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000044 RID: 68
	[XmlRoot("colorsDefHdrLst", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DesignerCategory("code")]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[Serializable]
	public class CT_ColorTransformHeaderLst
	{
		// Token: 0x060002FB RID: 763 RVA: 0x00009C3A File Offset: 0x00007E3A
		public CT_ColorTransformHeaderLst()
		{
			this.colorsDefHdrField = new List<CT_ColorTransformHeader>();
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00009C4D File Offset: 0x00007E4D
		// (set) Token: 0x060002FD RID: 765 RVA: 0x00009C55 File Offset: 0x00007E55
		[XmlElement("colorsDefHdr", Order = 0)]
		public List<CT_ColorTransformHeader> colorsDefHdr
		{
			get
			{
				return this.colorsDefHdrField;
			}
			set
			{
				this.colorsDefHdrField = value;
			}
		}

		// Token: 0x04000153 RID: 339
		private List<CT_ColorTransformHeader> colorsDefHdrField;
	}
}
