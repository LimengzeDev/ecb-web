using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200040D RID: 1037
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FontReference
	{
		// Token: 0x06002801 RID: 10241 RVA: 0x0006BEE4 File Offset: 0x0006A0E4
		public static CT_FontReference Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FontReference ct_FontReference = new CT_FontReference();
			if (node.Attributes["idx"] != null)
			{
				ct_FontReference.idx = (ST_FontCollectionIndex)Enum.Parse(typeof(ST_FontCollectionIndex), node.Attributes["idx"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "scrgbClr")
				{
					ct_FontReference.scrgbClr = CT_ScRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "srgbClr")
				{
					ct_FontReference.srgbClr = CT_SRgbColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hslClr")
				{
					ct_FontReference.hslClr = CT_HslColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sysClr")
				{
					ct_FontReference.sysClr = CT_SystemColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "schemeClr")
				{
					ct_FontReference.schemeClr = CT_SchemeColor.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstClr")
				{
					ct_FontReference.prstClr = CT_PresetColor.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FontReference;
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x0006C054 File Offset: 0x0006A254
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "idx", this.idx.ToString());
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

		// Token: 0x17000E5D RID: 3677
		// (get) Token: 0x06002803 RID: 10243 RVA: 0x0006C13F File Offset: 0x0006A33F
		// (set) Token: 0x06002804 RID: 10244 RVA: 0x0006C147 File Offset: 0x0006A347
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

		// Token: 0x17000E5E RID: 3678
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x0006C150 File Offset: 0x0006A350
		// (set) Token: 0x06002806 RID: 10246 RVA: 0x0006C158 File Offset: 0x0006A358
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

		// Token: 0x17000E5F RID: 3679
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x0006C161 File Offset: 0x0006A361
		// (set) Token: 0x06002808 RID: 10248 RVA: 0x0006C169 File Offset: 0x0006A369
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

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x0006C172 File Offset: 0x0006A372
		// (set) Token: 0x0600280A RID: 10250 RVA: 0x0006C17A File Offset: 0x0006A37A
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

		// Token: 0x0600280B RID: 10251 RVA: 0x0006C183 File Offset: 0x0006A383
		public CT_SchemeColor AddNewSchemeClr()
		{
			this.schemeClrField = new CT_SchemeColor();
			return this.schemeClrField;
		}

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0006C196 File Offset: 0x0006A396
		// (set) Token: 0x0600280D RID: 10253 RVA: 0x0006C19E File Offset: 0x0006A39E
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

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0006C1A7 File Offset: 0x0006A3A7
		// (set) Token: 0x0600280F RID: 10255 RVA: 0x0006C1AF File Offset: 0x0006A3AF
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

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06002810 RID: 10256 RVA: 0x0006C1B8 File Offset: 0x0006A3B8
		// (set) Token: 0x06002811 RID: 10257 RVA: 0x0006C1C0 File Offset: 0x0006A3C0
		[XmlAttribute]
		public ST_FontCollectionIndex idx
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

		// Token: 0x04001A5A RID: 6746
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001A5B RID: 6747
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001A5C RID: 6748
		private CT_HslColor hslClrField;

		// Token: 0x04001A5D RID: 6749
		private CT_SystemColor sysClrField;

		// Token: 0x04001A5E RID: 6750
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001A5F RID: 6751
		private CT_PresetColor prstClrField;

		// Token: 0x04001A60 RID: 6752
		private ST_FontCollectionIndex idxField;
	}
}
