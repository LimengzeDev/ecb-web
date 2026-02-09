using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000352 RID: 850
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AltChunkPr
	{
		// Token: 0x06002306 RID: 8966 RVA: 0x0005A448 File Offset: 0x00058648
		public static CT_AltChunkPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AltChunkPr ct_AltChunkPr = new CT_AltChunkPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "matchSrc")
				{
					ct_AltChunkPr.matchSrc = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AltChunkPr;
		}

		// Token: 0x06002307 RID: 8967 RVA: 0x0005A4C8 File Offset: 0x000586C8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.matchSrc != null)
			{
				this.matchSrc.Write(sw, "matchSrc");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002308 RID: 8968 RVA: 0x0005A51B File Offset: 0x0005871B
		// (set) Token: 0x06002309 RID: 8969 RVA: 0x0005A523 File Offset: 0x00058723
		[XmlElement(Order = 0)]
		public CT_OnOff matchSrc
		{
			get
			{
				return this.matchSrcField;
			}
			set
			{
				this.matchSrcField = value;
			}
		}

		// Token: 0x040013C5 RID: 5061
		private CT_OnOff matchSrcField;
	}
}
