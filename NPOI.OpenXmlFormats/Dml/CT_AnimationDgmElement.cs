using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003E6 RID: 998
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AnimationDgmElement
	{
		// Token: 0x0600270A RID: 9994 RVA: 0x0006A276 File Offset: 0x00068476
		public CT_AnimationDgmElement()
		{
			this.idField = "{00000000-0000-0000-0000-000000000000}";
			this.bldStepField = ST_DgmBuildStep.sp;
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x0006A290 File Offset: 0x00068490
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x0006A298 File Offset: 0x00068498
		[DefaultValue("{00000000-0000-0000-0000-000000000000}")]
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x0006A2A1 File Offset: 0x000684A1
		// (set) Token: 0x0600270E RID: 9998 RVA: 0x0006A2A9 File Offset: 0x000684A9
		[DefaultValue(ST_DgmBuildStep.sp)]
		[XmlAttribute]
		public ST_DgmBuildStep bldStep
		{
			get
			{
				return this.bldStepField;
			}
			set
			{
				this.bldStepField = value;
			}
		}

		// Token: 0x04001905 RID: 6405
		private string idField;

		// Token: 0x04001906 RID: 6406
		private ST_DgmBuildStep bldStepField;
	}
}
