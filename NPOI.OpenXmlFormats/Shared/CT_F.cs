using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CA RID: 458
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_F
	{
		// Token: 0x060010FA RID: 4346 RVA: 0x000271F0 File Offset: 0x000253F0
		public static CT_F Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_F ct_F = new CT_F();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fPr")
				{
					ct_F.fPr = CT_FPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "num")
				{
					ct_F.num = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "den")
				{
					ct_F.den = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_F;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x000272B0 File Offset: 0x000254B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.fPr != null)
			{
				this.fPr.Write(sw, "fPr");
			}
			if (this.num != null)
			{
				this.num.Write(sw, "num");
			}
			if (this.den != null)
			{
				this.den.Write(sw, "den");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x00027335 File Offset: 0x00025535
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0002733D File Offset: 0x0002553D
		[XmlElement(Order = 0)]
		public CT_FPr fPr
		{
			get
			{
				return this.fPrField;
			}
			set
			{
				this.fPrField = value;
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x00027346 File Offset: 0x00025546
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0002734E File Offset: 0x0002554E
		[XmlElement(Order = 1)]
		public CT_OMathArg num
		{
			get
			{
				return this.numField;
			}
			set
			{
				this.numField = value;
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x00027357 File Offset: 0x00025557
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0002735F File Offset: 0x0002555F
		[XmlElement(Order = 2)]
		public CT_OMathArg den
		{
			get
			{
				return this.denField;
			}
			set
			{
				this.denField = value;
			}
		}

		// Token: 0x0400099E RID: 2462
		private CT_FPr fPrField;

		// Token: 0x0400099F RID: 2463
		private CT_OMathArg numField;

		// Token: 0x040009A0 RID: 2464
		private CT_OMathArg denField;
	}
}
