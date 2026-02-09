using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E8 RID: 488
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMathPara
	{
		// Token: 0x060011F0 RID: 4592 RVA: 0x00029B98 File Offset: 0x00027D98
		public static CT_OMathPara Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMathPara ct_OMathPara = new CT_OMathPara();
			ct_OMathPara.oMath = new List<CT_OMath>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "oMathParaPr")
				{
					ct_OMathPara.oMathParaPr = CT_OMathParaPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oMath")
				{
					ct_OMathPara.oMath.Add(CT_OMath.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_OMathPara;
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x00029C48 File Offset: 0x00027E48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.oMathParaPr != null)
			{
				this.oMathParaPr.Write(sw, "oMathParaPr");
			}
			if (this.oMath != null)
			{
				foreach (CT_OMath ct_OMath in this.oMath)
				{
					ct_OMath.Write(sw, "oMath");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00029CF0 File Offset: 0x00027EF0
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x00029CF8 File Offset: 0x00027EF8
		[XmlElement(Order = 0)]
		public CT_OMathParaPr oMathParaPr
		{
			get
			{
				return this.oMathParaPrField;
			}
			set
			{
				this.oMathParaPrField = value;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00029D01 File Offset: 0x00027F01
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x00029D09 File Offset: 0x00027F09
		[XmlElement("oMath", Order = 1)]
		public List<CT_OMath> oMath
		{
			get
			{
				return this.oMathField;
			}
			set
			{
				this.oMathField = value;
			}
		}

		// Token: 0x040009EE RID: 2542
		private CT_OMathParaPr oMathParaPrField;

		// Token: 0x040009EF RID: 2543
		private List<CT_OMath> oMathField;
	}
}
