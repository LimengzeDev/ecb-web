using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000380 RID: 896
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FtnDocProps : CT_FtnProps
	{
		// Token: 0x06002425 RID: 9253 RVA: 0x0005F874 File Offset: 0x0005DA74
		public new static CT_FtnDocProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FtnDocProps ct_FtnDocProps = new CT_FtnDocProps();
			ct_FtnDocProps.footnote = new List<CT_FtnEdnSepRef>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_FtnDocProps.pos = CT_FtnPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_FtnDocProps.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numStart")
				{
					ct_FtnDocProps.numStart = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRestart")
				{
					ct_FtnDocProps.numRestart = CT_NumRestart.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "footnote")
				{
					ct_FtnDocProps.footnote.Add(CT_FtnEdnSepRef.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_FtnDocProps;
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x0005F990 File Offset: 0x0005DB90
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
			if (this.footnote != null)
			{
				foreach (CT_FtnEdnSepRef ct_FtnEdnSepRef in this.footnote)
				{
					ct_FtnEdnSepRef.Write(sw, "footnote");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x0005FA84 File Offset: 0x0005DC84
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x0005FA8C File Offset: 0x0005DC8C
		[XmlElement("footnote", Order = 0)]
		public List<CT_FtnEdnSepRef> footnote
		{
			get
			{
				return this.footnoteField;
			}
			set
			{
				this.footnoteField = value;
			}
		}

		// Token: 0x04001513 RID: 5395
		private List<CT_FtnEdnSepRef> footnoteField;
	}
}
