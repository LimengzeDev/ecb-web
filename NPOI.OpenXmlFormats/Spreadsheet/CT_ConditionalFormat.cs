using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200023E RID: 574
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_ConditionalFormat
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x00038E88 File Offset: 0x00037088
		public static CT_ConditionalFormat Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConditionalFormat ct_ConditionalFormat = new CT_ConditionalFormat();
			if (node.Attributes["scope"] != null)
			{
				ct_ConditionalFormat.scope = (ST_Scope)Enum.Parse(typeof(ST_Scope), node.Attributes["scope"].Value);
			}
			if (node.Attributes["type"] != null)
			{
				ct_ConditionalFormat.type = (ST_Type)Enum.Parse(typeof(ST_Type), node.Attributes["type"].Value);
			}
			if (node.Attributes["priority"] != null)
			{
				ct_ConditionalFormat.priority = XmlHelper.ReadUInt(node.Attributes["priority"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotAreas")
				{
					ct_ConditionalFormat.pivotAreas = CT_PivotAreas.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ConditionalFormat.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ConditionalFormat;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00038FD8 File Offset: 0x000371D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "scope", this.scope.ToString());
			XmlHelper.WriteAttribute(sw, "type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "priority", this.priority);
			sw.Write(">");
			if (this.pivotAreas != null)
			{
				this.pivotAreas.Write(sw, "pivotAreas");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0003908B File Offset: 0x0003728B
		public CT_ConditionalFormat()
		{
			this.extLstField = new CT_ExtensionList();
			this.pivotAreasField = new CT_PivotAreas();
			this.scopeField = ST_Scope.selection;
			this.typeField = ST_Type.none;
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x000390B7 File Offset: 0x000372B7
		// (set) Token: 0x060017AE RID: 6062 RVA: 0x000390BF File Offset: 0x000372BF
		[XmlElement(Order = 0)]
		public CT_PivotAreas pivotAreas
		{
			get
			{
				return this.pivotAreasField;
			}
			set
			{
				this.pivotAreasField = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x000390C8 File Offset: 0x000372C8
		// (set) Token: 0x060017B0 RID: 6064 RVA: 0x000390D0 File Offset: 0x000372D0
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

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x000390D9 File Offset: 0x000372D9
		// (set) Token: 0x060017B2 RID: 6066 RVA: 0x000390E1 File Offset: 0x000372E1
		[DefaultValue(ST_Scope.selection)]
		[XmlAttribute]
		public ST_Scope scope
		{
			get
			{
				return this.scopeField;
			}
			set
			{
				this.scopeField = value;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060017B3 RID: 6067 RVA: 0x000390EA File Offset: 0x000372EA
		// (set) Token: 0x060017B4 RID: 6068 RVA: 0x000390F2 File Offset: 0x000372F2
		[DefaultValue(ST_Type.none)]
		[XmlAttribute]
		public ST_Type type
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

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000390FB File Offset: 0x000372FB
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x00039103 File Offset: 0x00037303
		[XmlAttribute]
		public uint priority
		{
			get
			{
				return this.priorityField;
			}
			set
			{
				this.priorityField = value;
			}
		}

		// Token: 0x04000CAD RID: 3245
		private CT_PivotAreas pivotAreasField;

		// Token: 0x04000CAE RID: 3246
		private CT_ExtensionList extLstField;

		// Token: 0x04000CAF RID: 3247
		private ST_Scope scopeField;

		// Token: 0x04000CB0 RID: 3248
		private ST_Type typeField;

		// Token: 0x04000CB1 RID: 3249
		private uint priorityField;
	}
}
