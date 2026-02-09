using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A2 RID: 930
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocDefaults
	{
		// Token: 0x0600250A RID: 9482 RVA: 0x00064504 File Offset: 0x00062704
		public static CT_DocDefaults Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DocDefaults ct_DocDefaults = new CT_DocDefaults();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPrDefault")
				{
					ct_DocDefaults.rPrDefault = CT_RPrDefault.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pPrDefault")
				{
					ct_DocDefaults.pPrDefault = CT_PPrDefault.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DocDefaults;
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x000645A4 File Offset: 0x000627A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rPrDefault != null)
			{
				this.rPrDefault.Write(sw, "rPrDefault");
			}
			if (this.pPrDefault != null)
			{
				this.pPrDefault.Write(sw, "pPrDefault");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x00064610 File Offset: 0x00062810
		// (set) Token: 0x0600250D RID: 9485 RVA: 0x00064618 File Offset: 0x00062818
		[XmlElement(Order = 0)]
		public CT_RPrDefault rPrDefault
		{
			get
			{
				return this.rPrDefaultField;
			}
			set
			{
				this.rPrDefaultField = value;
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x00064621 File Offset: 0x00062821
		// (set) Token: 0x0600250F RID: 9487 RVA: 0x00064629 File Offset: 0x00062829
		[XmlElement(Order = 1)]
		public CT_PPrDefault pPrDefault
		{
			get
			{
				return this.pPrDefaultField;
			}
			set
			{
				this.pPrDefaultField = value;
			}
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x00064632 File Offset: 0x00062832
		public bool IsSetRPrDefault()
		{
			return this.rPrDefaultField != null;
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x00064640 File Offset: 0x00062840
		public CT_RPrDefault AddNewRPrDefault()
		{
			this.rPrDefaultField = new CT_RPrDefault();
			return this.rPrDefaultField;
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x00064653 File Offset: 0x00062853
		public bool IsSetPPrDefault()
		{
			return this.pPrDefaultField != null;
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x00064661 File Offset: 0x00062861
		public CT_PPrDefault AddNewPPrDefault()
		{
			this.pPrDefaultField = new CT_PPrDefault();
			return this.pPrDefaultField;
		}

		// Token: 0x0400160E RID: 5646
		private CT_RPrDefault rPrDefaultField;

		// Token: 0x0400160F RID: 5647
		private CT_PPrDefault pPrDefaultField;
	}
}
