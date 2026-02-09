using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F2 RID: 1266
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Scenario
	{
		// Token: 0x060031F3 RID: 12787 RVA: 0x0007DABE File Offset: 0x0007BCBE
		public CT_Scenario()
		{
			this.lockedField = false;
			this.hiddenField = false;
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060031F4 RID: 12788 RVA: 0x0007DAD4 File Offset: 0x0007BCD4
		// (set) Token: 0x060031F5 RID: 12789 RVA: 0x0007DADC File Offset: 0x0007BCDC
		public List<CT_InputCells> inputCells
		{
			get
			{
				return this.inputCellsField;
			}
			set
			{
				this.inputCellsField = value;
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060031F6 RID: 12790 RVA: 0x0007DAE5 File Offset: 0x0007BCE5
		// (set) Token: 0x060031F7 RID: 12791 RVA: 0x0007DAED File Offset: 0x0007BCED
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

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x060031F8 RID: 12792 RVA: 0x0007DAF6 File Offset: 0x0007BCF6
		// (set) Token: 0x060031F9 RID: 12793 RVA: 0x0007DAFE File Offset: 0x0007BCFE
		[DefaultValue(false)]
		public bool locked
		{
			get
			{
				return this.lockedField;
			}
			set
			{
				this.lockedField = value;
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x0007DB07 File Offset: 0x0007BD07
		// (set) Token: 0x060031FB RID: 12795 RVA: 0x0007DB0F File Offset: 0x0007BD0F
		[DefaultValue(false)]
		public bool hidden
		{
			get
			{
				return this.hiddenField;
			}
			set
			{
				this.hiddenField = value;
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x0007DB18 File Offset: 0x0007BD18
		// (set) Token: 0x060031FD RID: 12797 RVA: 0x0007DB20 File Offset: 0x0007BD20
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060031FE RID: 12798 RVA: 0x0007DB29 File Offset: 0x0007BD29
		// (set) Token: 0x060031FF RID: 12799 RVA: 0x0007DB31 File Offset: 0x0007BD31
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x0007DB3A File Offset: 0x0007BD3A
		// (set) Token: 0x06003201 RID: 12801 RVA: 0x0007DB42 File Offset: 0x0007BD42
		public string user
		{
			get
			{
				return this.userField;
			}
			set
			{
				this.userField = value;
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x0007DB4B File Offset: 0x0007BD4B
		// (set) Token: 0x06003203 RID: 12803 RVA: 0x0007DB53 File Offset: 0x0007BD53
		public string comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x0007DB5C File Offset: 0x0007BD5C
		public static CT_Scenario Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Scenario ct_Scenario = new CT_Scenario();
			ct_Scenario.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_Scenario.locked = XmlHelper.ReadBool(node.Attributes["locked"]);
			ct_Scenario.hidden = XmlHelper.ReadBool(node.Attributes["hidden"]);
			ct_Scenario.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			ct_Scenario.user = XmlHelper.ReadString(node.Attributes["user"]);
			ct_Scenario.comment = XmlHelper.ReadString(node.Attributes["comment"]);
			ct_Scenario.inputCells = new List<CT_InputCells>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "inputCells")
				{
					ct_Scenario.inputCells.Add(CT_InputCells.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Scenario;
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x0007DC8C File Offset: 0x0007BE8C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "locked", this.locked);
			XmlHelper.WriteAttribute(sw, "hidden", this.hidden);
			XmlHelper.WriteAttribute(sw, "count", this.count);
			XmlHelper.WriteAttribute(sw, "user", this.user);
			XmlHelper.WriteAttribute(sw, "comment", this.comment);
			if (this.inputCells != null)
			{
				sw.Write(">");
				foreach (CT_InputCells ct_InputCells in this.inputCells)
				{
					ct_InputCells.Write(sw, "inputCells");
				}
				sw.Write(string.Format("</{0}>", nodeName));
				return;
			}
			sw.Write("/>");
		}

		// Token: 0x04001FF5 RID: 8181
		private List<CT_InputCells> inputCellsField;

		// Token: 0x04001FF6 RID: 8182
		private string nameField;

		// Token: 0x04001FF7 RID: 8183
		private bool lockedField;

		// Token: 0x04001FF8 RID: 8184
		private bool hiddenField;

		// Token: 0x04001FF9 RID: 8185
		private uint countField;

		// Token: 0x04001FFA RID: 8186
		private bool countFieldSpecified;

		// Token: 0x04001FFB RID: 8187
		private string userField;

		// Token: 0x04001FFC RID: 8188
		private string commentField;
	}
}
