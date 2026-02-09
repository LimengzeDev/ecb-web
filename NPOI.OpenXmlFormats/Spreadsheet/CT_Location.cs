using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000227 RID: 551
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_Location
	{
		// Token: 0x06001662 RID: 5730 RVA: 0x000357D8 File Offset: 0x000339D8
		public static CT_Location Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Location ct_Location = new CT_Location();
			ct_Location.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			if (node.Attributes["firstHeaderRow"] != null)
			{
				ct_Location.firstHeaderRow = XmlHelper.ReadUInt(node.Attributes["firstHeaderRow"]);
			}
			if (node.Attributes["firstDataRow"] != null)
			{
				ct_Location.firstDataRow = XmlHelper.ReadUInt(node.Attributes["firstDataRow"]);
			}
			if (node.Attributes["firstDataCol"] != null)
			{
				ct_Location.firstDataCol = XmlHelper.ReadUInt(node.Attributes["firstDataCol"]);
			}
			if (node.Attributes["rowPageCount"] != null)
			{
				ct_Location.rowPageCount = XmlHelper.ReadUInt(node.Attributes["rowPageCount"]);
			}
			if (node.Attributes["colPageCount"] != null)
			{
				ct_Location.colPageCount = XmlHelper.ReadUInt(node.Attributes["colPageCount"]);
			}
			return ct_Location;
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000358F0 File Offset: 0x00033AF0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "firstHeaderRow", this.firstHeaderRow);
			XmlHelper.WriteAttribute(sw, "firstDataRow", this.firstDataRow);
			XmlHelper.WriteAttribute(sw, "firstDataCol", this.firstDataCol);
			XmlHelper.WriteAttribute(sw, "rowPageCount", this.rowPageCount);
			XmlHelper.WriteAttribute(sw, "colPageCount", this.colPageCount);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00035990 File Offset: 0x00033B90
		public CT_Location()
		{
			this.rowPageCountField = 0U;
			this.colPageCountField = 0U;
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x000359A6 File Offset: 0x00033BA6
		// (set) Token: 0x06001666 RID: 5734 RVA: 0x000359AE File Offset: 0x00033BAE
		[XmlAttribute]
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

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001667 RID: 5735 RVA: 0x000359B7 File Offset: 0x00033BB7
		// (set) Token: 0x06001668 RID: 5736 RVA: 0x000359BF File Offset: 0x00033BBF
		[XmlAttribute]
		public uint firstHeaderRow
		{
			get
			{
				return this.firstHeaderRowField;
			}
			set
			{
				this.firstHeaderRowField = value;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x000359C8 File Offset: 0x00033BC8
		// (set) Token: 0x0600166A RID: 5738 RVA: 0x000359D0 File Offset: 0x00033BD0
		[XmlAttribute]
		public uint firstDataRow
		{
			get
			{
				return this.firstDataRowField;
			}
			set
			{
				this.firstDataRowField = value;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x000359D9 File Offset: 0x00033BD9
		// (set) Token: 0x0600166C RID: 5740 RVA: 0x000359E1 File Offset: 0x00033BE1
		[XmlAttribute]
		public uint firstDataCol
		{
			get
			{
				return this.firstDataColField;
			}
			set
			{
				this.firstDataColField = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x0600166D RID: 5741 RVA: 0x000359EA File Offset: 0x00033BEA
		// (set) Token: 0x0600166E RID: 5742 RVA: 0x000359F2 File Offset: 0x00033BF2
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint rowPageCount
		{
			get
			{
				return this.rowPageCountField;
			}
			set
			{
				this.rowPageCountField = value;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x000359FB File Offset: 0x00033BFB
		// (set) Token: 0x06001670 RID: 5744 RVA: 0x00035A03 File Offset: 0x00033C03
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint colPageCount
		{
			get
			{
				return this.colPageCountField;
			}
			set
			{
				this.colPageCountField = value;
			}
		}

		// Token: 0x04000C0B RID: 3083
		private string refField;

		// Token: 0x04000C0C RID: 3084
		private uint firstHeaderRowField;

		// Token: 0x04000C0D RID: 3085
		private uint firstDataRowField;

		// Token: 0x04000C0E RID: 3086
		private uint firstDataColField;

		// Token: 0x04000C0F RID: 3087
		private uint rowPageCountField;

		// Token: 0x04000C10 RID: 3088
		private uint colPageCountField;
	}
}
