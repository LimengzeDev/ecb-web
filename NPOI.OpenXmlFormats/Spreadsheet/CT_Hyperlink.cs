using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200027C RID: 636
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Hyperlink
	{
		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x00042D46 File Offset: 0x00040F46
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x00042D4E File Offset: 0x00040F4E
		[XmlAttribute("ref")]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x00042D57 File Offset: 0x00040F57
		// (set) Token: 0x06001BEB RID: 7147 RVA: 0x00042D5F File Offset: 0x00040F5F
		[XmlAttribute(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x00042D68 File Offset: 0x00040F68
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x00042D70 File Offset: 0x00040F70
		[XmlAttribute]
		public string location
		{
			get
			{
				return this.locationField;
			}
			set
			{
				this.locationField = value;
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x00042D79 File Offset: 0x00040F79
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x00042D81 File Offset: 0x00040F81
		[XmlAttribute]
		public string tooltip
		{
			get
			{
				return this.tooltipField;
			}
			set
			{
				this.tooltipField = value;
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x00042D8A File Offset: 0x00040F8A
		// (set) Token: 0x06001BF1 RID: 7153 RVA: 0x00042D92 File Offset: 0x00040F92
		[XmlAttribute]
		public string display
		{
			get
			{
				return this.displayField;
			}
			set
			{
				this.displayField = value;
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00042D9C File Offset: 0x00040F9C
		public static CT_Hyperlink Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Hyperlink
			{
				@ref = XmlHelper.ReadString(node.Attributes["ref"]),
				id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]),
				location = XmlHelper.ReadString(node.Attributes["location"]),
				tooltip = XmlHelper.ReadString(node.Attributes["tooltip"]),
				display = XmlHelper.ReadString(node.Attributes["display"])
			};
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x00042E44 File Offset: 0x00041044
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "location", this.location);
			XmlHelper.WriteAttribute(sw, "tooltip", this.tooltip);
			XmlHelper.WriteAttribute(sw, "display", this.display);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000E89 RID: 3721
		private string refField;

		// Token: 0x04000E8A RID: 3722
		private string idField;

		// Token: 0x04000E8B RID: 3723
		private string locationField;

		// Token: 0x04000E8C RID: 3724
		private string tooltipField;

		// Token: 0x04000E8D RID: 3725
		private string displayField;
	}
}
