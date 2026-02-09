using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023B RID: 571
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Format
	{
		// Token: 0x06001796 RID: 6038 RVA: 0x00038AD0 File Offset: 0x00036CD0
		public static CT_Format Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Format ct_Format = new CT_Format();
			if (node.Attributes["action"] != null)
			{
				ct_Format.action = (ST_FormatAction)Enum.Parse(typeof(ST_FormatAction), node.Attributes["action"].Value);
			}
			if (node.Attributes["dxfId"] != null)
			{
				ct_Format.dxfId = XmlHelper.ReadUInt(node.Attributes["dxfId"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_Format.pivotArea = CT_PivotArea.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Format.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Format;
		}

		// Token: 0x06001797 RID: 6039 RVA: 0x00038BDC File Offset: 0x00036DDC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "action", this.action.ToString());
			XmlHelper.WriteAttribute(sw, "dxfId", this.dxfId);
			sw.Write(">");
			if (this.pivotArea != null)
			{
				this.pivotArea.Write(sw, "pivotArea");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x00038C74 File Offset: 0x00036E74
		public CT_Format()
		{
			this.extLstField = new CT_ExtensionList();
			this.pivotAreaField = new CT_PivotArea();
			this.actionField = ST_FormatAction.formatting;
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x00038C99 File Offset: 0x00036E99
		// (set) Token: 0x0600179A RID: 6042 RVA: 0x00038CA1 File Offset: 0x00036EA1
		[XmlElement(Order = 0)]
		public CT_PivotArea pivotArea
		{
			get
			{
				return this.pivotAreaField;
			}
			set
			{
				this.pivotAreaField = value;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x00038CAA File Offset: 0x00036EAA
		// (set) Token: 0x0600179C RID: 6044 RVA: 0x00038CB2 File Offset: 0x00036EB2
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

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00038CBB File Offset: 0x00036EBB
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x00038CC3 File Offset: 0x00036EC3
		[DefaultValue(ST_FormatAction.formatting)]
		[XmlAttribute]
		public ST_FormatAction action
		{
			get
			{
				return this.actionField;
			}
			set
			{
				this.actionField = value;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x00038CCC File Offset: 0x00036ECC
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x00038CD4 File Offset: 0x00036ED4
		[XmlAttribute]
		public uint dxfId
		{
			get
			{
				return this.dxfIdField;
			}
			set
			{
				this.dxfIdField = value;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00038CDD File Offset: 0x00036EDD
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x00038CE5 File Offset: 0x00036EE5
		[XmlIgnore]
		public bool dxfIdSpecified
		{
			get
			{
				return this.dxfIdFieldSpecified;
			}
			set
			{
				this.dxfIdFieldSpecified = value;
			}
		}

		// Token: 0x04000CA1 RID: 3233
		private CT_PivotArea pivotAreaField;

		// Token: 0x04000CA2 RID: 3234
		private CT_ExtensionList extLstField;

		// Token: 0x04000CA3 RID: 3235
		private ST_FormatAction actionField;

		// Token: 0x04000CA4 RID: 3236
		private uint dxfIdField;

		// Token: 0x04000CA5 RID: 3237
		private bool dxfIdFieldSpecified;
	}
}
