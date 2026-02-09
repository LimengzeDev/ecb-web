using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000447 RID: 1095
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GlowEffect
	{
		// Token: 0x06002B78 RID: 11128 RVA: 0x000738E0 File Offset: 0x00071AE0
		public static CT_GlowEffect Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GlowEffect ct_GlowEffect = new CT_GlowEffect();
			ct_GlowEffect.rad = XmlHelper.ReadLong(node.Attributes["rad"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_GlowEffect.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_GlowEffect.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_GlowEffect.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_GlowEffect.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_GlowEffect.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_GlowEffect.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GlowEffect;
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x00073A2C File Offset: 0x00071C2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rad", (double)this.rad);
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

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06002B7B RID: 11131 RVA: 0x00073B16 File Offset: 0x00071D16
		// (set) Token: 0x06002B7C RID: 11132 RVA: 0x00073B1E File Offset: 0x00071D1E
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

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06002B7D RID: 11133 RVA: 0x00073B27 File Offset: 0x00071D27
		// (set) Token: 0x06002B7E RID: 11134 RVA: 0x00073B2F File Offset: 0x00071D2F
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

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06002B7F RID: 11135 RVA: 0x00073B38 File Offset: 0x00071D38
		// (set) Token: 0x06002B80 RID: 11136 RVA: 0x00073B40 File Offset: 0x00071D40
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

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x00073B49 File Offset: 0x00071D49
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x00073B51 File Offset: 0x00071D51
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

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x00073B5A File Offset: 0x00071D5A
		// (set) Token: 0x06002B84 RID: 11140 RVA: 0x00073B62 File Offset: 0x00071D62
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

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06002B85 RID: 11141 RVA: 0x00073B6B File Offset: 0x00071D6B
		// (set) Token: 0x06002B86 RID: 11142 RVA: 0x00073B73 File Offset: 0x00071D73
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

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06002B87 RID: 11143 RVA: 0x00073B7C File Offset: 0x00071D7C
		// (set) Token: 0x06002B88 RID: 11144 RVA: 0x00073B84 File Offset: 0x00071D84
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
		public long rad
		{
			get
			{
				return this.radField;
			}
			set
			{
				this.radField = value;
			}
		}

		// Token: 0x04001BD1 RID: 7121
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001BD2 RID: 7122
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001BD3 RID: 7123
		private CT_HslColor hslClrField;

		// Token: 0x04001BD4 RID: 7124
		private CT_SystemColor sysClrField;

		// Token: 0x04001BD5 RID: 7125
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001BD6 RID: 7126
		private CT_PresetColor prstClrField;

		// Token: 0x04001BD7 RID: 7127
		private long radField;
	}
}
