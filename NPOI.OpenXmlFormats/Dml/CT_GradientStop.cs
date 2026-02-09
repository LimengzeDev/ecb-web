using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044C RID: 1100
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GradientStop
	{
		// Token: 0x06002BCA RID: 11210 RVA: 0x00074410 File Offset: 0x00072610
		public static CT_GradientStop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GradientStop ct_GradientStop = new CT_GradientStop();
			ct_GradientStop.pos = XmlHelper.ReadInt(node.Attributes["pos"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_GradientStop.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_GradientStop.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_GradientStop.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_GradientStop.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_GradientStop.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_GradientStop.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GradientStop;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x0007455C File Offset: 0x0007275C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "pos", this.pos);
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
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06002BCC RID: 11212 RVA: 0x0007463D File Offset: 0x0007283D
		// (set) Token: 0x06002BCD RID: 11213 RVA: 0x00074645 File Offset: 0x00072845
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

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06002BCE RID: 11214 RVA: 0x0007464E File Offset: 0x0007284E
		// (set) Token: 0x06002BCF RID: 11215 RVA: 0x00074656 File Offset: 0x00072856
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

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06002BD0 RID: 11216 RVA: 0x0007465F File Offset: 0x0007285F
		// (set) Token: 0x06002BD1 RID: 11217 RVA: 0x00074667 File Offset: 0x00072867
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

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06002BD2 RID: 11218 RVA: 0x00074670 File Offset: 0x00072870
		// (set) Token: 0x06002BD3 RID: 11219 RVA: 0x00074678 File Offset: 0x00072878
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

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06002BD4 RID: 11220 RVA: 0x00074681 File Offset: 0x00072881
		// (set) Token: 0x06002BD5 RID: 11221 RVA: 0x00074689 File Offset: 0x00072889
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

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x00074692 File Offset: 0x00072892
		// (set) Token: 0x06002BD7 RID: 11223 RVA: 0x0007469A File Offset: 0x0007289A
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

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000746A3 File Offset: 0x000728A3
		// (set) Token: 0x06002BD9 RID: 11225 RVA: 0x000746AB File Offset: 0x000728AB
		[XmlAttribute]
		public int pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x04001BED RID: 7149
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001BEE RID: 7150
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001BEF RID: 7151
		private CT_HslColor hslClrField;

		// Token: 0x04001BF0 RID: 7152
		private CT_SystemColor sysClrField;

		// Token: 0x04001BF1 RID: 7153
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001BF2 RID: 7154
		private CT_PresetColor prstClrField;

		// Token: 0x04001BF3 RID: 7155
		private int posField;
	}
}
