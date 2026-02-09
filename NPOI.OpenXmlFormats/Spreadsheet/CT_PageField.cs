using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000236 RID: 566
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_PageField
	{
		// Token: 0x0600175C RID: 5980 RVA: 0x00038158 File Offset: 0x00036358
		public static CT_PageField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PageField ct_PageField = new CT_PageField();
			if (node.Attributes["fld"] != null)
			{
				ct_PageField.fld = XmlHelper.ReadInt(node.Attributes["fld"]);
			}
			if (node.Attributes["item"] != null)
			{
				ct_PageField.item = XmlHelper.ReadUInt(node.Attributes["item"]);
			}
			if (node.Attributes["hier"] != null)
			{
				ct_PageField.hier = XmlHelper.ReadInt(node.Attributes["hier"]);
			}
			ct_PageField.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_PageField.cap = XmlHelper.ReadString(node.Attributes["cap"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_PageField.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PageField;
		}

		// Token: 0x0600175D RID: 5981 RVA: 0x00038294 File Offset: 0x00036494
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "fld", this.fld);
			XmlHelper.WriteAttribute(sw, "item", this.item);
			XmlHelper.WriteAttribute(sw, "hier", this.hier);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "cap", this.cap);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x0003833C File Offset: 0x0003653C
		public CT_PageField()
		{
			this.extLstField = new CT_ExtensionList();
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x0003834F File Offset: 0x0003654F
		// (set) Token: 0x06001760 RID: 5984 RVA: 0x00038357 File Offset: 0x00036557
		[XmlElement(Order = 0)]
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

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06001761 RID: 5985 RVA: 0x00038360 File Offset: 0x00036560
		// (set) Token: 0x06001762 RID: 5986 RVA: 0x00038368 File Offset: 0x00036568
		[XmlAttribute]
		public int fld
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

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001763 RID: 5987 RVA: 0x00038371 File Offset: 0x00036571
		// (set) Token: 0x06001764 RID: 5988 RVA: 0x00038379 File Offset: 0x00036579
		[XmlAttribute]
		public uint item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x00038382 File Offset: 0x00036582
		// (set) Token: 0x06001766 RID: 5990 RVA: 0x0003838A File Offset: 0x0003658A
		[XmlIgnore]
		public bool itemSpecified
		{
			get
			{
				return this.itemFieldSpecified;
			}
			set
			{
				this.itemFieldSpecified = value;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001767 RID: 5991 RVA: 0x00038393 File Offset: 0x00036593
		// (set) Token: 0x06001768 RID: 5992 RVA: 0x0003839B File Offset: 0x0003659B
		[XmlAttribute]
		public int hier
		{
			get
			{
				return this.hierField;
			}
			set
			{
				this.hierField = value;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x000383A4 File Offset: 0x000365A4
		// (set) Token: 0x0600176A RID: 5994 RVA: 0x000383AC File Offset: 0x000365AC
		[XmlIgnore]
		public bool hierSpecified
		{
			get
			{
				return this.hierFieldSpecified;
			}
			set
			{
				this.hierFieldSpecified = value;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600176B RID: 5995 RVA: 0x000383B5 File Offset: 0x000365B5
		// (set) Token: 0x0600176C RID: 5996 RVA: 0x000383BD File Offset: 0x000365BD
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

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600176D RID: 5997 RVA: 0x000383C6 File Offset: 0x000365C6
		// (set) Token: 0x0600176E RID: 5998 RVA: 0x000383CE File Offset: 0x000365CE
		[XmlAttribute]
		public string cap
		{
			get
			{
				return this.capField;
			}
			set
			{
				this.capField = value;
			}
		}

		// Token: 0x04000C81 RID: 3201
		private CT_ExtensionList extLstField;

		// Token: 0x04000C82 RID: 3202
		private int fldField;

		// Token: 0x04000C83 RID: 3203
		private uint itemField;

		// Token: 0x04000C84 RID: 3204
		private bool itemFieldSpecified;

		// Token: 0x04000C85 RID: 3205
		private int hierField;

		// Token: 0x04000C86 RID: 3206
		private bool hierFieldSpecified;

		// Token: 0x04000C87 RID: 3207
		private string nameField;

		// Token: 0x04000C88 RID: 3208
		private string capField;
	}
}
