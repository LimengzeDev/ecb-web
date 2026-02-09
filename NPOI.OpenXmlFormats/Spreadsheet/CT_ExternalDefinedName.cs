using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057F RID: 1407
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalDefinedName
	{
		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x060037D1 RID: 14289 RVA: 0x0008763A File Offset: 0x0008583A
		// (set) Token: 0x060037D2 RID: 14290 RVA: 0x00087642 File Offset: 0x00085842
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x060037D3 RID: 14291 RVA: 0x0008764B File Offset: 0x0008584B
		// (set) Token: 0x060037D4 RID: 14292 RVA: 0x00087653 File Offset: 0x00085853
		[XmlAttribute]
		public string refersTo
		{
			get
			{
				return this.refersToField;
			}
			set
			{
				this.refersToField = value;
			}
		}

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x060037D5 RID: 14293 RVA: 0x0008765C File Offset: 0x0008585C
		// (set) Token: 0x060037D6 RID: 14294 RVA: 0x00087664 File Offset: 0x00085864
		[XmlAttribute]
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdFieldSpecified = true;
				this.sheetIdField = value;
			}
		}

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x060037D7 RID: 14295 RVA: 0x00087674 File Offset: 0x00085874
		// (set) Token: 0x060037D8 RID: 14296 RVA: 0x0008767C File Offset: 0x0008587C
		[XmlIgnore]
		public bool sheetIdSpecified
		{
			get
			{
				return this.sheetIdFieldSpecified;
			}
			set
			{
				this.sheetIdFieldSpecified = value;
			}
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x00087685 File Offset: 0x00085885
		public bool IsSetSheetId()
		{
			return this.sheetIdFieldSpecified && this.sheetIdField != 0U;
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x000876A0 File Offset: 0x000858A0
		internal static CT_ExternalDefinedName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalDefinedName ct_ExternalDefinedName = new CT_ExternalDefinedName();
			ct_ExternalDefinedName.nameField = XmlHelper.ReadString(node.Attributes["name"]);
			ct_ExternalDefinedName.refersToField = XmlHelper.ReadString(node.Attributes["refersTo"]);
			ct_ExternalDefinedName.sheetIdFieldSpecified = (node.Attributes["sheetId"] != null);
			if (ct_ExternalDefinedName.sheetIdFieldSpecified)
			{
				ct_ExternalDefinedName.sheetIdField = XmlHelper.ReadUInt(node.Attributes["sheetId"]);
			}
			return ct_ExternalDefinedName;
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x0008772C File Offset: 0x0008592C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.nameField);
			XmlHelper.WriteAttribute(sw, "refersTo", this.refersToField);
			if (this.sheetIdFieldSpecified)
			{
				XmlHelper.WriteAttribute(sw, "sheetId", this.sheetIdField);
			}
			sw.Write("/>");
		}

		// Token: 0x0400235D RID: 9053
		private string nameField;

		// Token: 0x0400235E RID: 9054
		private string refersToField;

		// Token: 0x0400235F RID: 9055
		private uint sheetIdField;

		// Token: 0x04002360 RID: 9056
		private bool sheetIdFieldSpecified;
	}
}
