using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000519 RID: 1305
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_OleObject
	{
		// Token: 0x060033D1 RID: 13265 RVA: 0x00082510 File Offset: 0x00080710
		public CT_OleObject()
		{
			this.dvAspectField = ST_DvAspect.DVASPECT_CONTENT;
			this.autoLoadField = false;
		}

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x00082526 File Offset: 0x00080726
		// (set) Token: 0x060033D3 RID: 13267 RVA: 0x0008252E File Offset: 0x0008072E
		public string progId
		{
			get
			{
				return this.progIdField;
			}
			set
			{
				this.progIdField = value;
			}
		}

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x00082537 File Offset: 0x00080737
		// (set) Token: 0x060033D5 RID: 13269 RVA: 0x0008253F File Offset: 0x0008073F
		[DefaultValue(ST_DvAspect.DVASPECT_CONTENT)]
		public ST_DvAspect dvAspect
		{
			get
			{
				return this.dvAspectField;
			}
			set
			{
				this.dvAspectField = value;
			}
		}

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x00082548 File Offset: 0x00080748
		// (set) Token: 0x060033D7 RID: 13271 RVA: 0x00082550 File Offset: 0x00080750
		public string link
		{
			get
			{
				return this.linkField;
			}
			set
			{
				this.linkField = value;
			}
		}

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x00082559 File Offset: 0x00080759
		// (set) Token: 0x060033D9 RID: 13273 RVA: 0x00082561 File Offset: 0x00080761
		public ST_OleUpdate oleUpdate
		{
			get
			{
				return this.oleUpdateField;
			}
			set
			{
				this.oleUpdateField = value;
			}
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x060033DA RID: 13274 RVA: 0x0008256A File Offset: 0x0008076A
		// (set) Token: 0x060033DB RID: 13275 RVA: 0x00082572 File Offset: 0x00080772
		[XmlIgnore]
		public bool oleUpdateSpecified
		{
			get
			{
				return this.oleUpdateFieldSpecified;
			}
			set
			{
				this.oleUpdateFieldSpecified = value;
			}
		}

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x060033DC RID: 13276 RVA: 0x0008257B File Offset: 0x0008077B
		// (set) Token: 0x060033DD RID: 13277 RVA: 0x00082583 File Offset: 0x00080783
		[DefaultValue(false)]
		public bool autoLoad
		{
			get
			{
				return this.autoLoadField;
			}
			set
			{
				this.autoLoadField = value;
			}
		}

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x060033DE RID: 13278 RVA: 0x0008258C File Offset: 0x0008078C
		// (set) Token: 0x060033DF RID: 13279 RVA: 0x00082594 File Offset: 0x00080794
		public uint shapeId
		{
			get
			{
				return this.shapeIdField;
			}
			set
			{
				this.shapeIdField = value;
			}
		}

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x060033E0 RID: 13280 RVA: 0x0008259D File Offset: 0x0008079D
		// (set) Token: 0x060033E1 RID: 13281 RVA: 0x000825A5 File Offset: 0x000807A5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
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

		// Token: 0x060033E2 RID: 13282 RVA: 0x000825B0 File Offset: 0x000807B0
		public static CT_OleObject Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OleObject ct_OleObject = new CT_OleObject();
			ct_OleObject.progId = XmlHelper.ReadString(node.Attributes["progId"]);
			if (node.Attributes["dvAspect"] != null)
			{
				ct_OleObject.dvAspect = (ST_DvAspect)Enum.Parse(typeof(ST_DvAspect), node.Attributes["dvAspect"].Value);
			}
			ct_OleObject.link = XmlHelper.ReadString(node.Attributes["link"]);
			if (node.Attributes["oleUpdate"] != null)
			{
				ct_OleObject.oleUpdate = (ST_OleUpdate)Enum.Parse(typeof(ST_OleUpdate), node.Attributes["oleUpdate"].Value);
			}
			ct_OleObject.autoLoad = XmlHelper.ReadBool(node.Attributes["autoLoad"]);
			ct_OleObject.shapeId = XmlHelper.ReadUInt(node.Attributes["shapeId"]);
			ct_OleObject.id = XmlHelper.ReadString(node.Attributes["id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships"]);
			return ct_OleObject;
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x000826D8 File Offset: 0x000808D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "progId", this.progId);
			XmlHelper.WriteAttribute(sw, "dvAspect", this.dvAspect.ToString());
			XmlHelper.WriteAttribute(sw, "link", this.link);
			XmlHelper.WriteAttribute(sw, "oleUpdate", this.oleUpdate.ToString());
			XmlHelper.WriteAttribute(sw, "autoLoad", this.autoLoad);
			XmlHelper.WriteAttribute(sw, "shapeId", this.shapeId);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002119 RID: 8473
		private string progIdField;

		// Token: 0x0400211A RID: 8474
		private ST_DvAspect dvAspectField;

		// Token: 0x0400211B RID: 8475
		private string linkField;

		// Token: 0x0400211C RID: 8476
		private ST_OleUpdate oleUpdateField;

		// Token: 0x0400211D RID: 8477
		private bool oleUpdateFieldSpecified;

		// Token: 0x0400211E RID: 8478
		private bool autoLoadField;

		// Token: 0x0400211F RID: 8479
		private uint shapeIdField;

		// Token: 0x04002120 RID: 8480
		private string idField;
	}
}
