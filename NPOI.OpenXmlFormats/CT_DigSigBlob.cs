using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200047C RID: 1148
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/extended-properties")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DigSigBlob
	{
		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06002D7C RID: 11644 RVA: 0x00076C91 File Offset: 0x00074E91
		// (set) Token: 0x06002D7D RID: 11645 RVA: 0x00076C99 File Offset: 0x00074E99
		[XmlElement(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes", DataType = "base64Binary")]
		public byte[] blob
		{
			get
			{
				return this.blobField;
			}
			set
			{
				this.blobField = value;
			}
		}

		// Token: 0x04001CE4 RID: 7396
		private byte[] blobField;
	}
}
