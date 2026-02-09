using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000045 RID: 69
	[DesignerCategory("code")]
	[GeneratedCode("System.Xml", "4.0.30319.17379")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_CTCategories
	{
		// Token: 0x060002FE RID: 766 RVA: 0x00009C5E File Offset: 0x00007E5E
		public CT_CTCategories()
		{
			this.catField = new List<CT_CTCategory>();
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00009C71 File Offset: 0x00007E71
		// (set) Token: 0x06000300 RID: 768 RVA: 0x00009C79 File Offset: 0x00007E79
		[XmlElement("cat", Order = 0)]
		public List<CT_CTCategory> cat
		{
			get
			{
				return this.catField;
			}
			set
			{
				this.catField = value;
			}
		}

		// Token: 0x04000154 RID: 340
		private List<CT_CTCategory> catField;
	}
}
