using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040C RID: 1036
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_StyleMatrixReference
	{
		// Token: 0x060027EF RID: 10223 RVA: 0x0006BC20 File Offset: 0x00069E20
		public static CT_StyleMatrixReference Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_StyleMatrixReference ct_StyleMatrixReference = new CT_StyleMatrixReference();
			ct_StyleMatrixReference.idx = XmlHelper.ReadUInt(node.Attributes["idx"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_StyleMatrixReference.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_StyleMatrixReference.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_StyleMatrixReference.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_StyleMatrixReference.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_StyleMatrixReference.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_StyleMatrixReference.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_StyleMatrixReference;
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x0006BD6C File Offset: 0x00069F6C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "idx", this.idx, true);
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

		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x060027F1 RID: 10225 RVA: 0x0006BE50 File Offset: 0x0006A050
		// (set) Token: 0x060027F2 RID: 10226 RVA: 0x0006BE58 File Offset: 0x0006A058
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

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x0006BE61 File Offset: 0x0006A061
		// (set) Token: 0x060027F4 RID: 10228 RVA: 0x0006BE69 File Offset: 0x0006A069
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

		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060027F5 RID: 10229 RVA: 0x0006BE72 File Offset: 0x0006A072
		// (set) Token: 0x060027F6 RID: 10230 RVA: 0x0006BE7A File Offset: 0x0006A07A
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

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060027F7 RID: 10231 RVA: 0x0006BE83 File Offset: 0x0006A083
		// (set) Token: 0x060027F8 RID: 10232 RVA: 0x0006BE8B File Offset: 0x0006A08B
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

		// Token: 0x060027F9 RID: 10233 RVA: 0x0006BE94 File Offset: 0x0006A094
		public CT_SchemeColor AddNewSchemeClr()
		{
			this.schemeClrField = new CT_SchemeColor();
			return this.schemeClrField;
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060027FA RID: 10234 RVA: 0x0006BEA7 File Offset: 0x0006A0A7
		// (set) Token: 0x060027FB RID: 10235 RVA: 0x0006BEAF File Offset: 0x0006A0AF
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

		// Token: 0x17000E5B RID: 3675
		// (get) Token: 0x060027FC RID: 10236 RVA: 0x0006BEB8 File Offset: 0x0006A0B8
		// (set) Token: 0x060027FD RID: 10237 RVA: 0x0006BEC0 File Offset: 0x0006A0C0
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

		// Token: 0x17000E5C RID: 3676
		// (get) Token: 0x060027FE RID: 10238 RVA: 0x0006BEC9 File Offset: 0x0006A0C9
		// (set) Token: 0x060027FF RID: 10239 RVA: 0x0006BED1 File Offset: 0x0006A0D1
		[XmlAttribute]
		public uint idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x04001A53 RID: 6739
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001A54 RID: 6740
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001A55 RID: 6741
		private CT_HslColor hslClrField;

		// Token: 0x04001A56 RID: 6742
		private CT_SystemColor sysClrField;

		// Token: 0x04001A57 RID: 6743
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001A58 RID: 6744
		private CT_PresetColor prstClrField;

		// Token: 0x04001A59 RID: 6745
		private uint idxField;
	}
}
