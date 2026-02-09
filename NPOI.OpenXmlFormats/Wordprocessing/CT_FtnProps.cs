using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000378 RID: 888
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_FtnDocProps))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FtnProps
	{
		// Token: 0x060023F1 RID: 9201 RVA: 0x0005E32C File Offset: 0x0005C52C
		public static CT_FtnProps Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FtnProps ct_FtnProps = new CT_FtnProps();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_FtnProps.pos = CT_FtnPos.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numFmt")
				{
					ct_FtnProps.numFmt = CT_NumFmt.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numStart")
				{
					ct_FtnProps.numStart = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numRestart")
				{
					ct_FtnProps.numRestart = CT_NumRestart.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_FtnProps;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x0005E414 File Offset: 0x0005C614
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

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x0005E4B2 File Offset: 0x0005C6B2
		// (set) Token: 0x060023F4 RID: 9204 RVA: 0x0005E4BA File Offset: 0x0005C6BA
		[XmlElement(Order = 0)]
		public CT_FtnPos pos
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

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x0005E4C3 File Offset: 0x0005C6C3
		// (set) Token: 0x060023F6 RID: 9206 RVA: 0x0005E4CB File Offset: 0x0005C6CB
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

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x0005E4D4 File Offset: 0x0005C6D4
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x0005E4DC File Offset: 0x0005C6DC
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

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x0005E4E5 File Offset: 0x0005C6E5
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x0005E4ED File Offset: 0x0005C6ED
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

		// Token: 0x040014DE RID: 5342
		private CT_FtnPos posField;

		// Token: 0x040014DF RID: 5343
		private CT_NumFmt numFmtField;

		// Token: 0x040014E0 RID: 5344
		private CT_DecimalNumber numStartField;

		// Token: 0x040014E1 RID: 5345
		private CT_NumRestart numRestartField;
	}
}
