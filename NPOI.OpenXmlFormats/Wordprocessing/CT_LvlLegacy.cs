using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000318 RID: 792
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_LvlLegacy
	{
		// Token: 0x0600217D RID: 8573 RVA: 0x000538BC File Offset: 0x00051ABC
		public static CT_LvlLegacy Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LvlLegacy ct_LvlLegacy = new CT_LvlLegacy();
			if (node.Attributes["w:legacy"] != null)
			{
				ct_LvlLegacy.legacy = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:legacy"].Value);
			}
			ct_LvlLegacy.legacySpace = XmlHelper.ReadULong(node.Attributes["w:legacySpace"]);
			ct_LvlLegacy.legacyIndent = XmlHelper.ReadString(node.Attributes["w:legacyIndent"]);
			return ct_LvlLegacy;
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x0005394C File Offset: 0x00051B4C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:legacy", this.legacy.ToString());
			XmlHelper.WriteAttribute(sw, "w:legacySpace", this.legacySpace);
			XmlHelper.WriteAttribute(sw, "w:legacyIndent", this.legacyIndent);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x000539C5 File Offset: 0x00051BC5
		// (set) Token: 0x06002180 RID: 8576 RVA: 0x000539CD File Offset: 0x00051BCD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff legacy
		{
			get
			{
				return this.legacyField;
			}
			set
			{
				this.legacyField = value;
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x000539D6 File Offset: 0x00051BD6
		// (set) Token: 0x06002182 RID: 8578 RVA: 0x000539DE File Offset: 0x00051BDE
		[XmlIgnore]
		public bool legacySpecified
		{
			get
			{
				return this.legacyFieldSpecified;
			}
			set
			{
				this.legacyFieldSpecified = value;
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x000539E7 File Offset: 0x00051BE7
		// (set) Token: 0x06002184 RID: 8580 RVA: 0x000539EF File Offset: 0x00051BEF
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong legacySpace
		{
			get
			{
				return this.legacySpaceField;
			}
			set
			{
				this.legacySpaceField = value;
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x000539F8 File Offset: 0x00051BF8
		// (set) Token: 0x06002186 RID: 8582 RVA: 0x00053A00 File Offset: 0x00051C00
		[XmlIgnore]
		public bool legacySpaceSpecified
		{
			get
			{
				return this.legacySpaceFieldSpecified;
			}
			set
			{
				this.legacySpaceFieldSpecified = value;
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x00053A09 File Offset: 0x00051C09
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x00053A11 File Offset: 0x00051C11
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string legacyIndent
		{
			get
			{
				return this.legacyIndentField;
			}
			set
			{
				this.legacyIndentField = value;
			}
		}

		// Token: 0x04001281 RID: 4737
		private ST_OnOff legacyField;

		// Token: 0x04001282 RID: 4738
		private bool legacyFieldSpecified;

		// Token: 0x04001283 RID: 4739
		private ulong legacySpaceField;

		// Token: 0x04001284 RID: 4740
		private bool legacySpaceFieldSpecified;

		// Token: 0x04001285 RID: 4741
		private string legacyIndentField;
	}
}
