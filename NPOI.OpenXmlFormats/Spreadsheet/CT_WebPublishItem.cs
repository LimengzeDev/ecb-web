using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200051E RID: 1310
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPublishItem
	{
		// Token: 0x060033F6 RID: 13302 RVA: 0x00082A53 File Offset: 0x00080C53
		public CT_WebPublishItem()
		{
			this.autoRepublishField = false;
		}

		// Token: 0x060033F7 RID: 13303 RVA: 0x00082A64 File Offset: 0x00080C64
		public static CT_WebPublishItem Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WebPublishItem ct_WebPublishItem = new CT_WebPublishItem();
			if (node.Attributes["id"] != null)
			{
				ct_WebPublishItem.id = XmlHelper.ReadUInt(node.Attributes["id"]);
			}
			ct_WebPublishItem.divId = XmlHelper.ReadString(node.Attributes["divId"]);
			if (node.Attributes["sourceType"] != null)
			{
				ct_WebPublishItem.sourceType = (ST_WebSourceType)Enum.Parse(typeof(ST_WebSourceType), node.Attributes["sourceType"].Value);
			}
			ct_WebPublishItem.sourceRef = XmlHelper.ReadString(node.Attributes["sourceRef"]);
			ct_WebPublishItem.sourceObject = XmlHelper.ReadString(node.Attributes["sourceObject"]);
			ct_WebPublishItem.destinationFile = XmlHelper.ReadString(node.Attributes["destinationFile"]);
			ct_WebPublishItem.title = XmlHelper.ReadString(node.Attributes["title"]);
			if (node.Attributes["autoRepublish"] != null)
			{
				ct_WebPublishItem.autoRepublish = XmlHelper.ReadBool(node.Attributes["autoRepublish"]);
			}
			return ct_WebPublishItem;
		}

		// Token: 0x060033F8 RID: 13304 RVA: 0x00082BA0 File Offset: 0x00080DA0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "divId", this.divId);
			XmlHelper.WriteAttribute(sw, "sourceType", this.sourceType.ToString());
			XmlHelper.WriteAttribute(sw, "sourceRef", this.sourceRef);
			XmlHelper.WriteAttribute(sw, "sourceObject", this.sourceObject);
			XmlHelper.WriteAttribute(sw, "destinationFile", this.destinationFile);
			XmlHelper.WriteAttribute(sw, "title", this.title);
			if (this.autoRepublish)
			{
				XmlHelper.WriteAttribute(sw, "autoRepublish", this.autoRepublish);
			}
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x060033F9 RID: 13305 RVA: 0x00082C74 File Offset: 0x00080E74
		// (set) Token: 0x060033FA RID: 13306 RVA: 0x00082C7C File Offset: 0x00080E7C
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

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x060033FB RID: 13307 RVA: 0x00082C85 File Offset: 0x00080E85
		// (set) Token: 0x060033FC RID: 13308 RVA: 0x00082C8D File Offset: 0x00080E8D
		public string divId
		{
			get
			{
				return this.divIdField;
			}
			set
			{
				this.divIdField = value;
			}
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x060033FD RID: 13309 RVA: 0x00082C96 File Offset: 0x00080E96
		// (set) Token: 0x060033FE RID: 13310 RVA: 0x00082C9E File Offset: 0x00080E9E
		public ST_WebSourceType sourceType
		{
			get
			{
				return this.sourceTypeField;
			}
			set
			{
				this.sourceTypeField = value;
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x060033FF RID: 13311 RVA: 0x00082CA7 File Offset: 0x00080EA7
		// (set) Token: 0x06003400 RID: 13312 RVA: 0x00082CAF File Offset: 0x00080EAF
		public string sourceRef
		{
			get
			{
				return this.sourceRefField;
			}
			set
			{
				this.sourceRefField = value;
			}
		}

		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06003401 RID: 13313 RVA: 0x00082CB8 File Offset: 0x00080EB8
		// (set) Token: 0x06003402 RID: 13314 RVA: 0x00082CC0 File Offset: 0x00080EC0
		public string sourceObject
		{
			get
			{
				return this.sourceObjectField;
			}
			set
			{
				this.sourceObjectField = value;
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06003403 RID: 13315 RVA: 0x00082CC9 File Offset: 0x00080EC9
		// (set) Token: 0x06003404 RID: 13316 RVA: 0x00082CD1 File Offset: 0x00080ED1
		public string destinationFile
		{
			get
			{
				return this.destinationFileField;
			}
			set
			{
				this.destinationFileField = value;
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x00082CDA File Offset: 0x00080EDA
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x00082CE2 File Offset: 0x00080EE2
		public string title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x00082CEB File Offset: 0x00080EEB
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x00082CF3 File Offset: 0x00080EF3
		[DefaultValue(false)]
		public bool autoRepublish
		{
			get
			{
				return this.autoRepublishField;
			}
			set
			{
				this.autoRepublishField = value;
			}
		}

		// Token: 0x0400212D RID: 8493
		private uint idField;

		// Token: 0x0400212E RID: 8494
		private string divIdField;

		// Token: 0x0400212F RID: 8495
		private ST_WebSourceType sourceTypeField;

		// Token: 0x04002130 RID: 8496
		private string sourceRefField;

		// Token: 0x04002131 RID: 8497
		private string sourceObjectField;

		// Token: 0x04002132 RID: 8498
		private string destinationFileField;

		// Token: 0x04002133 RID: 8499
		private string titleField;

		// Token: 0x04002134 RID: 8500
		private bool autoRepublishField;
	}
}
