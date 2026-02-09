using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.OPC.Internal;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000271 RID: 625
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Fill
	{
		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06001AE4 RID: 6884 RVA: 0x000401E9 File Offset: 0x0003E3E9
		// (set) Token: 0x06001AE5 RID: 6885 RVA: 0x000401F1 File Offset: 0x0003E3F1
		[XmlElement]
		public CT_PatternFill patternFill
		{
			get
			{
				return this.patternFillField;
			}
			set
			{
				this.patternFillField = value;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x000401FA File Offset: 0x0003E3FA
		// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x00040202 File Offset: 0x0003E402
		[XmlElement]
		public CT_GradientFill gradientFill
		{
			get
			{
				return this.gradientFillField;
			}
			set
			{
				this.gradientFillField = value;
			}
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x0004020B File Offset: 0x0003E40B
		public CT_PatternFill GetPatternFill()
		{
			return this.patternFillField;
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x00040213 File Offset: 0x0003E413
		public CT_PatternFill AddNewPatternFill()
		{
			this.patternFillField = new CT_PatternFill();
			return this.GetPatternFill();
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x00040226 File Offset: 0x0003E426
		public bool IsSetPatternFill()
		{
			return this.patternFillField != null;
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x00040234 File Offset: 0x0003E434
		public CT_Fill Copy()
		{
			return CT_Fill.Parse(this.ToString());
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x00040244 File Offset: 0x0003E444
		public static CT_Fill Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Fill ct_Fill = new CT_Fill();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "patternFill")
				{
					ct_Fill.patternFill = CT_PatternFill.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradientFill")
				{
					ct_Fill.gradientFill = CT_GradientFill.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Fill;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000402E4 File Offset: 0x0003E4E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.patternFill != null)
			{
				this.patternFill.Write(sw, "patternFill");
			}
			if (this.gradientFill != null)
			{
				this.gradientFill.Write(sw, "gradientFill");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x00040350 File Offset: 0x0003E550
		public override string ToString()
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				this.Write(streamWriter, "fill");
				streamWriter.Flush();
				memoryStream.Position = 0L;
				StreamReader streamReader = new StreamReader(memoryStream);
				string text = streamReader.ReadToEnd();
				result = text;
			}
			return result;
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000403B4 File Offset: 0x0003E5B4
		public static CT_Fill Parse(string p)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(p);
			return CT_Fill.Parse(xmlDocument.DocumentElement, CT_Fill.CreateDefaultNSM());
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x000403E0 File Offset: 0x0003E5E0
		internal static XmlNamespaceManager CreateDefaultNSM()
		{
			NameTable nameTable = new NameTable();
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
			xmlNamespaceManager.AddNamespace(string.Empty, "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			xmlNamespaceManager.AddNamespace("d", "http://schemas.openxmlformats.org/spreadsheetml/2006/main");
			xmlNamespaceManager.AddNamespace("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			xmlNamespaceManager.AddNamespace("xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
			xmlNamespaceManager.AddNamespace("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
			xmlNamespaceManager.AddNamespace("c", "http://schemas.openxmlformats.org/drawingml/2006/chart");
			xmlNamespaceManager.AddNamespace("vt", "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");
			xmlNamespaceManager.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
			xmlNamespaceManager.AddNamespace("wp", "http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing");
			xmlNamespaceManager.AddNamespace("m", "http://schemas.openxmlformats.org/officeDocument/2006/math");
			xmlNamespaceManager.AddNamespace("ve", "http://schemas.openxmlformats.org/markup-compatibility/2006");
			xmlNamespaceManager.AddNamespace("o", "urn:schemas-microsoft-com:office:office");
			xmlNamespaceManager.AddNamespace("v", "urn:schemas-microsoft-com:vml");
			xmlNamespaceManager.AddNamespace("wne", "http://schemas.microsoft.com/office/word/2006/wordml");
			xmlNamespaceManager.AddNamespace("xp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties");
			xmlNamespaceManager.AddNamespace("ctp", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties");
			xmlNamespaceManager.AddNamespace("cp", PackagePropertiesPart.NAMESPACE_CP_URI);
			xmlNamespaceManager.AddNamespace("dc", PackagePropertiesPart.NAMESPACE_DC_URI);
			xmlNamespaceManager.AddNamespace("dcterms", PackagePropertiesPart.NAMESPACE_DCTERMS_URI);
			xmlNamespaceManager.AddNamespace("dcmitype", "http://purl.org/dc/dcmitype/");
			xmlNamespaceManager.AddNamespace("xsi", PackagePropertiesPart.NAMESPACE_XSI_URI);
			xmlNamespaceManager.AddNamespace("xsd", "http://www.w3.org/2001/XMLSchema");
			return xmlNamespaceManager;
		}

		// Token: 0x04000E4F RID: 3663
		private CT_PatternFill patternFillField;

		// Token: 0x04000E50 RID: 3664
		private CT_GradientFill gradientFillField;
	}
}
