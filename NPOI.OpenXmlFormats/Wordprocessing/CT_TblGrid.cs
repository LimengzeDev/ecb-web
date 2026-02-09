using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000657 RID: 1623
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblGrid : CT_TblGridBase
	{
		// Token: 0x0600447B RID: 17531 RVA: 0x000A3E60 File Offset: 0x000A2060
		public static CT_TblGrid Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblGrid ct_TblGrid = new CT_TblGrid();
			ct_TblGrid.gridCol = new List<CT_TblGridCol>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblGridChange")
				{
					ct_TblGrid.tblGridChange = CT_TblGridChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gridCol")
				{
					ct_TblGrid.gridCol.Add(CT_TblGridCol.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TblGrid;
		}

		// Token: 0x0600447C RID: 17532 RVA: 0x000A3F10 File Offset: 0x000A2110
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tblGridChange != null)
			{
				this.tblGridChange.Write(sw, "tblGridChange");
			}
			if (base.gridCol != null)
			{
				foreach (CT_TblGridCol ct_TblGridCol in base.gridCol)
				{
					ct_TblGridCol.Write(sw, "gridCol");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A12 RID: 6674
		// (get) Token: 0x0600447D RID: 17533 RVA: 0x000A3FB8 File Offset: 0x000A21B8
		// (set) Token: 0x0600447E RID: 17534 RVA: 0x000A3FC0 File Offset: 0x000A21C0
		[XmlElement(Order = 0)]
		public CT_TblGridChange tblGridChange
		{
			get
			{
				return this.tblGridChangeField;
			}
			set
			{
				this.tblGridChangeField = value;
			}
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x000A3FCC File Offset: 0x000A21CC
		public CT_TblGridCol AddNewGridCol()
		{
			if (base.gridCol == null)
			{
				base.gridCol = new List<CT_TblGridCol>();
			}
			CT_TblGridCol ct_TblGridCol = new CT_TblGridCol();
			base.gridCol.Add(ct_TblGridCol);
			return ct_TblGridCol;
		}

		// Token: 0x04002B44 RID: 11076
		private CT_TblGridChange tblGridChangeField;
	}
}
