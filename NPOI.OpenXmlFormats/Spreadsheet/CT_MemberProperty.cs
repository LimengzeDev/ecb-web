using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000247 RID: 583
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_MemberProperty
	{
		// Token: 0x06001803 RID: 6147 RVA: 0x00039F08 File Offset: 0x00038108
		public static CT_MemberProperty Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MemberProperty ct_MemberProperty = new CT_MemberProperty();
			ct_MemberProperty.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["showCell"] != null)
			{
				ct_MemberProperty.showCell = XmlHelper.ReadBool(node.Attributes["showCell"]);
			}
			if (node.Attributes["showTip"] != null)
			{
				ct_MemberProperty.showTip = XmlHelper.ReadBool(node.Attributes["showTip"]);
			}
			if (node.Attributes["showAsCaption"] != null)
			{
				ct_MemberProperty.showAsCaption = XmlHelper.ReadBool(node.Attributes["showAsCaption"]);
			}
			if (node.Attributes["nameLen"] != null)
			{
				ct_MemberProperty.nameLen = XmlHelper.ReadUInt(node.Attributes["nameLen"]);
			}
			if (node.Attributes["pPos"] != null)
			{
				ct_MemberProperty.pPos = XmlHelper.ReadUInt(node.Attributes["pPos"]);
			}
			if (node.Attributes["pLen"] != null)
			{
				ct_MemberProperty.pLen = XmlHelper.ReadUInt(node.Attributes["pLen"]);
			}
			if (node.Attributes["level"] != null)
			{
				ct_MemberProperty.level = XmlHelper.ReadUInt(node.Attributes["level"]);
			}
			if (node.Attributes["field"] != null)
			{
				ct_MemberProperty.field = XmlHelper.ReadUInt(node.Attributes["field"]);
			}
			return ct_MemberProperty;
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x0003A0A4 File Offset: 0x000382A4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "showCell", this.showCell);
			XmlHelper.WriteAttribute(sw, "showTip", this.showTip);
			XmlHelper.WriteAttribute(sw, "showAsCaption", this.showAsCaption);
			XmlHelper.WriteAttribute(sw, "nameLen", this.nameLen);
			XmlHelper.WriteAttribute(sw, "pPos", this.pPos);
			XmlHelper.WriteAttribute(sw, "pLen", this.pLen);
			XmlHelper.WriteAttribute(sw, "level", this.level);
			XmlHelper.WriteAttribute(sw, "field", this.field);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x0003A177 File Offset: 0x00038377
		public CT_MemberProperty()
		{
			this.showCellField = false;
			this.showTipField = false;
			this.showAsCaptionField = false;
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0003A194 File Offset: 0x00038394
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0003A19C File Offset: 0x0003839C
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

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0003A1A5 File Offset: 0x000383A5
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0003A1AD File Offset: 0x000383AD
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showCell
		{
			get
			{
				return this.showCellField;
			}
			set
			{
				this.showCellField = value;
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0003A1B6 File Offset: 0x000383B6
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0003A1BE File Offset: 0x000383BE
		[DefaultValue(false)]
		[XmlAttribute]
		public bool showTip
		{
			get
			{
				return this.showTipField;
			}
			set
			{
				this.showTipField = value;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0003A1C7 File Offset: 0x000383C7
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x0003A1CF File Offset: 0x000383CF
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showAsCaption
		{
			get
			{
				return this.showAsCaptionField;
			}
			set
			{
				this.showAsCaptionField = value;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0003A1D8 File Offset: 0x000383D8
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x0003A1E0 File Offset: 0x000383E0
		[XmlAttribute]
		public uint nameLen
		{
			get
			{
				return this.nameLenField;
			}
			set
			{
				this.nameLenField = value;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x0003A1E9 File Offset: 0x000383E9
		// (set) Token: 0x06001811 RID: 6161 RVA: 0x0003A1F1 File Offset: 0x000383F1
		[XmlIgnore]
		public bool nameLenSpecified
		{
			get
			{
				return this.nameLenFieldSpecified;
			}
			set
			{
				this.nameLenFieldSpecified = value;
			}
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x0003A1FA File Offset: 0x000383FA
		// (set) Token: 0x06001813 RID: 6163 RVA: 0x0003A202 File Offset: 0x00038402
		[XmlAttribute]
		public uint pPos
		{
			get
			{
				return this.pPosField;
			}
			set
			{
				this.pPosField = value;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0003A20B File Offset: 0x0003840B
		// (set) Token: 0x06001815 RID: 6165 RVA: 0x0003A213 File Offset: 0x00038413
		[XmlIgnore]
		public bool pPosSpecified
		{
			get
			{
				return this.pPosFieldSpecified;
			}
			set
			{
				this.pPosFieldSpecified = value;
			}
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x0003A21C File Offset: 0x0003841C
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x0003A224 File Offset: 0x00038424
		[XmlAttribute]
		public uint pLen
		{
			get
			{
				return this.pLenField;
			}
			set
			{
				this.pLenField = value;
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001818 RID: 6168 RVA: 0x0003A22D File Offset: 0x0003842D
		// (set) Token: 0x06001819 RID: 6169 RVA: 0x0003A235 File Offset: 0x00038435
		[XmlIgnore]
		public bool pLenSpecified
		{
			get
			{
				return this.pLenFieldSpecified;
			}
			set
			{
				this.pLenFieldSpecified = value;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x0600181A RID: 6170 RVA: 0x0003A23E File Offset: 0x0003843E
		// (set) Token: 0x0600181B RID: 6171 RVA: 0x0003A246 File Offset: 0x00038446
		[XmlAttribute]
		public uint level
		{
			get
			{
				return this.levelField;
			}
			set
			{
				this.levelField = value;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x0600181C RID: 6172 RVA: 0x0003A24F File Offset: 0x0003844F
		// (set) Token: 0x0600181D RID: 6173 RVA: 0x0003A257 File Offset: 0x00038457
		[XmlIgnore]
		public bool levelSpecified
		{
			get
			{
				return this.levelFieldSpecified;
			}
			set
			{
				this.levelFieldSpecified = value;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x0003A260 File Offset: 0x00038460
		// (set) Token: 0x0600181F RID: 6175 RVA: 0x0003A268 File Offset: 0x00038468
		[XmlAttribute]
		public uint field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x04000CD8 RID: 3288
		private string nameField;

		// Token: 0x04000CD9 RID: 3289
		private bool showCellField;

		// Token: 0x04000CDA RID: 3290
		private bool showTipField;

		// Token: 0x04000CDB RID: 3291
		private bool showAsCaptionField;

		// Token: 0x04000CDC RID: 3292
		private uint nameLenField;

		// Token: 0x04000CDD RID: 3293
		private bool nameLenFieldSpecified;

		// Token: 0x04000CDE RID: 3294
		private uint pPosField;

		// Token: 0x04000CDF RID: 3295
		private bool pPosFieldSpecified;

		// Token: 0x04000CE0 RID: 3296
		private uint pLenField;

		// Token: 0x04000CE1 RID: 3297
		private bool pLenFieldSpecified;

		// Token: 0x04000CE2 RID: 3298
		private uint levelField;

		// Token: 0x04000CE3 RID: 3299
		private bool levelFieldSpecified;

		// Token: 0x04000CE4 RID: 3300
		private uint fieldField;
	}
}
