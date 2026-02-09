using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000076 RID: 118
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_HierBranchStyle
	{
		// Token: 0x0600049C RID: 1180 RVA: 0x0000B0F7 File Offset: 0x000092F7
		public CT_HierBranchStyle()
		{
			this.valField = ST_HierBranchStyle.std;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000B106 File Offset: 0x00009306
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0000B10E File Offset: 0x0000930E
		[DefaultValue(ST_HierBranchStyle.std)]
		[XmlAttribute]
		public ST_HierBranchStyle val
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

		// Token: 0x040002D9 RID: 729
		private ST_HierBranchStyle valField;
	}
}
