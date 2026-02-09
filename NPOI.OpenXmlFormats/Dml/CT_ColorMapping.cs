using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200046F RID: 1135
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ColorMapping
	{
		// Token: 0x06002CB6 RID: 11446 RVA: 0x00075AD8 File Offset: 0x00073CD8
		public static CT_ColorMapping Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColorMapping ct_ColorMapping = new CT_ColorMapping();
			if (node.Attributes["bg1"] != null)
			{
				ct_ColorMapping.bg1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["bg1"].Value);
			}
			if (node.Attributes["tx1"] != null)
			{
				ct_ColorMapping.tx1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["tx1"].Value);
			}
			if (node.Attributes["bg2"] != null)
			{
				ct_ColorMapping.bg2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["bg2"].Value);
			}
			if (node.Attributes["tx2"] != null)
			{
				ct_ColorMapping.tx2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["tx2"].Value);
			}
			if (node.Attributes["accent1"] != null)
			{
				ct_ColorMapping.accent1 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent1"].Value);
			}
			if (node.Attributes["accent2"] != null)
			{
				ct_ColorMapping.accent2 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent2"].Value);
			}
			if (node.Attributes["accent3"] != null)
			{
				ct_ColorMapping.accent3 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent3"].Value);
			}
			if (node.Attributes["accent4"] != null)
			{
				ct_ColorMapping.accent4 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent4"].Value);
			}
			if (node.Attributes["accent5"] != null)
			{
				ct_ColorMapping.accent5 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent5"].Value);
			}
			if (node.Attributes["accent6"] != null)
			{
				ct_ColorMapping.accent6 = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["accent6"].Value);
			}
			if (node.Attributes["hlink"] != null)
			{
				ct_ColorMapping.hlink = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["hlink"].Value);
			}
			if (node.Attributes["folHlink"] != null)
			{
				ct_ColorMapping.folHlink = (ST_ColorSchemeIndex)Enum.Parse(typeof(ST_ColorSchemeIndex), node.Attributes["folHlink"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ColorMapping.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ColorMapping;
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x00075E64 File Offset: 0x00074064
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "bg1", this.bg1.ToString());
			XmlHelper.WriteAttribute(sw, "tx1", this.tx1.ToString());
			XmlHelper.WriteAttribute(sw, "bg2", this.bg2.ToString());
			XmlHelper.WriteAttribute(sw, "tx2", this.tx2.ToString());
			XmlHelper.WriteAttribute(sw, "accent1", this.accent1.ToString());
			XmlHelper.WriteAttribute(sw, "accent2", this.accent2.ToString());
			XmlHelper.WriteAttribute(sw, "accent3", this.accent3.ToString());
			XmlHelper.WriteAttribute(sw, "accent4", this.accent4.ToString());
			XmlHelper.WriteAttribute(sw, "accent5", this.accent5.ToString());
			XmlHelper.WriteAttribute(sw, "accent6", this.accent6.ToString());
			XmlHelper.WriteAttribute(sw, "hlink", this.hlink.ToString());
			XmlHelper.WriteAttribute(sw, "folHlink", this.folHlink.ToString());
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x00076003 File Offset: 0x00074203
		// (set) Token: 0x06002CBA RID: 11450 RVA: 0x0007600B File Offset: 0x0007420B
		[XmlElement(Order = 0)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x00076014 File Offset: 0x00074214
		// (set) Token: 0x06002CBC RID: 11452 RVA: 0x0007601C File Offset: 0x0007421C
		[XmlAttribute]
		public ST_ColorSchemeIndex bg1
		{
			get
			{
				return this.bg1Field;
			}
			set
			{
				this.bg1Field = value;
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06002CBD RID: 11453 RVA: 0x00076025 File Offset: 0x00074225
		// (set) Token: 0x06002CBE RID: 11454 RVA: 0x0007602D File Offset: 0x0007422D
		[XmlAttribute]
		public ST_ColorSchemeIndex tx1
		{
			get
			{
				return this.tx1Field;
			}
			set
			{
				this.tx1Field = value;
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x00076036 File Offset: 0x00074236
		// (set) Token: 0x06002CC0 RID: 11456 RVA: 0x0007603E File Offset: 0x0007423E
		[XmlAttribute]
		public ST_ColorSchemeIndex bg2
		{
			get
			{
				return this.bg2Field;
			}
			set
			{
				this.bg2Field = value;
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x00076047 File Offset: 0x00074247
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x0007604F File Offset: 0x0007424F
		[XmlAttribute]
		public ST_ColorSchemeIndex tx2
		{
			get
			{
				return this.tx2Field;
			}
			set
			{
				this.tx2Field = value;
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x00076058 File Offset: 0x00074258
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x00076060 File Offset: 0x00074260
		[XmlAttribute]
		public ST_ColorSchemeIndex accent1
		{
			get
			{
				return this.accent1Field;
			}
			set
			{
				this.accent1Field = value;
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x00076069 File Offset: 0x00074269
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x00076071 File Offset: 0x00074271
		[XmlAttribute]
		public ST_ColorSchemeIndex accent2
		{
			get
			{
				return this.accent2Field;
			}
			set
			{
				this.accent2Field = value;
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x0007607A File Offset: 0x0007427A
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x00076082 File Offset: 0x00074282
		[XmlAttribute]
		public ST_ColorSchemeIndex accent3
		{
			get
			{
				return this.accent3Field;
			}
			set
			{
				this.accent3Field = value;
			}
		}

		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x0007608B File Offset: 0x0007428B
		// (set) Token: 0x06002CCA RID: 11466 RVA: 0x00076093 File Offset: 0x00074293
		[XmlAttribute]
		public ST_ColorSchemeIndex accent4
		{
			get
			{
				return this.accent4Field;
			}
			set
			{
				this.accent4Field = value;
			}
		}

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x0007609C File Offset: 0x0007429C
		// (set) Token: 0x06002CCC RID: 11468 RVA: 0x000760A4 File Offset: 0x000742A4
		[XmlAttribute]
		public ST_ColorSchemeIndex accent5
		{
			get
			{
				return this.accent5Field;
			}
			set
			{
				this.accent5Field = value;
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06002CCD RID: 11469 RVA: 0x000760AD File Offset: 0x000742AD
		// (set) Token: 0x06002CCE RID: 11470 RVA: 0x000760B5 File Offset: 0x000742B5
		[XmlAttribute]
		public ST_ColorSchemeIndex accent6
		{
			get
			{
				return this.accent6Field;
			}
			set
			{
				this.accent6Field = value;
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06002CCF RID: 11471 RVA: 0x000760BE File Offset: 0x000742BE
		// (set) Token: 0x06002CD0 RID: 11472 RVA: 0x000760C6 File Offset: 0x000742C6
		[XmlAttribute]
		public ST_ColorSchemeIndex hlink
		{
			get
			{
				return this.hlinkField;
			}
			set
			{
				this.hlinkField = value;
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06002CD1 RID: 11473 RVA: 0x000760CF File Offset: 0x000742CF
		// (set) Token: 0x06002CD2 RID: 11474 RVA: 0x000760D7 File Offset: 0x000742D7
		[XmlAttribute]
		public ST_ColorSchemeIndex folHlink
		{
			get
			{
				return this.folHlinkField;
			}
			set
			{
				this.folHlinkField = value;
			}
		}

		// Token: 0x04001C97 RID: 7319
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001C98 RID: 7320
		private ST_ColorSchemeIndex bg1Field;

		// Token: 0x04001C99 RID: 7321
		private ST_ColorSchemeIndex tx1Field;

		// Token: 0x04001C9A RID: 7322
		private ST_ColorSchemeIndex bg2Field;

		// Token: 0x04001C9B RID: 7323
		private ST_ColorSchemeIndex tx2Field;

		// Token: 0x04001C9C RID: 7324
		private ST_ColorSchemeIndex accent1Field;

		// Token: 0x04001C9D RID: 7325
		private ST_ColorSchemeIndex accent2Field;

		// Token: 0x04001C9E RID: 7326
		private ST_ColorSchemeIndex accent3Field;

		// Token: 0x04001C9F RID: 7327
		private ST_ColorSchemeIndex accent4Field;

		// Token: 0x04001CA0 RID: 7328
		private ST_ColorSchemeIndex accent5Field;

		// Token: 0x04001CA1 RID: 7329
		private ST_ColorSchemeIndex accent6Field;

		// Token: 0x04001CA2 RID: 7330
		private ST_ColorSchemeIndex hlinkField;

		// Token: 0x04001CA3 RID: 7331
		private ST_ColorSchemeIndex folHlinkField;
	}
}
