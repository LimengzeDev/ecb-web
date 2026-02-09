using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000531 RID: 1329
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CellWatches
	{
		// Token: 0x060034F4 RID: 13556 RVA: 0x00084B6C File Offset: 0x00082D6C
		public static CT_CellWatches Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CellWatches ct_CellWatches = new CT_CellWatches();
			ct_CellWatches.cellWatch = new List<CT_CellWatch>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cellWatch")
				{
					ct_CellWatches.cellWatch.Add(CT_CellWatch.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CellWatches;
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x00084BFC File Offset: 0x00082DFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.cellWatch != null)
			{
				foreach (CT_CellWatch ct_CellWatch in this.cellWatch)
				{
					ct_CellWatch.Write(sw, "cellWatch");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001375 RID: 4981
		// (get) Token: 0x060034F7 RID: 13559 RVA: 0x00084C94 File Offset: 0x00082E94
		// (set) Token: 0x060034F8 RID: 13560 RVA: 0x00084C9C File Offset: 0x00082E9C
		public List<CT_CellWatch> cellWatch
		{
			get
			{
				return this.cellWatchField;
			}
			set
			{
				this.cellWatchField = value;
			}
		}

		// Token: 0x0400219C RID: 8604
		private List<CT_CellWatch> cellWatchField;
	}
}
