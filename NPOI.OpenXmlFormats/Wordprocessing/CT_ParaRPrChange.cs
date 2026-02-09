using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000617 RID: 1559
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ParaRPrChange : CT_TrackChange
	{
		// Token: 0x0600407B RID: 16507 RVA: 0x00097C74 File Offset: 0x00095E74
		public new static CT_ParaRPrChange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ParaRPrChange ct_ParaRPrChange = new CT_ParaRPrChange();
			ct_ParaRPrChange.author = XmlHelper.ReadString(node.Attributes["author"]);
			ct_ParaRPrChange.date = XmlHelper.ReadString(node.Attributes["date"]);
			ct_ParaRPrChange.id = XmlHelper.ReadString(node.Attributes["id"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_ParaRPrChange.rPr = CT_ParaRPrOriginal.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ParaRPrChange;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x00097D44 File Offset: 0x00095F44
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "author", base.author);
			XmlHelper.WriteAttribute(sw, "date", base.date);
			XmlHelper.WriteAttribute(sw, "id", base.id);
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700185B RID: 6235
		// (get) Token: 0x0600407E RID: 16510 RVA: 0x00097DD2 File Offset: 0x00095FD2
		// (set) Token: 0x0600407F RID: 16511 RVA: 0x00097DDA File Offset: 0x00095FDA
		[XmlElement(Order = 0)]
		public CT_ParaRPrOriginal rPr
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

		// Token: 0x040028E7 RID: 10471
		private CT_ParaRPrOriginal rPrField;
	}
}
