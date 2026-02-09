using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000479 RID: 1145
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DatastoreSchemaRefs
	{
		// Token: 0x06002D06 RID: 11526 RVA: 0x0007668A File Offset: 0x0007488A
		public CT_DatastoreSchemaRefs()
		{
			this.schemaRefField = new List<CT_DatastoreSchemaRef>();
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06002D07 RID: 11527 RVA: 0x0007669D File Offset: 0x0007489D
		// (set) Token: 0x06002D08 RID: 11528 RVA: 0x000766A5 File Offset: 0x000748A5
		[XmlElement("schemaRef")]
		public List<CT_DatastoreSchemaRef> schemaRef
		{
			get
			{
				return this.schemaRefField;
			}
			set
			{
				this.schemaRefField = value;
			}
		}

		// Token: 0x04001CB7 RID: 7351
		private List<CT_DatastoreSchemaRef> schemaRefField;
	}
}
