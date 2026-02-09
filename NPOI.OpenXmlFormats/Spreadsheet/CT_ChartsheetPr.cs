using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000523 RID: 1315
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ChartsheetPr
	{
		// Token: 0x06003435 RID: 13365 RVA: 0x00083419 File Offset: 0x00081619
		public CT_ChartsheetPr()
		{
			this.publishedField = true;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x00083428 File Offset: 0x00081628
		public static CT_ChartsheetPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartsheetPr ct_ChartsheetPr = new CT_ChartsheetPr();
			if (node.Attributes["published"] != null)
			{
				ct_ChartsheetPr.published = XmlHelper.ReadBool(node.Attributes["published"]);
			}
			ct_ChartsheetPr.codeName = XmlHelper.ReadString(node.Attributes["codeName"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tabColor")
				{
					ct_ChartsheetPr.tabColor = CT_Color.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ChartsheetPr;
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x000834F0 File Offset: 0x000816F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (!this.published)
			{
				XmlHelper.WriteAttribute(sw, "published", this.published);
			}
			XmlHelper.WriteAttribute(sw, "codeName", this.codeName);
			sw.Write(">");
			if (this.tabColor != null)
			{
				this.tabColor.Write(sw, "tabColor");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001328 RID: 4904
		// (get) Token: 0x06003438 RID: 13368 RVA: 0x0008356D File Offset: 0x0008176D
		// (set) Token: 0x06003439 RID: 13369 RVA: 0x00083575 File Offset: 0x00081775
		public CT_Color tabColor
		{
			get
			{
				return this.tabColorField;
			}
			set
			{
				this.tabColorField = value;
			}
		}

		// Token: 0x17001329 RID: 4905
		// (get) Token: 0x0600343A RID: 13370 RVA: 0x0008357E File Offset: 0x0008177E
		// (set) Token: 0x0600343B RID: 13371 RVA: 0x00083586 File Offset: 0x00081786
		[DefaultValue(true)]
		public bool published
		{
			get
			{
				return this.publishedField;
			}
			set
			{
				this.publishedField = value;
			}
		}

		// Token: 0x1700132A RID: 4906
		// (get) Token: 0x0600343C RID: 13372 RVA: 0x0008358F File Offset: 0x0008178F
		// (set) Token: 0x0600343D RID: 13373 RVA: 0x00083597 File Offset: 0x00081797
		public string codeName
		{
			get
			{
				return this.codeNameField;
			}
			set
			{
				this.codeNameField = value;
			}
		}

		// Token: 0x0400214F RID: 8527
		private CT_Color tabColorField;

		// Token: 0x04002150 RID: 8528
		private bool publishedField;

		// Token: 0x04002151 RID: 8529
		private string codeNameField;
	}
}
