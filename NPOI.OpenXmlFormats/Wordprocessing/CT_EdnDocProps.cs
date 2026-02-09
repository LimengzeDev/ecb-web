using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000385 RID: 901
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_EdnDocProps : CT_EdnProps
	{
		// Token: 0x0600243E RID: 9278 RVA: 0x0005FDB4 File Offset: 0x0005DFB4
		public new static CT_EdnDocProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EdnDocProps ct_EdnDocProps = new CT_EdnDocProps();
			ct_EdnDocProps.endnote = new List<CT_FtnEdnSepRef>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_EdnDocProps.pos = CT_EdnPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_EdnDocProps.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numStart")
				{
					ct_EdnDocProps.numStart = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRestart")
				{
					ct_EdnDocProps.numRestart = CT_NumRestart.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endnote")
				{
					ct_EdnDocProps.endnote.Add(CT_FtnEdnSepRef.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_EdnDocProps;
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x0005FED0 File Offset: 0x0005E0D0
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (base.pos != null)
			{
				base.pos.Write(sw, "pos");
			}
			if (base.numFmt != null)
			{
				base.numFmt.Write(sw, "numFmt");
			}
			if (base.numStart != null)
			{
				base.numStart.Write(sw, "numStart");
			}
			if (base.numRestart != null)
			{
				base.numRestart.Write(sw, "numRestart");
			}
			if (this.endnote != null)
			{
				foreach (CT_FtnEdnSepRef ct_FtnEdnSepRef in this.endnote)
				{
					ct_FtnEdnSepRef.Write(sw, "endnote");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06002441 RID: 9281 RVA: 0x0005FFCC File Offset: 0x0005E1CC
		// (set) Token: 0x06002442 RID: 9282 RVA: 0x0005FFD4 File Offset: 0x0005E1D4
		[XmlElement("endnote", Order = 0)]
		public List<CT_FtnEdnSepRef> endnote
		{
			get
			{
				return this.endnoteField;
			}
			set
			{
				this.endnoteField = value;
			}
		}

		// Token: 0x0400151D RID: 5405
		private List<CT_FtnEdnSepRef> endnoteField;
	}
}
