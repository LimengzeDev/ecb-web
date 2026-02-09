using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A3 RID: 931
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_RPrDefault
	{
		// Token: 0x06002515 RID: 9493 RVA: 0x0006467C File Offset: 0x0006287C
		public static CT_RPrDefault Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPrDefault ct_RPrDefault = new CT_RPrDefault();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_RPrDefault.rPr = CT_RPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RPrDefault;
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000646FC File Offset: 0x000628FC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002517 RID: 9495 RVA: 0x0006474F File Offset: 0x0006294F
		// (set) Token: 0x06002518 RID: 9496 RVA: 0x00064757 File Offset: 0x00062957
		[XmlElement(Order = 0)]
		public CT_RPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x00064760 File Offset: 0x00062960
		public bool IsSetRPr()
		{
			return this.rPrField != null;
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x0006476E File Offset: 0x0006296E
		public CT_RPr AddNewRPr()
		{
			this.rPrField = new CT_RPr();
			return this.rPrField;
		}

		// Token: 0x04001610 RID: 5648
		private CT_RPr rPrField;
	}
}
