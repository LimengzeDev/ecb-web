using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F1 RID: 497
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Consolidation
	{
		// Token: 0x06001282 RID: 4738 RVA: 0x0002C0B0 File Offset: 0x0002A2B0
		public static CT_Consolidation Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Consolidation ct_Consolidation = new CT_Consolidation();
			if (node.Attributes["autoPage"] != null)
			{
				ct_Consolidation.autoPage = XmlHelper.ReadBool(node.Attributes["autoPage"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pages")
				{
					ct_Consolidation.pages = CT_Pages.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rangeSets")
				{
					ct_Consolidation.rangeSets = CT_RangeSets.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Consolidation;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x0002C17C File Offset: 0x0002A37C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "autoPage", this.autoPage);
			sw.Write(">");
			if (this.pages != null)
			{
				this.pages.Write(sw, "pages");
			}
			if (this.rangeSets != null)
			{
				this.rangeSets.Write(sw, "rangeSets");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x0002C1F9 File Offset: 0x0002A3F9
		public CT_Consolidation()
		{
			this.rangeSetsField = new CT_RangeSets();
			this.pagesField = new CT_Pages();
			this.autoPageField = true;
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x0002C21E File Offset: 0x0002A41E
		// (set) Token: 0x06001286 RID: 4742 RVA: 0x0002C226 File Offset: 0x0002A426
		[XmlElement(Order = 0)]
		public CT_Pages pages
		{
			get
			{
				return this.pagesField;
			}
			set
			{
				this.pagesField = value;
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0002C22F File Offset: 0x0002A42F
		// (set) Token: 0x06001288 RID: 4744 RVA: 0x0002C237 File Offset: 0x0002A437
		[XmlElement(Order = 1)]
		public CT_RangeSets rangeSets
		{
			get
			{
				return this.rangeSetsField;
			}
			set
			{
				this.rangeSetsField = value;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0002C240 File Offset: 0x0002A440
		// (set) Token: 0x0600128A RID: 4746 RVA: 0x0002C248 File Offset: 0x0002A448
		[DefaultValue(true)]
		[XmlAttribute]
		public bool autoPage
		{
			get
			{
				return this.autoPageField;
			}
			set
			{
				this.autoPageField = value;
			}
		}

		// Token: 0x04000A58 RID: 2648
		private CT_Pages pagesField;

		// Token: 0x04000A59 RID: 2649
		private CT_RangeSets rangeSetsField;

		// Token: 0x04000A5A RID: 2650
		private bool autoPageField;
	}
}
