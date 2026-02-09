using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000440 RID: 1088
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_PresetShadowEffect
	{
		// Token: 0x06002B20 RID: 11040 RVA: 0x00072D0C File Offset: 0x00070F0C
		public static CT_PresetShadowEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PresetShadowEffect ct_PresetShadowEffect = new CT_PresetShadowEffect();
			if (node.Attributes["prst"] != null)
			{
				ct_PresetShadowEffect.prst = (ST_PresetShadowVal)Enum.Parse(typeof(ST_PresetShadowVal), node.Attributes["prst"].Value);
			}
			ct_PresetShadowEffect.dist = XmlHelper.ReadLong(node.Attributes["dist"]);
			ct_PresetShadowEffect.dir = XmlHelper.ReadInt(node.Attributes["dir"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_PresetShadowEffect.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_PresetShadowEffect.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_PresetShadowEffect.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_PresetShadowEffect.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_PresetShadowEffect.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_PresetShadowEffect.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PresetShadowEffect;
		}

		// Token: 0x06002B21 RID: 11041 RVA: 0x00072EB4 File Offset: 0x000710B4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "prst", this.prst.ToString());
			XmlHelper.WriteAttribute(sw, "dist", (double)this.dist);
			XmlHelper.WriteAttribute(sw, "dir", this.dir);
			sw.Write(">");
			if (this.scrgbClr != null)
			{
				this.scrgbClr.Write(sw, "scrgbClr");
			}
			if (this.srgbClr != null)
			{
				this.srgbClr.Write(sw, "srgbClr");
			}
			if (this.hslClr != null)
			{
				this.hslClr.Write(sw, "hslClr");
			}
			if (this.sysClr != null)
			{
				this.sysClr.Write(sw, "sysClr");
			}
			if (this.schemeClr != null)
			{
				this.schemeClr.Write(sw, "schemeClr");
			}
			if (this.prstClr != null)
			{
				this.prstClr.Write(sw, "prstClr");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x00072FCA File Offset: 0x000711CA
		// (set) Token: 0x06002B24 RID: 11044 RVA: 0x00072FD2 File Offset: 0x000711D2
		[XmlElement(Order = 0)]
		public CT_ScRgbColor scrgbClr
		{
			get
			{
				return this.scrgbClrField;
			}
			set
			{
				this.scrgbClrField = value;
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06002B25 RID: 11045 RVA: 0x00072FDB File Offset: 0x000711DB
		// (set) Token: 0x06002B26 RID: 11046 RVA: 0x00072FE3 File Offset: 0x000711E3
		[XmlElement(Order = 1)]
		public CT_SRgbColor srgbClr
		{
			get
			{
				return this.srgbClrField;
			}
			set
			{
				this.srgbClrField = value;
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06002B27 RID: 11047 RVA: 0x00072FEC File Offset: 0x000711EC
		// (set) Token: 0x06002B28 RID: 11048 RVA: 0x00072FF4 File Offset: 0x000711F4
		[XmlElement(Order = 2)]
		public CT_HslColor hslClr
		{
			get
			{
				return this.hslClrField;
			}
			set
			{
				this.hslClrField = value;
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06002B29 RID: 11049 RVA: 0x00072FFD File Offset: 0x000711FD
		// (set) Token: 0x06002B2A RID: 11050 RVA: 0x00073005 File Offset: 0x00071205
		[XmlElement(Order = 3)]
		public CT_SystemColor sysClr
		{
			get
			{
				return this.sysClrField;
			}
			set
			{
				this.sysClrField = value;
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06002B2B RID: 11051 RVA: 0x0007300E File Offset: 0x0007120E
		// (set) Token: 0x06002B2C RID: 11052 RVA: 0x00073016 File Offset: 0x00071216
		[XmlElement(Order = 4)]
		public CT_SchemeColor schemeClr
		{
			get
			{
				return this.schemeClrField;
			}
			set
			{
				this.schemeClrField = value;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06002B2D RID: 11053 RVA: 0x0007301F File Offset: 0x0007121F
		// (set) Token: 0x06002B2E RID: 11054 RVA: 0x00073027 File Offset: 0x00071227
		[XmlElement(Order = 5)]
		public CT_PresetColor prstClr
		{
			get
			{
				return this.prstClrField;
			}
			set
			{
				this.prstClrField = value;
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06002B2F RID: 11055 RVA: 0x00073030 File Offset: 0x00071230
		// (set) Token: 0x06002B30 RID: 11056 RVA: 0x00073038 File Offset: 0x00071238
		[XmlAttribute]
		public ST_PresetShadowVal prst
		{
			get
			{
				return this.prstField;
			}
			set
			{
				this.prstField = value;
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x00073041 File Offset: 0x00071241
		// (set) Token: 0x06002B32 RID: 11058 RVA: 0x00073049 File Offset: 0x00071249
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long dist
		{
			get
			{
				return this.distField;
			}
			set
			{
				this.distField = value;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06002B33 RID: 11059 RVA: 0x00073052 File Offset: 0x00071252
		// (set) Token: 0x06002B34 RID: 11060 RVA: 0x0007305A File Offset: 0x0007125A
		[XmlAttribute]
		[DefaultValue(0)]
		public int dir
		{
			get
			{
				return this.dirField;
			}
			set
			{
				this.dirField = value;
			}
		}

		// Token: 0x04001B96 RID: 7062
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001B97 RID: 7063
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001B98 RID: 7064
		private CT_HslColor hslClrField;

		// Token: 0x04001B99 RID: 7065
		private CT_SystemColor sysClrField;

		// Token: 0x04001B9A RID: 7066
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001B9B RID: 7067
		private CT_PresetColor prstClrField;

		// Token: 0x04001B9C RID: 7068
		private ST_PresetShadowVal prstField;

		// Token: 0x04001B9D RID: 7069
		private long distField;

		// Token: 0x04001B9E RID: 7070
		private int dirField;
	}
}
