using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003EF RID: 1007
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GraphicalObjectData
	{
		// Token: 0x06002726 RID: 10022 RVA: 0x0006A3A8 File Offset: 0x000685A8
		public static CT_GraphicalObjectData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GraphicalObjectData ct_GraphicalObjectData = new CT_GraphicalObjectData();
			ct_GraphicalObjectData.uri = XmlHelper.ReadString(node.Attributes["uri"]);
			ct_GraphicalObjectData.Any = new List<string>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				ct_GraphicalObjectData.Any.Add(xmlNode.OuterXml);
			}
			return ct_GraphicalObjectData;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0006A440 File Offset: 0x00068640
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uri", this.uri);
			sw.Write(">");
			foreach (string value in this.Any)
			{
				sw.Write(value);
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x0006A4D4 File Offset: 0x000686D4
		public void AddChartElement(string el)
		{
			this.anyField.Add(el);
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x0006A4E2 File Offset: 0x000686E2
		public void AddPicElement(string el)
		{
			this.anyField.Add(el);
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x0006A4F0 File Offset: 0x000686F0
		// (set) Token: 0x0600272B RID: 10027 RVA: 0x0006A4F8 File Offset: 0x000686F8
		[XmlIgnore]
		public List<string> Any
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

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x0006A501 File Offset: 0x00068701
		// (set) Token: 0x0600272D RID: 10029 RVA: 0x0006A509 File Offset: 0x00068709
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

		// Token: 0x0400191B RID: 6427
		private List<string> anyField = new List<string>();

		// Token: 0x0400191C RID: 6428
		private string uriField;
	}
}
