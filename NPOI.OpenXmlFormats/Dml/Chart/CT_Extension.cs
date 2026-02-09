using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000095 RID: 149
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Extension
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0000CC4E File Offset: 0x0000AE4E
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0000CC56 File Offset: 0x0000AE56
		[XmlText]
		public string Any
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0000CC5F File Offset: 0x0000AE5F
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0000CC67 File Offset: 0x0000AE67
		[XmlAttribute(DataType = "token")]
		public string uri
		{
			get
			{
				return this.uriField;
			}
			set
			{
				this.uriField = value;
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0000CC70 File Offset: 0x0000AE70
		public static CT_Extension Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Extension
			{
				uri = XmlHelper.ReadString(node.Attributes["uri"]),
				Any = node.InnerXml
			};
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uri", this.uri);
			sw.Write(">");
			if (this.Any != null)
			{
				sw.Write(this.Any);
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000351 RID: 849
		private string anyField;

		// Token: 0x04000352 RID: 850
		private string uriField;
	}
}
