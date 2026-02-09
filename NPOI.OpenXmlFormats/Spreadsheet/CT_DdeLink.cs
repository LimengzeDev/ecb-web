using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000578 RID: 1400
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DdeLink
	{
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060037A1 RID: 14241 RVA: 0x000872B7 File Offset: 0x000854B7
		// (set) Token: 0x060037A2 RID: 14242 RVA: 0x000872BF File Offset: 0x000854BF
		[XmlArrayItem("ddeItem")]
		[XmlArray("ddeItems")]
		public List<CT_DdeItem> ddeItems
		{
			get
			{
				return this.ddeItemsField;
			}
			set
			{
				this.ddeItemsField = value;
			}
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060037A3 RID: 14243 RVA: 0x000872C8 File Offset: 0x000854C8
		// (set) Token: 0x060037A4 RID: 14244 RVA: 0x000872D0 File Offset: 0x000854D0
		[XmlAttribute]
		public string ddeService
		{
			get
			{
				return this.ddeServiceField;
			}
			set
			{
				this.ddeServiceField = value;
			}
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060037A5 RID: 14245 RVA: 0x000872D9 File Offset: 0x000854D9
		// (set) Token: 0x060037A6 RID: 14246 RVA: 0x000872E1 File Offset: 0x000854E1
		[XmlAttribute]
		public string ddeTopic
		{
			get
			{
				return this.ddeTopicField;
			}
			set
			{
				this.ddeTopicField = value;
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000872EA File Offset: 0x000854EA
		internal static CT_DdeLink Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000872F1 File Offset: 0x000854F1
		internal void Write(StreamWriter sw, string p)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002345 RID: 9029
		private List<CT_DdeItem> ddeItemsField;

		// Token: 0x04002346 RID: 9030
		private string ddeServiceField;

		// Token: 0x04002347 RID: 9031
		private string ddeTopicField;
	}
}
