using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000444 RID: 1092
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_InnerShadowEffect
	{
		// Token: 0x06002B5B RID: 11099 RVA: 0x00073560 File Offset: 0x00071760
		public static CT_InnerShadowEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_InnerShadowEffect ct_InnerShadowEffect = new CT_InnerShadowEffect();
			ct_InnerShadowEffect.blurRad = XmlHelper.ReadLong(node.Attributes["blurRad"]);
			ct_InnerShadowEffect.dist = XmlHelper.ReadLong(node.Attributes["dist"]);
			ct_InnerShadowEffect.dir = XmlHelper.ReadInt(node.Attributes["dir"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_InnerShadowEffect.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_InnerShadowEffect.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_InnerShadowEffect.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_InnerShadowEffect.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_InnerShadowEffect.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_InnerShadowEffect.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_InnerShadowEffect;
		}

		// Token: 0x06002B5C RID: 11100 RVA: 0x000736E0 File Offset: 0x000718E0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "blurRad", (double)this.blurRad);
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

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000737ED File Offset: 0x000719ED
		// (set) Token: 0x06002B5F RID: 11103 RVA: 0x000737F5 File Offset: 0x000719F5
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

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06002B60 RID: 11104 RVA: 0x000737FE File Offset: 0x000719FE
		// (set) Token: 0x06002B61 RID: 11105 RVA: 0x00073806 File Offset: 0x00071A06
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

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x0007380F File Offset: 0x00071A0F
		// (set) Token: 0x06002B63 RID: 11107 RVA: 0x00073817 File Offset: 0x00071A17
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

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x00073820 File Offset: 0x00071A20
		// (set) Token: 0x06002B65 RID: 11109 RVA: 0x00073828 File Offset: 0x00071A28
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

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x00073831 File Offset: 0x00071A31
		// (set) Token: 0x06002B67 RID: 11111 RVA: 0x00073839 File Offset: 0x00071A39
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

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x00073842 File Offset: 0x00071A42
		// (set) Token: 0x06002B69 RID: 11113 RVA: 0x0007384A File Offset: 0x00071A4A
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

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x00073853 File Offset: 0x00071A53
		// (set) Token: 0x06002B6B RID: 11115 RVA: 0x0007385B File Offset: 0x00071A5B
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long blurRad
		{
			get
			{
				return this.blurRadField;
			}
			set
			{
				this.blurRadField = value;
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06002B6C RID: 11116 RVA: 0x00073864 File Offset: 0x00071A64
		// (set) Token: 0x06002B6D RID: 11117 RVA: 0x0007386C File Offset: 0x00071A6C
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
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

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06002B6E RID: 11118 RVA: 0x00073875 File Offset: 0x00071A75
		// (set) Token: 0x06002B6F RID: 11119 RVA: 0x0007387D File Offset: 0x00071A7D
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

		// Token: 0x04001BC5 RID: 7109
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001BC6 RID: 7110
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001BC7 RID: 7111
		private CT_HslColor hslClrField;

		// Token: 0x04001BC8 RID: 7112
		private CT_SystemColor sysClrField;

		// Token: 0x04001BC9 RID: 7113
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001BCA RID: 7114
		private CT_PresetColor prstClrField;

		// Token: 0x04001BCB RID: 7115
		private long blurRadField;

		// Token: 0x04001BCC RID: 7116
		private long distField;

		// Token: 0x04001BCD RID: 7117
		private int dirField;
	}
}
