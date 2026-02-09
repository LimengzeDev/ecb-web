using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000598 RID: 1432
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_FileRecoveryPr
	{
		// Token: 0x06003877 RID: 14455 RVA: 0x00088C58 File Offset: 0x00086E58
		public static CT_FileRecoveryPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FileRecoveryPr
			{
				autoRecover = XmlHelper.ReadBool(node.Attributes["autoRecover"]),
				crashSave = XmlHelper.ReadBool(node.Attributes["crashSave"]),
				dataExtractLoad = XmlHelper.ReadBool(node.Attributes["dataExtractLoad"]),
				repairLoad = XmlHelper.ReadBool(node.Attributes["repairLoad"])
			};
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x00088CE0 File Offset: 0x00086EE0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "autoRecover", this.autoRecover);
			XmlHelper.WriteAttribute(sw, "crashSave", this.crashSave);
			XmlHelper.WriteAttribute(sw, "dataExtractLoad", this.dataExtractLoad);
			XmlHelper.WriteAttribute(sw, "repairLoad", this.repairLoad);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x00088D5E File Offset: 0x00086F5E
		public CT_FileRecoveryPr()
		{
			this.autoRecoverField = true;
			this.crashSaveField = false;
			this.dataExtractLoadField = false;
			this.repairLoadField = false;
		}

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x0600387A RID: 14458 RVA: 0x00088D82 File Offset: 0x00086F82
		// (set) Token: 0x0600387B RID: 14459 RVA: 0x00088D8A File Offset: 0x00086F8A
		[DefaultValue(true)]
		public bool autoRecover
		{
			get
			{
				return this.autoRecoverField;
			}
			set
			{
				this.autoRecoverField = value;
			}
		}

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x0600387C RID: 14460 RVA: 0x00088D93 File Offset: 0x00086F93
		// (set) Token: 0x0600387D RID: 14461 RVA: 0x00088D9B File Offset: 0x00086F9B
		[DefaultValue(false)]
		public bool crashSave
		{
			get
			{
				return this.crashSaveField;
			}
			set
			{
				this.crashSaveField = value;
			}
		}

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x00088DA4 File Offset: 0x00086FA4
		// (set) Token: 0x0600387F RID: 14463 RVA: 0x00088DAC File Offset: 0x00086FAC
		[DefaultValue(false)]
		public bool dataExtractLoad
		{
			get
			{
				return this.dataExtractLoadField;
			}
			set
			{
				this.dataExtractLoadField = value;
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06003880 RID: 14464 RVA: 0x00088DB5 File Offset: 0x00086FB5
		// (set) Token: 0x06003881 RID: 14465 RVA: 0x00088DBD File Offset: 0x00086FBD
		[DefaultValue(false)]
		public bool repairLoad
		{
			get
			{
				return this.repairLoadField;
			}
			set
			{
				this.repairLoadField = value;
			}
		}

		// Token: 0x0400239D RID: 9117
		private bool autoRecoverField;

		// Token: 0x0400239E RID: 9118
		private bool crashSaveField;

		// Token: 0x0400239F RID: 9119
		private bool dataExtractLoadField;

		// Token: 0x040023A0 RID: 9120
		private bool repairLoadField;
	}
}
