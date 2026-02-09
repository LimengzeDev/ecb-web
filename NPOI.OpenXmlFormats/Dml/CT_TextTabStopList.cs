using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000139 RID: 313
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TextTabStopList
	{
		// Token: 0x06000BF7 RID: 3063 RVA: 0x0001A851 File Offset: 0x00018A51
		public CT_TextTabStopList()
		{
			this.tabField = new List<CT_TextTabStop>();
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0001A864 File Offset: 0x00018A64
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x0001A86C File Offset: 0x00018A6C
		[XmlElement("tab", Order = 0)]
		public List<CT_TextTabStop> tab
		{
			get
			{
				return this.tabField;
			}
			set
			{
				this.tabField = value;
			}
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0001A878 File Offset: 0x00018A78
		internal void Write(StreamWriter sw, string p)
		{
			sw.Write("<a:{0}>", p);
			if (this.tab != null)
			{
				foreach (CT_TextTabStop ct_TextTabStop in this.tab)
				{
					ct_TextTabStop.Write(sw, "tab");
				}
			}
			sw.Write("</a:{0}>", p);
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x0001A8F0 File Offset: 0x00018AF0
		internal static CT_TextTabStopList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_TextTabStopList ct_TextTabStopList = new CT_TextTabStopList();
			ct_TextTabStopList.tab = new List<CT_TextTabStop>();
			foreach (object obj in node)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tab")
				{
					ct_TextTabStopList.tab.Add(CT_TextTabStop.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TextTabStopList;
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0001A974 File Offset: 0x00018B74
		public CT_TextTabStop AddNewTab()
		{
			this.tabField.Add(new CT_TextTabStop());
			return this.tabField[this.tabField.Count - 1];
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0001A99E File Offset: 0x00018B9E
		public int SizeOfTabArray()
		{
			return this.tabField.Count;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001A9AB File Offset: 0x00018BAB
		public CT_TextTabStop GetTabArray(int idx)
		{
			return this.tabField[idx];
		}

		// Token: 0x0400061E RID: 1566
		private List<CT_TextTabStop> tabField;
	}
}
