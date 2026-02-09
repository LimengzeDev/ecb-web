using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000256 RID: 598
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TableFormula
	{
		// Token: 0x06001927 RID: 6439 RVA: 0x0003C6E0 File Offset: 0x0003A8E0
		public CT_TableFormula()
		{
			this.arrayField = false;
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001928 RID: 6440 RVA: 0x0003C6EF File Offset: 0x0003A8EF
		// (set) Token: 0x06001929 RID: 6441 RVA: 0x0003C6F7 File Offset: 0x0003A8F7
		[XmlAttribute]
		[DefaultValue(false)]
		public bool array
		{
			get
			{
				return this.arrayField;
			}
			set
			{
				this.arrayField = value;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0003C700 File Offset: 0x0003A900
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x0003C708 File Offset: 0x0003A908
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x0003C714 File Offset: 0x0003A914
		public static CT_TableFormula Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableFormula ct_TableFormula = new CT_TableFormula();
			if (node.Attributes["array"] != null)
			{
				ct_TableFormula.array = XmlHelper.ReadBool(node.Attributes["array"]);
			}
			ct_TableFormula.Value = node.InnerText;
			return ct_TableFormula;
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0003C768 File Offset: 0x0003A968
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "array", this.array);
			sw.Write(">");
			sw.Write(XmlHelper.EncodeXml(this.valueField));
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04000D95 RID: 3477
		private bool arrayField;

		// Token: 0x04000D96 RID: 3478
		private string valueField;
	}
}
