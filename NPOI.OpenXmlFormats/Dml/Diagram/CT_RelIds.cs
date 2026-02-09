using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x0200006E RID: 110
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[XmlRoot("relIds", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = false)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_RelIds
	{
		// Token: 0x06000423 RID: 1059 RVA: 0x0000AC91 File Offset: 0x00008E91
		public CT_RelIds()
		{
			this.dmField = "";
			this.loField = "";
			this.qsField = "";
			this.csField = "";
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x0000ACC5 File Offset: 0x00008EC5
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x0000ACCD File Offset: 0x00008ECD
		[DefaultValue("")]
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string dm
		{
			get
			{
				return this.dmField;
			}
			set
			{
				this.dmField = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x0000ACD6 File Offset: 0x00008ED6
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x0000ACDE File Offset: 0x00008EDE
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		[DefaultValue("")]
		public string lo
		{
			get
			{
				return this.loField;
			}
			set
			{
				this.loField = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000ACE7 File Offset: 0x00008EE7
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000ACEF File Offset: 0x00008EEF
		[DefaultValue("")]
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string qs
		{
			get
			{
				return this.qsField;
			}
			set
			{
				this.qsField = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000ACF8 File Offset: 0x00008EF8
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000AD00 File Offset: 0x00008F00
		[DefaultValue("")]
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string cs
		{
			get
			{
				return this.csField;
			}
			set
			{
				this.csField = value;
			}
		}

		// Token: 0x0400029D RID: 669
		private string dmField;

		// Token: 0x0400029E RID: 670
		private string loField;

		// Token: 0x0400029F RID: 671
		private string qsField;

		// Token: 0x040002A0 RID: 672
		private string csField;
	}
}
