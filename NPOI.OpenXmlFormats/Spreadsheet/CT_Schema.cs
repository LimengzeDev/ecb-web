using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000570 RID: 1392
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Schema
	{
		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x00086B78 File Offset: 0x00084D78
		// (set) Token: 0x0600374D RID: 14157 RVA: 0x00086B80 File Offset: 0x00084D80
		[XmlAnyElement]
		public XmlElement Any
		{
			get
			{
				return this.anyField;
			}
			set
			{
				this.anyField = value;
			}
		}

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x0600374E RID: 14158 RVA: 0x00086B89 File Offset: 0x00084D89
		// (set) Token: 0x0600374F RID: 14159 RVA: 0x00086B91 File Offset: 0x00084D91
		[XmlAttribute]
		public string ID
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

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06003750 RID: 14160 RVA: 0x00086B9A File Offset: 0x00084D9A
		// (set) Token: 0x06003751 RID: 14161 RVA: 0x00086BA2 File Offset: 0x00084DA2
		[XmlAttribute]
		public string SchemaRef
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

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06003752 RID: 14162 RVA: 0x00086BAB File Offset: 0x00084DAB
		[XmlIgnore]
		public bool SchemaRefSpecified
		{
			get
			{
				return null != this.schemaRefField;
			}
		}

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x00086BB9 File Offset: 0x00084DB9
		// (set) Token: 0x06003754 RID: 14164 RVA: 0x00086BC1 File Offset: 0x00084DC1
		[XmlAttribute]
		public string Namespace
		{
			get
			{
				return this.namespaceField;
			}
			set
			{
				this.namespaceField = value;
			}
		}

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x00086BCA File Offset: 0x00084DCA
		[XmlIgnore]
		public bool NamespaceSpecified
		{
			get
			{
				return null != this.namespaceField;
			}
		}

		// Token: 0x04002320 RID: 8992
		private XmlElement anyField;

		// Token: 0x04002321 RID: 8993
		private string idField = string.Empty;

		// Token: 0x04002322 RID: 8994
		private string schemaRefField;

		// Token: 0x04002323 RID: 8995
		private string namespaceField;

		// Token: 0x04002324 RID: 8996
		public string InnerXml;
	}
}
