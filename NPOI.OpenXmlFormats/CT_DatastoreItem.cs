using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000477 RID: 1143
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/customXml", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_DatastoreItem
	{
		// Token: 0x06002CFE RID: 11518 RVA: 0x0007663C File Offset: 0x0007483C
		public CT_DatastoreItem()
		{
			this.schemaRefsField = new List<CT_DatastoreSchemaRef>();
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06002CFF RID: 11519 RVA: 0x0007664F File Offset: 0x0007484F
		// (set) Token: 0x06002D00 RID: 11520 RVA: 0x00076657 File Offset: 0x00074857
		[XmlArrayItem("schemaRef", IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_DatastoreSchemaRef> schemaRefs
		{
			get
			{
				return this.schemaRefsField;
			}
			set
			{
				this.schemaRefsField = value;
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x00076660 File Offset: 0x00074860
		// (set) Token: 0x06002D02 RID: 11522 RVA: 0x00076668 File Offset: 0x00074868
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "token")]
		public string itemID
		{
			get
			{
				return this.itemIDField;
			}
			set
			{
				this.itemIDField = value;
			}
		}

		// Token: 0x04001CB4 RID: 7348
		private List<CT_DatastoreSchemaRef> schemaRefsField;

		// Token: 0x04001CB5 RID: 7349
		private string itemIDField;
	}
}
