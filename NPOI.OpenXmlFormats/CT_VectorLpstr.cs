using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047D RID: 1149
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_VectorLpstr
	{
		// Token: 0x06002D7F RID: 11647 RVA: 0x00076CAA File Offset: 0x00074EAA
		public CT_VectorLpstr()
		{
			this.vectorField = new CT_Vector();
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x00076CBD File Offset: 0x00074EBD
		// (set) Token: 0x06002D81 RID: 11649 RVA: 0x00076CC5 File Offset: 0x00074EC5
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes")]
		public CT_Vector vector
		{
			get
			{
				return this.vectorField;
			}
			set
			{
				this.vectorField = value;
			}
		}

		// Token: 0x04001CE5 RID: 7397
		private CT_Vector vectorField;
	}
}
