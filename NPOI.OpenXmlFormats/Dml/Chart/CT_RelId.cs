using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x0200008A RID: 138
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot("chart", Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = false)]
	[Serializable]
	public class CT_RelId
	{
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0000BBFC File Offset: 0x00009DFC
		// (set) Token: 0x06000529 RID: 1321 RVA: 0x0000BC04 File Offset: 0x00009E04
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

		// Token: 0x0600052A RID: 1322 RVA: 0x0000BC10 File Offset: 0x00009E10
		public static CT_RelId Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_RelId
			{
				id = XmlHelper.ReadString(node.Attributes["r:id"])
			};
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0000BC44 File Offset: 0x00009E44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000325 RID: 805
		private string idField;
	}
}
