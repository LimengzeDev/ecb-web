using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000356 RID: 854
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_EastAsianLayout
	{
		// Token: 0x0600230A RID: 8970 RVA: 0x0005A52C File Offset: 0x0005872C
		public static CT_EastAsianLayout Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EastAsianLayout ct_EastAsianLayout = new CT_EastAsianLayout();
			ct_EastAsianLayout.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			if (node.Attributes["w:combine"] != null)
			{
				ct_EastAsianLayout.combine = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:combine"].Value);
			}
			if (node.Attributes["w:combineBrackets"] != null)
			{
				ct_EastAsianLayout.combineBrackets = (ST_CombineBrackets)Enum.Parse(typeof(ST_CombineBrackets), node.Attributes["w:combineBrackets"].Value);
			}
			if (node.Attributes["w:vert"] != null)
			{
				ct_EastAsianLayout.vert = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:vert"].Value);
			}
			if (node.Attributes["w:vertCompress"] != null)
			{
				ct_EastAsianLayout.vertCompress = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:vertCompress"].Value);
			}
			return ct_EastAsianLayout;
		}

		// Token: 0x0600230B RID: 8971 RVA: 0x0005A664 File Offset: 0x00058864
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "w:combine", this.combine.ToString());
			XmlHelper.WriteAttribute(sw, "w:combineBrackets", this.combineBrackets.ToString());
			XmlHelper.WriteAttribute(sw, "w:vert", this.vert.ToString());
			XmlHelper.WriteAttribute(sw, "w:vertCompress", this.vertCompress.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x0600230C RID: 8972 RVA: 0x0005A71B File Offset: 0x0005891B
		// (set) Token: 0x0600230D RID: 8973 RVA: 0x0005A723 File Offset: 0x00058923
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x0600230E RID: 8974 RVA: 0x0005A72C File Offset: 0x0005892C
		// (set) Token: 0x0600230F RID: 8975 RVA: 0x0005A734 File Offset: 0x00058934
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff combine
		{
			get
			{
				return this.combineField;
			}
			set
			{
				this.combineField = value;
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06002310 RID: 8976 RVA: 0x0005A73D File Offset: 0x0005893D
		// (set) Token: 0x06002311 RID: 8977 RVA: 0x0005A745 File Offset: 0x00058945
		[XmlIgnore]
		public bool combineSpecified
		{
			get
			{
				return this.combineFieldSpecified;
			}
			set
			{
				this.combineFieldSpecified = value;
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002312 RID: 8978 RVA: 0x0005A74E File Offset: 0x0005894E
		// (set) Token: 0x06002313 RID: 8979 RVA: 0x0005A756 File Offset: 0x00058956
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CombineBrackets combineBrackets
		{
			get
			{
				return this.combineBracketsField;
			}
			set
			{
				this.combineBracketsField = value;
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002314 RID: 8980 RVA: 0x0005A75F File Offset: 0x0005895F
		// (set) Token: 0x06002315 RID: 8981 RVA: 0x0005A767 File Offset: 0x00058967
		[XmlIgnore]
		public bool combineBracketsSpecified
		{
			get
			{
				return this.combineBracketsFieldSpecified;
			}
			set
			{
				this.combineBracketsFieldSpecified = value;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06002316 RID: 8982 RVA: 0x0005A770 File Offset: 0x00058970
		// (set) Token: 0x06002317 RID: 8983 RVA: 0x0005A778 File Offset: 0x00058978
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff vert
		{
			get
			{
				return this.vertField;
			}
			set
			{
				this.vertField = value;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06002318 RID: 8984 RVA: 0x0005A781 File Offset: 0x00058981
		// (set) Token: 0x06002319 RID: 8985 RVA: 0x0005A789 File Offset: 0x00058989
		[XmlIgnore]
		public bool vertSpecified
		{
			get
			{
				return this.vertFieldSpecified;
			}
			set
			{
				this.vertFieldSpecified = value;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600231A RID: 8986 RVA: 0x0005A792 File Offset: 0x00058992
		// (set) Token: 0x0600231B RID: 8987 RVA: 0x0005A79A File Offset: 0x0005899A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff vertCompress
		{
			get
			{
				return this.vertCompressField;
			}
			set
			{
				this.vertCompressField = value;
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600231C RID: 8988 RVA: 0x0005A7A3 File Offset: 0x000589A3
		// (set) Token: 0x0600231D RID: 8989 RVA: 0x0005A7AB File Offset: 0x000589AB
		[XmlIgnore]
		public bool vertCompressSpecified
		{
			get
			{
				return this.vertCompressFieldSpecified;
			}
			set
			{
				this.vertCompressFieldSpecified = value;
			}
		}

		// Token: 0x040013FA RID: 5114
		private string idField;

		// Token: 0x040013FB RID: 5115
		private ST_OnOff combineField;

		// Token: 0x040013FC RID: 5116
		private bool combineFieldSpecified;

		// Token: 0x040013FD RID: 5117
		private ST_CombineBrackets combineBracketsField;

		// Token: 0x040013FE RID: 5118
		private bool combineBracketsFieldSpecified;

		// Token: 0x040013FF RID: 5119
		private ST_OnOff vertField;

		// Token: 0x04001400 RID: 5120
		private bool vertFieldSpecified;

		// Token: 0x04001401 RID: 5121
		private ST_OnOff vertCompressField;

		// Token: 0x04001402 RID: 5122
		private bool vertCompressFieldSpecified;
	}
}
