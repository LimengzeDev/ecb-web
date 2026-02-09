using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200044A RID: 1098
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_SolidColorFillProperties
	{
		// Token: 0x06002B9C RID: 11164 RVA: 0x00073E6C File Offset: 0x0007206C
		public static CT_SolidColorFillProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SolidColorFillProperties ct_SolidColorFillProperties = new CT_SolidColorFillProperties();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_SolidColorFillProperties.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_SolidColorFillProperties.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_SolidColorFillProperties.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_SolidColorFillProperties.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_SolidColorFillProperties.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_SolidColorFillProperties.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SolidColorFillProperties;
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x00073F9C File Offset: 0x0007219C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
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

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0007406C File Offset: 0x0007226C
		// (set) Token: 0x06002B9F RID: 11167 RVA: 0x00074074 File Offset: 0x00072274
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

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x0007407D File Offset: 0x0007227D
		// (set) Token: 0x06002BA1 RID: 11169 RVA: 0x00074085 File Offset: 0x00072285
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

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x0007408E File Offset: 0x0007228E
		// (set) Token: 0x06002BA3 RID: 11171 RVA: 0x00074096 File Offset: 0x00072296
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

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x0007409F File Offset: 0x0007229F
		// (set) Token: 0x06002BA5 RID: 11173 RVA: 0x000740A7 File Offset: 0x000722A7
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

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x000740B0 File Offset: 0x000722B0
		// (set) Token: 0x06002BA7 RID: 11175 RVA: 0x000740B8 File Offset: 0x000722B8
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

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x000740C1 File Offset: 0x000722C1
		// (set) Token: 0x06002BA9 RID: 11177 RVA: 0x000740C9 File Offset: 0x000722C9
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

		// Token: 0x06002BAA RID: 11178 RVA: 0x000740D2 File Offset: 0x000722D2
		public bool IsSetSrgbClr()
		{
			return this.srgbClrField != null;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000740E0 File Offset: 0x000722E0
		public CT_SRgbColor AddNewSrgbClr()
		{
			this.srgbClrField = new CT_SRgbColor();
			return this.srgbClrField;
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000740F3 File Offset: 0x000722F3
		public bool IsSetHslClr()
		{
			return this.hslClrField != null;
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x00074101 File Offset: 0x00072301
		public bool IsSetPrstClr()
		{
			return this.prstClrField != null;
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x0007410F File Offset: 0x0007230F
		public bool IsSetSchemeClr()
		{
			return this.schemeClrField != null;
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x0007411D File Offset: 0x0007231D
		public bool IsSetScrgbClr()
		{
			return this.scrgbClrField != null;
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x0007412B File Offset: 0x0007232B
		public bool IsSetSysClr()
		{
			return this.sysClrField != null;
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x00074139 File Offset: 0x00072339
		public void UnsetHslClr()
		{
			this.hslClrField = null;
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x00074142 File Offset: 0x00072342
		public void UnsetPrstClr()
		{
			this.prstClrField = null;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0007414B File Offset: 0x0007234B
		public void UnsetSchemeClr()
		{
			this.schemeClrField = null;
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x00074154 File Offset: 0x00072354
		public void UnsetScrgbClr()
		{
			this.scrgbClrField = null;
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x0007415D File Offset: 0x0007235D
		public void UnsetSysClr()
		{
			this.sysClrField = null;
		}

		// Token: 0x04001BDF RID: 7135
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001BE0 RID: 7136
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001BE1 RID: 7137
		private CT_HslColor hslClrField;

		// Token: 0x04001BE2 RID: 7138
		private CT_SystemColor sysClrField;

		// Token: 0x04001BE3 RID: 7139
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001BE4 RID: 7140
		private CT_PresetColor prstClrField;
	}
}
