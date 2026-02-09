using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019D RID: 413
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_BreakBinSub
	{
		// Token: 0x06000FEF RID: 4079 RVA: 0x00022E04 File Offset: 0x00021004
		public static CT_BreakBinSub Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BreakBinSub ct_BreakBinSub = new CT_BreakBinSub();
			if (node.Attributes["m:val"] != null)
			{
				if (node.Attributes["m:val"].Value == "--")
				{
					ct_BreakBinSub.val = ST_BreakBinSub.Item;
				}
				else if (node.Attributes["m:val"].Value == "-+")
				{
					ct_BreakBinSub.val = ST_BreakBinSub.Item1;
				}
				else if (node.Attributes["m:val"].Value == "+-")
				{
					ct_BreakBinSub.val = ST_BreakBinSub.Item2;
				}
			}
			return ct_BreakBinSub;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00022EAB File Offset: 0x000210AB
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", XmlHelper.GetEnumValue(this.val));
			sw.Write("/>");
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x00022EE4 File Offset: 0x000210E4
		// (set) Token: 0x06000FF2 RID: 4082 RVA: 0x00022EEC File Offset: 0x000210EC
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_BreakBinSub val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00022EF5 File Offset: 0x000210F5
		// (set) Token: 0x06000FF4 RID: 4084 RVA: 0x00022EFD File Offset: 0x000210FD
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x040008D3 RID: 2259
		private ST_BreakBinSub valField;

		// Token: 0x040008D4 RID: 2260
		private bool valFieldSpecified;
	}
}
