using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000654 RID: 1620
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblGridChange : CT_Markup
	{
		// Token: 0x0600446C RID: 17516 RVA: 0x000A3C48 File Offset: 0x000A1E48
		public new static CT_TblGridChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblGridChange ct_TblGridChange = new CT_TblGridChange();
			ct_TblGridChange.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			ct_TblGridChange.tblGrid = new List<CT_TblGridCol>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblGrid")
				{
					ct_TblGridChange.tblGrid.Add(CT_TblGridCol.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TblGridChange;
		}

		// Token: 0x0600446D RID: 17517 RVA: 0x000A3CF0 File Offset: 0x000A1EF0
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write(">");
			if (this.tblGrid != null)
			{
				foreach (CT_TblGridCol ct_TblGridCol in this.tblGrid)
				{
					ct_TblGridCol.Write(sw, "tblGrid");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A0E RID: 6670
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x000A3D90 File Offset: 0x000A1F90
		// (set) Token: 0x0600446F RID: 17519 RVA: 0x000A3D98 File Offset: 0x000A1F98
		[XmlArray(Order = 0)]
		[XmlArrayItem("gridCol", IsNullable = false)]
		public List<CT_TblGridCol> tblGrid
		{
			get
			{
				return this.tblGridField;
			}
			set
			{
				this.tblGridField = value;
			}
		}

		// Token: 0x04002B40 RID: 11072
		private List<CT_TblGridCol> tblGridField;
	}
}
