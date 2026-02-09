using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000583 RID: 1411
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_OleLink
	{
		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x060037F8 RID: 14328 RVA: 0x00087CD3 File Offset: 0x00085ED3
		// (set) Token: 0x060037F9 RID: 14329 RVA: 0x00087CDB File Offset: 0x00085EDB
		[XmlArrayItem("oleItem", IsNullable = false)]
		public CT_OleItem[] oleItems
		{
			get
			{
				return this.oleItemsField;
			}
			set
			{
				this.oleItemsField = value;
			}
		}

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x060037FA RID: 14330 RVA: 0x00087CE4 File Offset: 0x00085EE4
		// (set) Token: 0x060037FB RID: 14331 RVA: 0x00087CEC File Offset: 0x00085EEC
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

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x060037FC RID: 14332 RVA: 0x00087CF5 File Offset: 0x00085EF5
		// (set) Token: 0x060037FD RID: 14333 RVA: 0x00087CFD File Offset: 0x00085EFD
		[XmlAttribute]
		public string progId
		{
			get
			{
				return this.progIdField;
			}
			set
			{
				this.progIdField = value;
			}
		}

		// Token: 0x060037FE RID: 14334 RVA: 0x00087D06 File Offset: 0x00085F06
		internal static CT_OleLink Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060037FF RID: 14335 RVA: 0x00087D0D File Offset: 0x00085F0D
		internal void Write(StreamWriter sw, string p)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400236A RID: 9066
		private CT_OleItem[] oleItemsField;

		// Token: 0x0400236B RID: 9067
		private string idField;

		// Token: 0x0400236C RID: 9068
		private string progIdField;
	}
}
