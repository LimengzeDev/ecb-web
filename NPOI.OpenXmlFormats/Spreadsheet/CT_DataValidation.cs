using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200050D RID: 1293
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_DataValidation
	{
		// Token: 0x0600336C RID: 13164 RVA: 0x000814A8 File Offset: 0x0007F6A8
		public static CT_DataValidation Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DataValidation ct_DataValidation = new CT_DataValidation();
			if (node.Attributes["type"] != null)
			{
				ct_DataValidation.type = (ST_DataValidationType)Enum.Parse(typeof(ST_DataValidationType), node.Attributes["type"].Value);
			}
			if (node.Attributes["errorStyle"] != null)
			{
				ct_DataValidation.errorStyle = (ST_DataValidationErrorStyle)Enum.Parse(typeof(ST_DataValidationErrorStyle), node.Attributes["errorStyle"].Value);
			}
			if (node.Attributes["imeMode"] != null)
			{
				ct_DataValidation.imeMode = (ST_DataValidationImeMode)Enum.Parse(typeof(ST_DataValidationImeMode), node.Attributes["imeMode"].Value);
			}
			if (node.Attributes["operator"] != null)
			{
				ct_DataValidation.@operator = (ST_DataValidationOperator)Enum.Parse(typeof(ST_DataValidationOperator), node.Attributes["operator"].Value);
			}
			ct_DataValidation.allowBlank = XmlHelper.ReadBool(node.Attributes["allowBlank"]);
			ct_DataValidation.showDropDown = XmlHelper.ReadBool(node.Attributes["showDropDown"]);
			ct_DataValidation.showInputMessage = XmlHelper.ReadBool(node.Attributes["showInputMessage"]);
			ct_DataValidation.showErrorMessage = XmlHelper.ReadBool(node.Attributes["showErrorMessage"]);
			ct_DataValidation.errorTitle = XmlHelper.ReadString(node.Attributes["errorTitle"]);
			ct_DataValidation.error = XmlHelper.ReadString(node.Attributes["error"]);
			ct_DataValidation.promptTitle = XmlHelper.ReadString(node.Attributes["promptTitle"]);
			ct_DataValidation.prompt = XmlHelper.ReadString(node.Attributes["prompt"]);
			ct_DataValidation.sqref = XmlHelper.ReadString(node.Attributes["sqref"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "formula1")
				{
					ct_DataValidation.formula1 = xmlNode.InnerText;
				}
				else if (xmlNode.LocalName == "formula2")
				{
					ct_DataValidation.formula2 = xmlNode.InnerText;
				}
			}
			return ct_DataValidation;
		}

		// Token: 0x0600336D RID: 13165 RVA: 0x0008173C File Offset: 0x0007F93C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "errorStyle", this.errorStyle.ToString());
			XmlHelper.WriteAttribute(sw, "imeMode", this.imeMode.ToString());
			XmlHelper.WriteAttribute(sw, "operator", this.@operator.ToString());
			XmlHelper.WriteAttribute(sw, "allowBlank", this.allowBlank);
			XmlHelper.WriteAttribute(sw, "showDropDown", this.showDropDown);
			XmlHelper.WriteAttribute(sw, "showInputMessage", this.showInputMessage);
			XmlHelper.WriteAttribute(sw, "showErrorMessage", this.showErrorMessage);
			XmlHelper.WriteAttribute(sw, "errorTitle", this.errorTitle);
			XmlHelper.WriteAttribute(sw, "error", this.error);
			XmlHelper.WriteAttribute(sw, "promptTitle", this.promptTitle);
			XmlHelper.WriteAttribute(sw, "prompt", this.prompt);
			XmlHelper.WriteAttribute(sw, "sqref", this.sqref);
			sw.Write(">");
			if (this.formula1 != null)
			{
				sw.Write(string.Format("<formula1><![CDATA[{0}]]></formula1>", this.formula1));
			}
			if (this.formula2 != null)
			{
				sw.Write(string.Format("<formula2><![CDATA[{0}]]></formula2>", this.formula2));
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600336E RID: 13166 RVA: 0x000818B7 File Offset: 0x0007FAB7
		public CT_DataValidation()
		{
			this.typeField = ST_DataValidationType.none;
			this.errorStyleField = ST_DataValidationErrorStyle.stop;
			this.imeModeField = ST_DataValidationImeMode.noControl;
			this.operatorField = ST_DataValidationOperator.between;
			this.allowBlankField = false;
			this.showDropDownField = false;
			this.showInputMessageField = false;
			this.showErrorMessageField = false;
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x000818F8 File Offset: 0x0007FAF8
		public void Set(CT_DataValidation obj)
		{
			this.formula1Field = obj.formula1Field;
			this.formula2Field = obj.formula2Field;
			this.typeField = obj.typeField;
			this.errorStyleField = obj.errorStyleField;
			this.imeModeField = obj.imeModeField;
			this.operatorField = obj.operatorField;
			this.allowBlankField = obj.allowBlankField;
			this.showDropDownField = obj.showDropDownField;
			this.showInputMessageField = obj.showInputMessageField;
			this.showErrorMessageField = obj.showErrorMessageField;
			this.errorTitleField = obj.errorTitleField;
			this.errorField = obj.errorField;
			this.promptTitleField = obj.promptTitleField;
			this.promptField = obj.promptField;
			this.sqrefField = obj.sqrefField;
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x06003370 RID: 13168 RVA: 0x000819B9 File Offset: 0x0007FBB9
		// (set) Token: 0x06003371 RID: 13169 RVA: 0x000819C1 File Offset: 0x0007FBC1
		[XmlElement(Order = 0)]
		public string formula1
		{
			get
			{
				return this.formula1Field;
			}
			set
			{
				this.formula1Field = value;
			}
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06003372 RID: 13170 RVA: 0x000819CA File Offset: 0x0007FBCA
		// (set) Token: 0x06003373 RID: 13171 RVA: 0x000819D2 File Offset: 0x0007FBD2
		[XmlElement(Order = 1)]
		public string formula2
		{
			get
			{
				return this.formula2Field;
			}
			set
			{
				this.formula2Field = value;
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06003374 RID: 13172 RVA: 0x000819DB File Offset: 0x0007FBDB
		// (set) Token: 0x06003375 RID: 13173 RVA: 0x000819E3 File Offset: 0x0007FBE3
		[XmlAttribute]
		[DefaultValue(ST_DataValidationType.none)]
		public ST_DataValidationType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06003376 RID: 13174 RVA: 0x000819EC File Offset: 0x0007FBEC
		// (set) Token: 0x06003377 RID: 13175 RVA: 0x000819F4 File Offset: 0x0007FBF4
		[DefaultValue(ST_DataValidationErrorStyle.stop)]
		[XmlAttribute]
		public ST_DataValidationErrorStyle errorStyle
		{
			get
			{
				return this.errorStyleField;
			}
			set
			{
				this.errorStyleField = value;
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06003378 RID: 13176 RVA: 0x000819FD File Offset: 0x0007FBFD
		// (set) Token: 0x06003379 RID: 13177 RVA: 0x00081A05 File Offset: 0x0007FC05
		[DefaultValue(ST_DataValidationImeMode.noControl)]
		[XmlAttribute]
		public ST_DataValidationImeMode imeMode
		{
			get
			{
				return this.imeModeField;
			}
			set
			{
				this.imeModeField = value;
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x0600337A RID: 13178 RVA: 0x00081A0E File Offset: 0x0007FC0E
		// (set) Token: 0x0600337B RID: 13179 RVA: 0x00081A16 File Offset: 0x0007FC16
		[XmlAttribute]
		[DefaultValue(ST_DataValidationOperator.between)]
		public ST_DataValidationOperator @operator
		{
			get
			{
				return this.operatorField;
			}
			set
			{
				this.operatorField = value;
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x0600337C RID: 13180 RVA: 0x00081A1F File Offset: 0x0007FC1F
		// (set) Token: 0x0600337D RID: 13181 RVA: 0x00081A27 File Offset: 0x0007FC27
		[XmlAttribute]
		[DefaultValue(false)]
		public bool allowBlank
		{
			get
			{
				return this.allowBlankField;
			}
			set
			{
				this.allowBlankField = value;
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x0600337E RID: 13182 RVA: 0x00081A30 File Offset: 0x0007FC30
		// (set) Token: 0x0600337F RID: 13183 RVA: 0x00081A38 File Offset: 0x0007FC38
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showDropDown
		{
			get
			{
				return this.showDropDownField;
			}
			set
			{
				this.showDropDownField = value;
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06003380 RID: 13184 RVA: 0x00081A41 File Offset: 0x0007FC41
		// (set) Token: 0x06003381 RID: 13185 RVA: 0x00081A49 File Offset: 0x0007FC49
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showInputMessage
		{
			get
			{
				return this.showInputMessageField;
			}
			set
			{
				this.showInputMessageField = value;
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06003382 RID: 13186 RVA: 0x00081A52 File Offset: 0x0007FC52
		// (set) Token: 0x06003383 RID: 13187 RVA: 0x00081A5A File Offset: 0x0007FC5A
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showErrorMessage
		{
			get
			{
				return this.showErrorMessageField;
			}
			set
			{
				this.showErrorMessageField = value;
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06003384 RID: 13188 RVA: 0x00081A63 File Offset: 0x0007FC63
		// (set) Token: 0x06003385 RID: 13189 RVA: 0x00081A6B File Offset: 0x0007FC6B
		[XmlAttribute]
		public string errorTitle
		{
			get
			{
				return this.errorTitleField;
			}
			set
			{
				this.errorTitleField = value;
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06003386 RID: 13190 RVA: 0x00081A74 File Offset: 0x0007FC74
		// (set) Token: 0x06003387 RID: 13191 RVA: 0x00081A7C File Offset: 0x0007FC7C
		[XmlAttribute]
		public string error
		{
			get
			{
				return this.errorField;
			}
			set
			{
				this.errorField = value;
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06003388 RID: 13192 RVA: 0x00081A85 File Offset: 0x0007FC85
		// (set) Token: 0x06003389 RID: 13193 RVA: 0x00081A8D File Offset: 0x0007FC8D
		[XmlAttribute]
		public string promptTitle
		{
			get
			{
				return this.promptTitleField;
			}
			set
			{
				this.promptTitleField = value;
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x0600338A RID: 13194 RVA: 0x00081A96 File Offset: 0x0007FC96
		// (set) Token: 0x0600338B RID: 13195 RVA: 0x00081A9E File Offset: 0x0007FC9E
		[XmlAttribute]
		public string prompt
		{
			get
			{
				return this.promptField;
			}
			set
			{
				this.promptField = value;
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x0600338C RID: 13196 RVA: 0x00081AA7 File Offset: 0x0007FCA7
		// (set) Token: 0x0600338D RID: 13197 RVA: 0x00081AAF File Offset: 0x0007FCAF
		[XmlAttribute]
		public string sqref
		{
			get
			{
				return this.sqrefField;
			}
			set
			{
				this.sqrefField = value;
			}
		}

		// Token: 0x040020D1 RID: 8401
		private string formula1Field;

		// Token: 0x040020D2 RID: 8402
		private string formula2Field;

		// Token: 0x040020D3 RID: 8403
		private ST_DataValidationType typeField;

		// Token: 0x040020D4 RID: 8404
		private ST_DataValidationErrorStyle errorStyleField;

		// Token: 0x040020D5 RID: 8405
		private ST_DataValidationImeMode imeModeField;

		// Token: 0x040020D6 RID: 8406
		private ST_DataValidationOperator operatorField;

		// Token: 0x040020D7 RID: 8407
		private bool allowBlankField;

		// Token: 0x040020D8 RID: 8408
		private bool showDropDownField;

		// Token: 0x040020D9 RID: 8409
		private bool showInputMessageField;

		// Token: 0x040020DA RID: 8410
		private bool showErrorMessageField;

		// Token: 0x040020DB RID: 8411
		private string errorTitleField;

		// Token: 0x040020DC RID: 8412
		private string errorField;

		// Token: 0x040020DD RID: 8413
		private string promptTitleField;

		// Token: 0x040020DE RID: 8414
		private string promptField;

		// Token: 0x040020DF RID: 8415
		private string sqrefField;
	}
}
