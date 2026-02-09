using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200025E RID: 606
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_BorderPr
	{
		// Token: 0x06001997 RID: 6551 RVA: 0x0003D5B4 File Offset: 0x0003B7B4
		public static CT_BorderPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BorderPr ct_BorderPr = new CT_BorderPr();
			if (node.Attributes["style"] != null)
			{
				ct_BorderPr.style = (ST_BorderStyle)Enum.Parse(typeof(ST_BorderStyle), node.Attributes["style"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "color")
				{
					ct_BorderPr.color = CT_Color.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BorderPr;
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0003D674 File Offset: 0x0003B874
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.style != ST_BorderStyle.none)
			{
				XmlHelper.WriteAttribute(sw, "style", this.style.ToString());
			}
			if (this.color != null)
			{
				sw.Write(">");
				this.color.Write(sw, "color");
				sw.Write(string.Format("</{0}>", nodeName));
				return;
			}
			sw.Write("/>");
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0003D6F6 File Offset: 0x0003B8F6
		public CT_BorderPr()
		{
			this.styleField = ST_BorderStyle.none;
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0003D705 File Offset: 0x0003B905
		public void SetColor(CT_Color color)
		{
			this.colorField = color;
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0003D70E File Offset: 0x0003B90E
		public bool IsSetColor()
		{
			return this.colorField != null;
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0003D71C File Offset: 0x0003B91C
		public void UnsetColor()
		{
			this.colorField = null;
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x0003D725 File Offset: 0x0003B925
		public bool IsSetStyle()
		{
			return this.styleField != ST_BorderStyle.none;
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x0003D733 File Offset: 0x0003B933
		// (set) Token: 0x0600199F RID: 6559 RVA: 0x0003D73B File Offset: 0x0003B93B
		[XmlElement]
		public CT_Color color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0003D744 File Offset: 0x0003B944
		// (set) Token: 0x060019A1 RID: 6561 RVA: 0x0003D74C File Offset: 0x0003B94C
		[XmlAttribute]
		[DefaultValue(ST_BorderStyle.none)]
		public ST_BorderStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x0003D758 File Offset: 0x0003B958
		public CT_BorderPr Copy()
		{
			return new CT_BorderPr
			{
				colorField = ((this.colorField == null) ? null : this.colorField.Copy()),
				style = this.style
			};
		}

		// Token: 0x04000DE7 RID: 3559
		private CT_Color colorField;

		// Token: 0x04000DE8 RID: 3560
		private ST_BorderStyle styleField;
	}
}
