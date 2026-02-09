using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000238 RID: 568
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_DataField
	{
		// Token: 0x0600177A RID: 6010 RVA: 0x000385BC File Offset: 0x000367BC
		public static CT_DataField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataField ct_DataField = new CT_DataField();
			ct_DataField.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["fld"] != null)
			{
				ct_DataField.fld = XmlHelper.ReadUInt(node.Attributes["fld"]);
			}
			if (node.Attributes["subtotal"] != null)
			{
				ct_DataField.subtotal = (ST_DataConsolidateFunction)Enum.Parse(typeof(ST_DataConsolidateFunction), node.Attributes["subtotal"].Value);
			}
			if (node.Attributes["showDataAs"] != null)
			{
				ct_DataField.showDataAs = (ST_ShowDataAs)Enum.Parse(typeof(ST_ShowDataAs), node.Attributes["showDataAs"].Value);
			}
			if (node.Attributes["baseField"] != null)
			{
				ct_DataField.baseField = XmlHelper.ReadInt(node.Attributes["baseField"]);
			}
			if (node.Attributes["baseItem"] != null)
			{
				ct_DataField.baseItem = XmlHelper.ReadUInt(node.Attributes["baseItem"]);
			}
			if (node.Attributes["numFmtId"] != null)
			{
				ct_DataField.numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_DataField.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DataField;
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x0003878C File Offset: 0x0003698C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "fld", this.fld);
			XmlHelper.WriteAttribute(sw, "subtotal", this.subtotal.ToString());
			XmlHelper.WriteAttribute(sw, "showDataAs", this.showDataAs.ToString());
			XmlHelper.WriteAttribute(sw, "baseField", this.baseField);
			XmlHelper.WriteAttribute(sw, "baseItem", this.baseItem);
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x0003886A File Offset: 0x00036A6A
		public CT_DataField()
		{
			this.extLstField = new CT_ExtensionList();
			this.subtotalField = ST_DataConsolidateFunction.sum;
			this.showDataAsField = ST_ShowDataAs.normal;
			this.baseFieldField = -1;
			this.baseItemField = 1048832U;
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x0003889D File Offset: 0x00036A9D
		// (set) Token: 0x0600177E RID: 6014 RVA: 0x000388A5 File Offset: 0x00036AA5
		[XmlElement(Order = 0)]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600177F RID: 6015 RVA: 0x000388AE File Offset: 0x00036AAE
		// (set) Token: 0x06001780 RID: 6016 RVA: 0x000388B6 File Offset: 0x00036AB6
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

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001781 RID: 6017 RVA: 0x000388BF File Offset: 0x00036ABF
		// (set) Token: 0x06001782 RID: 6018 RVA: 0x000388C7 File Offset: 0x00036AC7
		[XmlAttribute]
		public uint fld
		{
			get
			{
				return this.fldField;
			}
			set
			{
				this.fldField = value;
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001783 RID: 6019 RVA: 0x000388D0 File Offset: 0x00036AD0
		// (set) Token: 0x06001784 RID: 6020 RVA: 0x000388D8 File Offset: 0x00036AD8
		[XmlAttribute]
		[DefaultValue(ST_DataConsolidateFunction.sum)]
		public ST_DataConsolidateFunction subtotal
		{
			get
			{
				return this.subtotalField;
			}
			set
			{
				this.subtotalField = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001785 RID: 6021 RVA: 0x000388E1 File Offset: 0x00036AE1
		// (set) Token: 0x06001786 RID: 6022 RVA: 0x000388E9 File Offset: 0x00036AE9
		[DefaultValue(ST_ShowDataAs.normal)]
		[XmlAttribute]
		public ST_ShowDataAs showDataAs
		{
			get
			{
				return this.showDataAsField;
			}
			set
			{
				this.showDataAsField = value;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001787 RID: 6023 RVA: 0x000388F2 File Offset: 0x00036AF2
		// (set) Token: 0x06001788 RID: 6024 RVA: 0x000388FA File Offset: 0x00036AFA
		[XmlAttribute]
		[DefaultValue(-1)]
		public int baseField
		{
			get
			{
				return this.baseFieldField;
			}
			set
			{
				this.baseFieldField = value;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001789 RID: 6025 RVA: 0x00038903 File Offset: 0x00036B03
		// (set) Token: 0x0600178A RID: 6026 RVA: 0x0003890B File Offset: 0x00036B0B
		[DefaultValue(typeof(uint), "1048832")]
		[XmlAttribute]
		public uint baseItem
		{
			get
			{
				return this.baseItemField;
			}
			set
			{
				this.baseItemField = value;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x0600178B RID: 6027 RVA: 0x00038914 File Offset: 0x00036B14
		// (set) Token: 0x0600178C RID: 6028 RVA: 0x0003891C File Offset: 0x00036B1C
		[XmlAttribute]
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600178D RID: 6029 RVA: 0x00038925 File Offset: 0x00036B25
		// (set) Token: 0x0600178E RID: 6030 RVA: 0x0003892D File Offset: 0x00036B2D
		[XmlIgnore]
		public bool numFmtIdSpecified
		{
			get
			{
				return this.numFmtIdFieldSpecified;
			}
			set
			{
				this.numFmtIdFieldSpecified = value;
			}
		}

		// Token: 0x04000C8C RID: 3212
		private CT_ExtensionList extLstField;

		// Token: 0x04000C8D RID: 3213
		private string nameField;

		// Token: 0x04000C8E RID: 3214
		private uint fldField;

		// Token: 0x04000C8F RID: 3215
		private ST_DataConsolidateFunction subtotalField;

		// Token: 0x04000C90 RID: 3216
		private ST_ShowDataAs showDataAsField;

		// Token: 0x04000C91 RID: 3217
		private int baseFieldField;

		// Token: 0x04000C92 RID: 3218
		private uint baseItemField;

		// Token: 0x04000C93 RID: 3219
		private uint numFmtIdField;

		// Token: 0x04000C94 RID: 3220
		private bool numFmtIdFieldSpecified;
	}
}
