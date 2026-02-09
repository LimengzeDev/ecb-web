using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030F RID: 783
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NumPr
	{
		// Token: 0x0600211D RID: 8477 RVA: 0x0005291C File Offset: 0x00050B1C
		public static CT_NumPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumPr ct_NumPr = new CT_NumPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "ilvl")
				{
					ct_NumPr.ilvl = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numId")
				{
					ct_NumPr.numId = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numberingChange")
				{
					ct_NumPr.numberingChange = CT_TrackChangeNumbering.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ins")
				{
					ct_NumPr.ins = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NumPr;
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x00052A04 File Offset: 0x00050C04
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.ilvl != null)
			{
				this.ilvl.Write(sw, "ilvl");
			}
			if (this.numId != null)
			{
				this.numId.Write(sw, "numId");
			}
			if (this.numberingChange != null)
			{
				this.numberingChange.Write(sw, "numberingChange");
			}
			if (this.ins != null)
			{
				this.ins.Write(sw, "ins");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x00052AA2 File Offset: 0x00050CA2
		// (set) Token: 0x06002120 RID: 8480 RVA: 0x00052AAA File Offset: 0x00050CAA
		[XmlElement(Order = 0)]
		public CT_DecimalNumber ilvl
		{
			get
			{
				return this.ilvlField;
			}
			set
			{
				this.ilvlField = value;
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x00052AB3 File Offset: 0x00050CB3
		// (set) Token: 0x06002122 RID: 8482 RVA: 0x00052ABB File Offset: 0x00050CBB
		[XmlElement(Order = 1)]
		public CT_DecimalNumber numId
		{
			get
			{
				return this.numIdField;
			}
			set
			{
				this.numIdField = value;
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x00052AC4 File Offset: 0x00050CC4
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x00052ACC File Offset: 0x00050CCC
		[XmlElement(Order = 2)]
		public CT_TrackChangeNumbering numberingChange
		{
			get
			{
				return this.numberingChangeField;
			}
			set
			{
				this.numberingChangeField = value;
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x00052AD5 File Offset: 0x00050CD5
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x00052ADD File Offset: 0x00050CDD
		[XmlElement(Order = 3)]
		public CT_TrackChange ins
		{
			get
			{
				return this.insField;
			}
			set
			{
				this.insField = value;
			}
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x00052AE6 File Offset: 0x00050CE6
		public CT_DecimalNumber AddNewNumId()
		{
			this.numId = new CT_DecimalNumber();
			return this.numId;
		}

		// Token: 0x04001256 RID: 4694
		private CT_DecimalNumber ilvlField;

		// Token: 0x04001257 RID: 4695
		private CT_DecimalNumber numIdField;

		// Token: 0x04001258 RID: 4696
		private CT_TrackChangeNumbering numberingChangeField;

		// Token: 0x04001259 RID: 4697
		private CT_TrackChange insField;
	}
}
