using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200050C RID: 1292
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataValidations
	{
		// Token: 0x06003357 RID: 13143 RVA: 0x000811F4 File Offset: 0x0007F3F4
		public CT_DataValidations()
		{
			this.disablePromptsField = false;
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x00081204 File Offset: 0x0007F404
		public static CT_DataValidations Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataValidations ct_DataValidations = new CT_DataValidations();
			ct_DataValidations.disablePrompts = XmlHelper.ReadBool(node.Attributes["disablePrompts"]);
			ct_DataValidations.xWindow = XmlHelper.ReadUInt(node.Attributes["xWindow"]);
			ct_DataValidations.yWindow = XmlHelper.ReadUInt(node.Attributes["yWindow"]);
			ct_DataValidations.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_DataValidations.dataValidation = new List<CT_DataValidation>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dataValidation")
				{
					ct_DataValidations.dataValidation.Add(CT_DataValidation.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DataValidations;
		}

		// Token: 0x06003359 RID: 13145 RVA: 0x00081300 File Offset: 0x0007F500
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "disablePrompts", this.disablePrompts);
			XmlHelper.WriteAttribute(sw, "xWindow", this.xWindow);
			XmlHelper.WriteAttribute(sw, "yWindow", this.yWindow);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.dataValidation != null)
			{
				foreach (CT_DataValidation ct_DataValidation in this.dataValidation)
				{
					ct_DataValidation.Write(sw, "dataValidation");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x0600335A RID: 13146 RVA: 0x000813D4 File Offset: 0x0007F5D4
		// (set) Token: 0x0600335B RID: 13147 RVA: 0x000813DC File Offset: 0x0007F5DC
		[XmlElement("dataValidation", Order = 0)]
		public List<CT_DataValidation> dataValidation
		{
			get
			{
				return this.dataValidationField;
			}
			set
			{
				this.dataValidationField = value;
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x000813E5 File Offset: 0x0007F5E5
		// (set) Token: 0x0600335D RID: 13149 RVA: 0x000813ED File Offset: 0x0007F5ED
		[DefaultValue(false)]
		[XmlAttribute]
		public bool disablePrompts
		{
			get
			{
				return this.disablePromptsField;
			}
			set
			{
				this.disablePromptsField = value;
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x0600335E RID: 13150 RVA: 0x000813F6 File Offset: 0x0007F5F6
		// (set) Token: 0x0600335F RID: 13151 RVA: 0x000813FE File Offset: 0x0007F5FE
		[XmlAttribute]
		public uint xWindow
		{
			get
			{
				return this.xWindowField;
			}
			set
			{
				this.xWindowField = value;
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06003360 RID: 13152 RVA: 0x00081407 File Offset: 0x0007F607
		// (set) Token: 0x06003361 RID: 13153 RVA: 0x0008140F File Offset: 0x0007F60F
		[XmlIgnore]
		public bool xWindowSpecified
		{
			get
			{
				return this.xWindowFieldSpecified;
			}
			set
			{
				this.xWindowFieldSpecified = value;
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06003362 RID: 13154 RVA: 0x00081418 File Offset: 0x0007F618
		// (set) Token: 0x06003363 RID: 13155 RVA: 0x00081420 File Offset: 0x0007F620
		[XmlAttribute]
		public uint yWindow
		{
			get
			{
				return this.yWindowField;
			}
			set
			{
				this.yWindowField = value;
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06003364 RID: 13156 RVA: 0x00081429 File Offset: 0x0007F629
		// (set) Token: 0x06003365 RID: 13157 RVA: 0x00081431 File Offset: 0x0007F631
		[XmlIgnore]
		public bool yWindowSpecified
		{
			get
			{
				return this.yWindowFieldSpecified;
			}
			set
			{
				this.yWindowFieldSpecified = value;
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06003366 RID: 13158 RVA: 0x0008143A File Offset: 0x0007F63A
		// (set) Token: 0x06003367 RID: 13159 RVA: 0x00081442 File Offset: 0x0007F642
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x06003368 RID: 13160 RVA: 0x0008144B File Offset: 0x0007F64B
		// (set) Token: 0x06003369 RID: 13161 RVA: 0x00081453 File Offset: 0x0007F653
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x0600336A RID: 13162 RVA: 0x0008145C File Offset: 0x0007F65C
		public int sizeOfDataValidationArray()
		{
			return (int)this.countField;
		}

		// Token: 0x0600336B RID: 13163 RVA: 0x00081464 File Offset: 0x0007F664
		public CT_DataValidation AddNewDataValidation()
		{
			if (this.dataValidationField == null)
			{
				this.dataValidationField = new List<CT_DataValidation>();
			}
			CT_DataValidation ct_DataValidation = new CT_DataValidation();
			this.dataValidationField.Add(ct_DataValidation);
			this.countField += 1U;
			return ct_DataValidation;
		}

		// Token: 0x040020C9 RID: 8393
		private List<CT_DataValidation> dataValidationField;

		// Token: 0x040020CA RID: 8394
		private bool disablePromptsField;

		// Token: 0x040020CB RID: 8395
		private uint xWindowField;

		// Token: 0x040020CC RID: 8396
		private bool xWindowFieldSpecified;

		// Token: 0x040020CD RID: 8397
		private uint yWindowField;

		// Token: 0x040020CE RID: 8398
		private bool yWindowFieldSpecified;

		// Token: 0x040020CF RID: 8399
		private uint countField;

		// Token: 0x040020D0 RID: 8400
		private bool countFieldSpecified;
	}
}
