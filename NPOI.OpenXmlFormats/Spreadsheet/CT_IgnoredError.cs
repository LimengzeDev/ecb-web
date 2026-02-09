using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000515 RID: 1301
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_IgnoredError
	{
		// Token: 0x060033A1 RID: 13217 RVA: 0x00081DA8 File Offset: 0x0007FFA8
		public CT_IgnoredError()
		{
			this.evalErrorField = false;
			this.twoDigitTextYearField = false;
			this.numberStoredAsTextField = false;
			this.formulaField = false;
			this.formulaRangeField = false;
			this.unlockedFormulaField = false;
			this.emptyCellReferenceField = false;
			this.listDataValidationField = false;
			this.calculatedColumnField = false;
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x00081DFC File Offset: 0x0007FFFC
		public static CT_IgnoredError Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_IgnoredError
			{
				evalError = XmlHelper.ReadBool(node.Attributes["evalError"]),
				twoDigitTextYear = XmlHelper.ReadBool(node.Attributes["twoDigitTextYear"]),
				numberStoredAsText = XmlHelper.ReadBool(node.Attributes["numberStoredAsText"]),
				formula = XmlHelper.ReadBool(node.Attributes["formula"]),
				formulaRange = XmlHelper.ReadBool(node.Attributes["formulaRange"]),
				unlockedFormula = XmlHelper.ReadBool(node.Attributes["unlockedFormula"]),
				emptyCellReference = XmlHelper.ReadBool(node.Attributes["emptyCellReference"]),
				listDataValidation = XmlHelper.ReadBool(node.Attributes["listDataValidation"]),
				calculatedColumn = XmlHelper.ReadBool(node.Attributes["calculatedColumn"]),
				sqref = XmlHelper.ReadString(node.Attributes["sqref"])
			};
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x00081F24 File Offset: 0x00080124
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "evalError", this.evalError);
			XmlHelper.WriteAttribute(sw, "twoDigitTextYear", this.twoDigitTextYear);
			XmlHelper.WriteAttribute(sw, "numberStoredAsText", this.numberStoredAsText);
			XmlHelper.WriteAttribute(sw, "formula", this.formula);
			XmlHelper.WriteAttribute(sw, "formulaRange", this.formulaRange);
			XmlHelper.WriteAttribute(sw, "unlockedFormula", this.unlockedFormula);
			XmlHelper.WriteAttribute(sw, "emptyCellReference", this.emptyCellReference);
			XmlHelper.WriteAttribute(sw, "listDataValidation", this.listDataValidation);
			XmlHelper.WriteAttribute(sw, "calculatedColumn", this.calculatedColumn);
			XmlHelper.WriteAttribute(sw, "sqref", this.sqref);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x060033A4 RID: 13220 RVA: 0x00082008 File Offset: 0x00080208
		// (set) Token: 0x060033A5 RID: 13221 RVA: 0x00082010 File Offset: 0x00080210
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

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x060033A6 RID: 13222 RVA: 0x00082019 File Offset: 0x00080219
		// (set) Token: 0x060033A7 RID: 13223 RVA: 0x00082021 File Offset: 0x00080221
		[DefaultValue(false)]
		[XmlAttribute]
		public bool evalError
		{
			get
			{
				return this.evalErrorField;
			}
			set
			{
				this.evalErrorField = value;
			}
		}

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x060033A8 RID: 13224 RVA: 0x0008202A File Offset: 0x0008022A
		// (set) Token: 0x060033A9 RID: 13225 RVA: 0x00082032 File Offset: 0x00080232
		[DefaultValue(false)]
		[XmlAttribute]
		public bool twoDigitTextYear
		{
			get
			{
				return this.twoDigitTextYearField;
			}
			set
			{
				this.twoDigitTextYearField = value;
			}
		}

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x060033AA RID: 13226 RVA: 0x0008203B File Offset: 0x0008023B
		// (set) Token: 0x060033AB RID: 13227 RVA: 0x00082043 File Offset: 0x00080243
		[XmlAttribute]
		[DefaultValue(false)]
		public bool numberStoredAsText
		{
			get
			{
				return this.numberStoredAsTextField;
			}
			set
			{
				this.numberStoredAsTextField = value;
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x060033AC RID: 13228 RVA: 0x0008204C File Offset: 0x0008024C
		// (set) Token: 0x060033AD RID: 13229 RVA: 0x00082054 File Offset: 0x00080254
		[DefaultValue(false)]
		[XmlAttribute]
		public bool formula
		{
			get
			{
				return this.formulaField;
			}
			set
			{
				this.formulaField = value;
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x0008205D File Offset: 0x0008025D
		// (set) Token: 0x060033AF RID: 13231 RVA: 0x00082065 File Offset: 0x00080265
		[XmlAttribute]
		[DefaultValue(false)]
		public bool formulaRange
		{
			get
			{
				return this.formulaRangeField;
			}
			set
			{
				this.formulaRangeField = value;
			}
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x060033B0 RID: 13232 RVA: 0x0008206E File Offset: 0x0008026E
		// (set) Token: 0x060033B1 RID: 13233 RVA: 0x00082076 File Offset: 0x00080276
		[XmlAttribute]
		[DefaultValue(false)]
		public bool unlockedFormula
		{
			get
			{
				return this.unlockedFormulaField;
			}
			set
			{
				this.unlockedFormulaField = value;
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x060033B2 RID: 13234 RVA: 0x0008207F File Offset: 0x0008027F
		// (set) Token: 0x060033B3 RID: 13235 RVA: 0x00082087 File Offset: 0x00080287
		[XmlAttribute]
		[DefaultValue(false)]
		public bool emptyCellReference
		{
			get
			{
				return this.emptyCellReferenceField;
			}
			set
			{
				this.emptyCellReferenceField = value;
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x00082090 File Offset: 0x00080290
		// (set) Token: 0x060033B5 RID: 13237 RVA: 0x00082098 File Offset: 0x00080298
		[DefaultValue(false)]
		[XmlAttribute]
		public bool listDataValidation
		{
			get
			{
				return this.listDataValidationField;
			}
			set
			{
				this.listDataValidationField = value;
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x060033B6 RID: 13238 RVA: 0x000820A1 File Offset: 0x000802A1
		// (set) Token: 0x060033B7 RID: 13239 RVA: 0x000820A9 File Offset: 0x000802A9
		[DefaultValue(false)]
		[XmlAttribute]
		public bool calculatedColumn
		{
			get
			{
				return this.calculatedColumnField;
			}
			set
			{
				this.calculatedColumnField = value;
			}
		}

		// Token: 0x04002107 RID: 8455
		private string sqrefField;

		// Token: 0x04002108 RID: 8456
		private bool evalErrorField;

		// Token: 0x04002109 RID: 8457
		private bool twoDigitTextYearField;

		// Token: 0x0400210A RID: 8458
		private bool numberStoredAsTextField;

		// Token: 0x0400210B RID: 8459
		private bool formulaField;

		// Token: 0x0400210C RID: 8460
		private bool formulaRangeField;

		// Token: 0x0400210D RID: 8461
		private bool unlockedFormulaField;

		// Token: 0x0400210E RID: 8462
		private bool emptyCellReferenceField;

		// Token: 0x0400210F RID: 8463
		private bool listDataValidationField;

		// Token: 0x04002110 RID: 8464
		private bool calculatedColumnField;
	}
}
