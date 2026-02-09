using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000382 RID: 898
	[XmlInclude(typeof(CT_EdnDocProps))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_EdnProps
	{
		// Token: 0x0600242F RID: 9263 RVA: 0x0005FB1C File Offset: 0x0005DD1C
		public static CT_EdnProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EdnProps ct_EdnProps = new CT_EdnProps();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_EdnProps.pos = CT_EdnPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_EdnProps.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numStart")
				{
					ct_EdnProps.numStart = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRestart")
				{
					ct_EdnProps.numRestart = CT_NumRestart.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_EdnProps;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x0005FC04 File Offset: 0x0005DE04
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.pos != null)
			{
				this.pos.Write(sw, "w:pos");
			}
			if (this.numFmt != null)
			{
				this.numFmt.Write(sw, "w:numFmt");
			}
			if (this.numStart != null)
			{
				this.numStart.Write(sw, "w:numStart");
			}
			if (this.numRestart != null)
			{
				this.numRestart.Write(sw, "w:numRestart");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x0005FCA2 File Offset: 0x0005DEA2
		// (set) Token: 0x06002432 RID: 9266 RVA: 0x0005FCAA File Offset: 0x0005DEAA
		[XmlElement(Order = 0)]
		public CT_EdnPos pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x0005FCB3 File Offset: 0x0005DEB3
		// (set) Token: 0x06002434 RID: 9268 RVA: 0x0005FCBB File Offset: 0x0005DEBB
		[XmlElement(Order = 1)]
		public CT_NumFmt numFmt
		{
			get
			{
				return this.numFmtField;
			}
			set
			{
				this.numFmtField = value;
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06002435 RID: 9269 RVA: 0x0005FCC4 File Offset: 0x0005DEC4
		// (set) Token: 0x06002436 RID: 9270 RVA: 0x0005FCCC File Offset: 0x0005DECC
		[XmlElement(Order = 2)]
		public CT_DecimalNumber numStart
		{
			get
			{
				return this.numStartField;
			}
			set
			{
				this.numStartField = value;
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06002437 RID: 9271 RVA: 0x0005FCD5 File Offset: 0x0005DED5
		// (set) Token: 0x06002438 RID: 9272 RVA: 0x0005FCDD File Offset: 0x0005DEDD
		[XmlElement(Order = 3)]
		public CT_NumRestart numRestart
		{
			get
			{
				return this.numRestartField;
			}
			set
			{
				this.numRestartField = value;
			}
		}

		// Token: 0x04001515 RID: 5397
		private CT_EdnPos posField;

		// Token: 0x04001516 RID: 5398
		private CT_NumFmt numFmtField;

		// Token: 0x04001517 RID: 5399
		private CT_DecimalNumber numStartField;

		// Token: 0x04001518 RID: 5400
		private CT_NumRestart numRestartField;
	}
}
