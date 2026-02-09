using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200024C RID: 588
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotFilter
	{
		// Token: 0x06001852 RID: 6226 RVA: 0x0003A918 File Offset: 0x00038B18
		public static CT_PivotFilter Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotFilter ct_PivotFilter = new CT_PivotFilter();
			if (node.Attributes["fld"] != null)
			{
				ct_PivotFilter.fld = XmlHelper.ReadUInt(node.Attributes["fld"]);
			}
			if (node.Attributes["mpFld"] != null)
			{
				ct_PivotFilter.mpFld = XmlHelper.ReadUInt(node.Attributes["mpFld"]);
			}
			if (node.Attributes["type"] != null)
			{
				ct_PivotFilter.type = (ST_PivotFilterType)Enum.Parse(typeof(ST_PivotFilterType), node.Attributes["type"].Value);
			}
			if (node.Attributes["evalOrder"] != null)
			{
				ct_PivotFilter.evalOrder = XmlHelper.ReadInt(node.Attributes["evalOrder"]);
			}
			if (node.Attributes["id"] != null)
			{
				ct_PivotFilter.id = XmlHelper.ReadUInt(node.Attributes["id"]);
			}
			if (node.Attributes["iMeasureHier"] != null)
			{
				ct_PivotFilter.iMeasureHier = XmlHelper.ReadUInt(node.Attributes["iMeasureHier"]);
			}
			if (node.Attributes["iMeasureFld"] != null)
			{
				ct_PivotFilter.iMeasureFld = XmlHelper.ReadUInt(node.Attributes["iMeasureFld"]);
			}
			ct_PivotFilter.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_PivotFilter.description = XmlHelper.ReadString(node.Attributes["description"]);
			ct_PivotFilter.stringValue1 = XmlHelper.ReadString(node.Attributes["stringValue1"]);
			ct_PivotFilter.stringValue2 = XmlHelper.ReadString(node.Attributes["stringValue2"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "autoFilter")
				{
					ct_PivotFilter.autoFilter = CT_AutoFilter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotFilter.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PivotFilter;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0003AB74 File Offset: 0x00038D74
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fld", this.fld);
			XmlHelper.WriteAttribute(sw, "mpFld", this.mpFld);
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "evalOrder", this.evalOrder);
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "iMeasureHier", this.iMeasureHier);
			XmlHelper.WriteAttribute(sw, "iMeasureFld", this.iMeasureFld);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "description", this.description);
			XmlHelper.WriteAttribute(sw, "stringValue1", this.stringValue1);
			XmlHelper.WriteAttribute(sw, "stringValue2", this.stringValue2);
			sw.Write(">");
			if (this.autoFilter != null)
			{
				this.autoFilter.Write(sw, "autoFilter");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x0003ACA5 File Offset: 0x00038EA5
		public CT_PivotFilter()
		{
			this.extLstField = new CT_ExtensionList();
			this.autoFilterField = new CT_AutoFilter();
			this.evalOrderField = 0;
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001855 RID: 6229 RVA: 0x0003ACCA File Offset: 0x00038ECA
		// (set) Token: 0x06001856 RID: 6230 RVA: 0x0003ACD2 File Offset: 0x00038ED2
		[XmlElement(Order = 0)]
		public CT_AutoFilter autoFilter
		{
			get
			{
				return this.autoFilterField;
			}
			set
			{
				this.autoFilterField = value;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001857 RID: 6231 RVA: 0x0003ACDB File Offset: 0x00038EDB
		// (set) Token: 0x06001858 RID: 6232 RVA: 0x0003ACE3 File Offset: 0x00038EE3
		[XmlElement(Order = 1)]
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

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x0003ACEC File Offset: 0x00038EEC
		// (set) Token: 0x0600185A RID: 6234 RVA: 0x0003ACF4 File Offset: 0x00038EF4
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

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x0003ACFD File Offset: 0x00038EFD
		// (set) Token: 0x0600185C RID: 6236 RVA: 0x0003AD05 File Offset: 0x00038F05
		[XmlAttribute]
		public uint mpFld
		{
			get
			{
				return this.mpFldField;
			}
			set
			{
				this.mpFldField = value;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x0600185D RID: 6237 RVA: 0x0003AD0E File Offset: 0x00038F0E
		// (set) Token: 0x0600185E RID: 6238 RVA: 0x0003AD16 File Offset: 0x00038F16
		[XmlIgnore]
		public bool mpFldSpecified
		{
			get
			{
				return this.mpFldFieldSpecified;
			}
			set
			{
				this.mpFldFieldSpecified = value;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x0003AD1F File Offset: 0x00038F1F
		// (set) Token: 0x06001860 RID: 6240 RVA: 0x0003AD27 File Offset: 0x00038F27
		[XmlAttribute]
		public ST_PivotFilterType type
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

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001861 RID: 6241 RVA: 0x0003AD30 File Offset: 0x00038F30
		// (set) Token: 0x06001862 RID: 6242 RVA: 0x0003AD38 File Offset: 0x00038F38
		[DefaultValue(0)]
		[XmlAttribute]
		public int evalOrder
		{
			get
			{
				return this.evalOrderField;
			}
			set
			{
				this.evalOrderField = value;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001863 RID: 6243 RVA: 0x0003AD41 File Offset: 0x00038F41
		// (set) Token: 0x06001864 RID: 6244 RVA: 0x0003AD49 File Offset: 0x00038F49
		[XmlAttribute]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0003AD52 File Offset: 0x00038F52
		// (set) Token: 0x06001866 RID: 6246 RVA: 0x0003AD5A File Offset: 0x00038F5A
		[XmlAttribute]
		public uint iMeasureHier
		{
			get
			{
				return this.iMeasureHierField;
			}
			set
			{
				this.iMeasureHierField = value;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x0003AD63 File Offset: 0x00038F63
		// (set) Token: 0x06001868 RID: 6248 RVA: 0x0003AD6B File Offset: 0x00038F6B
		[XmlIgnore]
		public bool iMeasureHierSpecified
		{
			get
			{
				return this.iMeasureHierFieldSpecified;
			}
			set
			{
				this.iMeasureHierFieldSpecified = value;
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001869 RID: 6249 RVA: 0x0003AD74 File Offset: 0x00038F74
		// (set) Token: 0x0600186A RID: 6250 RVA: 0x0003AD7C File Offset: 0x00038F7C
		[XmlAttribute]
		public uint iMeasureFld
		{
			get
			{
				return this.iMeasureFldField;
			}
			set
			{
				this.iMeasureFldField = value;
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x0600186B RID: 6251 RVA: 0x0003AD85 File Offset: 0x00038F85
		// (set) Token: 0x0600186C RID: 6252 RVA: 0x0003AD8D File Offset: 0x00038F8D
		[XmlIgnore]
		public bool iMeasureFldSpecified
		{
			get
			{
				return this.iMeasureFldFieldSpecified;
			}
			set
			{
				this.iMeasureFldFieldSpecified = value;
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x0600186D RID: 6253 RVA: 0x0003AD96 File Offset: 0x00038F96
		// (set) Token: 0x0600186E RID: 6254 RVA: 0x0003AD9E File Offset: 0x00038F9E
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

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x0600186F RID: 6255 RVA: 0x0003ADA7 File Offset: 0x00038FA7
		// (set) Token: 0x06001870 RID: 6256 RVA: 0x0003ADAF File Offset: 0x00038FAF
		[XmlAttribute]
		public string description
		{
			get
			{
				return this.descriptionField;
			}
			set
			{
				this.descriptionField = value;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001871 RID: 6257 RVA: 0x0003ADB8 File Offset: 0x00038FB8
		// (set) Token: 0x06001872 RID: 6258 RVA: 0x0003ADC0 File Offset: 0x00038FC0
		[XmlAttribute]
		public string stringValue1
		{
			get
			{
				return this.stringValue1Field;
			}
			set
			{
				this.stringValue1Field = value;
			}
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x0003ADC9 File Offset: 0x00038FC9
		// (set) Token: 0x06001874 RID: 6260 RVA: 0x0003ADD1 File Offset: 0x00038FD1
		[XmlAttribute]
		public string stringValue2
		{
			get
			{
				return this.stringValue2Field;
			}
			set
			{
				this.stringValue2Field = value;
			}
		}

		// Token: 0x04000CF8 RID: 3320
		private CT_AutoFilter autoFilterField;

		// Token: 0x04000CF9 RID: 3321
		private CT_ExtensionList extLstField;

		// Token: 0x04000CFA RID: 3322
		private uint fldField;

		// Token: 0x04000CFB RID: 3323
		private uint mpFldField;

		// Token: 0x04000CFC RID: 3324
		private bool mpFldFieldSpecified;

		// Token: 0x04000CFD RID: 3325
		private ST_PivotFilterType typeField;

		// Token: 0x04000CFE RID: 3326
		private int evalOrderField;

		// Token: 0x04000CFF RID: 3327
		private uint idField;

		// Token: 0x04000D00 RID: 3328
		private uint iMeasureHierField;

		// Token: 0x04000D01 RID: 3329
		private bool iMeasureHierFieldSpecified;

		// Token: 0x04000D02 RID: 3330
		private uint iMeasureFldField;

		// Token: 0x04000D03 RID: 3331
		private bool iMeasureFldFieldSpecified;

		// Token: 0x04000D04 RID: 3332
		private string nameField;

		// Token: 0x04000D05 RID: 3333
		private string descriptionField;

		// Token: 0x04000D06 RID: 3334
		private string stringValue1Field;

		// Token: 0x04000D07 RID: 3335
		private string stringValue2Field;
	}
}
