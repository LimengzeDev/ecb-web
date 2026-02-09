using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F4 RID: 1268
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataConsolidate
	{
		// Token: 0x06003213 RID: 12819 RVA: 0x0007DF2A File Offset: 0x0007C12A
		public CT_DataConsolidate()
		{
			this.dataRefsField = new CT_DataRefs();
			this.functionField = ST_DataConsolidateFunction.sum;
			this.leftLabelsField = false;
			this.topLabelsField = false;
			this.linkField = false;
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x0007DF59 File Offset: 0x0007C159
		// (set) Token: 0x06003215 RID: 12821 RVA: 0x0007DF61 File Offset: 0x0007C161
		public CT_DataRefs dataRefs
		{
			get
			{
				return this.dataRefsField;
			}
			set
			{
				this.dataRefsField = value;
			}
		}

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x0007DF6A File Offset: 0x0007C16A
		// (set) Token: 0x06003217 RID: 12823 RVA: 0x0007DF72 File Offset: 0x0007C172
		[DefaultValue(ST_DataConsolidateFunction.sum)]
		public ST_DataConsolidateFunction function
		{
			get
			{
				return this.functionField;
			}
			set
			{
				this.functionField = value;
			}
		}

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x0007DF7B File Offset: 0x0007C17B
		// (set) Token: 0x06003219 RID: 12825 RVA: 0x0007DF83 File Offset: 0x0007C183
		[DefaultValue(false)]
		public bool leftLabels
		{
			get
			{
				return this.leftLabelsField;
			}
			set
			{
				this.leftLabelsField = value;
			}
		}

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x0007DF8C File Offset: 0x0007C18C
		// (set) Token: 0x0600321B RID: 12827 RVA: 0x0007DF94 File Offset: 0x0007C194
		[DefaultValue(false)]
		public bool topLabels
		{
			get
			{
				return this.topLabelsField;
			}
			set
			{
				this.topLabelsField = value;
			}
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x0600321C RID: 12828 RVA: 0x0007DF9D File Offset: 0x0007C19D
		// (set) Token: 0x0600321D RID: 12829 RVA: 0x0007DFA5 File Offset: 0x0007C1A5
		[DefaultValue(false)]
		public bool link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x0007DFB0 File Offset: 0x0007C1B0
		public static CT_DataConsolidate Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataConsolidate ct_DataConsolidate = new CT_DataConsolidate();
			if (node.Attributes["function"] != null)
			{
				ct_DataConsolidate.function = (ST_DataConsolidateFunction)Enum.Parse(typeof(ST_DataConsolidateFunction), node.Attributes["function"].Value);
			}
			ct_DataConsolidate.leftLabels = XmlHelper.ReadBool(node.Attributes["leftLabels"]);
			ct_DataConsolidate.topLabels = XmlHelper.ReadBool(node.Attributes["topLabels"]);
			ct_DataConsolidate.link = XmlHelper.ReadBool(node.Attributes["link"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dataRefs")
				{
					ct_DataConsolidate.dataRefs = CT_DataRefs.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DataConsolidate;
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x0007E0C0 File Offset: 0x0007C2C0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "function", this.function.ToString());
			XmlHelper.WriteAttribute(sw, "leftLabels", this.leftLabels);
			XmlHelper.WriteAttribute(sw, "topLabels", this.topLabels);
			XmlHelper.WriteAttribute(sw, "link", this.link);
			sw.Write(">");
			if (this.dataRefs != null)
			{
				this.dataRefs.Write(sw, "dataRefs");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002003 RID: 8195
		private CT_DataRefs dataRefsField;

		// Token: 0x04002004 RID: 8196
		private ST_DataConsolidateFunction functionField;

		// Token: 0x04002005 RID: 8197
		private bool leftLabelsField;

		// Token: 0x04002006 RID: 8198
		private bool topLabelsField;

		// Token: 0x04002007 RID: 8199
		private bool linkField;
	}
}
