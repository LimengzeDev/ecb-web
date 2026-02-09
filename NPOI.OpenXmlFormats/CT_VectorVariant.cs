using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047B RID: 1147
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_VectorVariant
	{
		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06002D7A RID: 11642 RVA: 0x00076C80 File Offset: 0x00074E80
		// (set) Token: 0x06002D7B RID: 11643 RVA: 0x00076C88 File Offset: 0x00074E88
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", Order = 0)]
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

		// Token: 0x04001CE3 RID: 7395
		private CT_Vector vectorField;
	}
}
