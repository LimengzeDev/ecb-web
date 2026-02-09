using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200014B RID: 331
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_RegularTextRun
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x0001C234 File Offset: 0x0001A434
		public static CT_RegularTextRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RegularTextRun ct_RegularTextRun = new CT_RegularTextRun();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_RegularTextRun.rPr = CT_TextCharacterProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "t")
				{
					ct_RegularTextRun.t = xmlNode.InnerText;
				}
			}
			return ct_RegularTextRun;
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0001C2D4 File Offset: 0x0001A4D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.t != null)
			{
				sw.Write("<a:t>");
				sw.Write(XmlHelper.EncodeXml(this.t));
				sw.Write("</a:t>");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0001C35E File Offset: 0x0001A55E
		public CT_TextCharacterProperties AddNewRPr()
		{
			this.rPrField = new CT_TextCharacterProperties();
			return this.rPrField;
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x0001C371 File Offset: 0x0001A571
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x0001C379 File Offset: 0x0001A579
		[XmlElement(Order = 0)]
		public CT_TextCharacterProperties rPr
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

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x0001C382 File Offset: 0x0001A582
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x0001C38A File Offset: 0x0001A58A
		[XmlElement(Order = 1)]
		public string t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0001C393 File Offset: 0x0001A593
		public bool IsSetRPr()
		{
			return this.rPrField != null;
		}

		// Token: 0x04000696 RID: 1686
		private CT_TextCharacterProperties rPrField;

		// Token: 0x04000697 RID: 1687
		private string tField;
	}
}
