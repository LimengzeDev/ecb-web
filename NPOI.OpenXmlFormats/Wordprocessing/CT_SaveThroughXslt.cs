using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000643 RID: 1603
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SaveThroughXslt
	{
		// Token: 0x0600431F RID: 17183 RVA: 0x0009FF08 File Offset: 0x0009E108
		public static CT_SaveThroughXslt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SaveThroughXslt
			{
				id = XmlHelper.ReadString(node.Attributes["r:id"]),
				solutionID = XmlHelper.ReadString(node.Attributes["w:solutionID"])
			};
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x0009FF58 File Offset: 0x0009E158
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			XmlHelper.WriteAttribute(sw, "w:solutionID", this.solutionID);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001983 RID: 6531
		// (get) Token: 0x06004321 RID: 17185 RVA: 0x0009FFB4 File Offset: 0x0009E1B4
		// (set) Token: 0x06004322 RID: 17186 RVA: 0x0009FFBC File Offset: 0x0009E1BC
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17001984 RID: 6532
		// (get) Token: 0x06004323 RID: 17187 RVA: 0x0009FFC5 File Offset: 0x0009E1C5
		// (set) Token: 0x06004324 RID: 17188 RVA: 0x0009FFCD File Offset: 0x0009E1CD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string solutionID
		{
			get
			{
				return this.solutionIDField;
			}
			set
			{
				this.solutionIDField = value;
			}
		}

		// Token: 0x04002A92 RID: 10898
		private string idField;

		// Token: 0x04002A93 RID: 10899
		private string solutionIDField;
	}
}
