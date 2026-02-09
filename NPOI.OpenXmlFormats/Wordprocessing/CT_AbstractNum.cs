using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000311 RID: 785
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_AbstractNum
	{
		// Token: 0x0600212F RID: 8495 RVA: 0x00052BD4 File Offset: 0x00050DD4
		public CT_AbstractNum()
		{
			this.multiLevelTypeField = new CT_MultiLevelType();
			this.nsidField = new CT_LongHexNumber();
			this.nsidField.val = new byte[4];
			Array.Copy(BitConverter.GetBytes(DateTime.Now.Ticks), 4, this.nsidField.val, 0, 4);
		}

		// Token: 0x17000C26 RID: 3110
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x00052C33 File Offset: 0x00050E33
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x00052C3B File Offset: 0x00050E3B
		[XmlElement(Order = 0)]
		public CT_LongHexNumber nsid
		{
			get
			{
				return this.nsidField;
			}
			set
			{
				this.nsidField = value;
			}
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x00052C44 File Offset: 0x00050E44
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x00052C4C File Offset: 0x00050E4C
		[XmlElement(Order = 1)]
		public CT_MultiLevelType multiLevelType
		{
			get
			{
				return this.multiLevelTypeField;
			}
			set
			{
				this.multiLevelTypeField = value;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x00052C55 File Offset: 0x00050E55
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x00052C5D File Offset: 0x00050E5D
		[XmlElement(Order = 2)]
		public CT_LongHexNumber tmpl
		{
			get
			{
				return this.tmplField;
			}
			set
			{
				this.tmplField = value;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002136 RID: 8502 RVA: 0x00052C66 File Offset: 0x00050E66
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x00052C6E File Offset: 0x00050E6E
		[XmlElement(Order = 3)]
		public CT_String name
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

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002138 RID: 8504 RVA: 0x00052C77 File Offset: 0x00050E77
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x00052C7F File Offset: 0x00050E7F
		[XmlElement(Order = 4)]
		public CT_String styleLink
		{
			get
			{
				return this.styleLinkField;
			}
			set
			{
				this.styleLinkField = value;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x0600213A RID: 8506 RVA: 0x00052C88 File Offset: 0x00050E88
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x00052C90 File Offset: 0x00050E90
		[XmlElement(Order = 5)]
		public CT_String numStyleLink
		{
			get
			{
				return this.numStyleLinkField;
			}
			set
			{
				this.numStyleLinkField = value;
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x00052C99 File Offset: 0x00050E99
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x00052CA1 File Offset: 0x00050EA1
		[XmlElement("lvl", Order = 6)]
		public List<CT_Lvl> lvl
		{
			get
			{
				return this.lvlField;
			}
			set
			{
				this.lvlField = value;
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x00052CAA File Offset: 0x00050EAA
		// (set) Token: 0x0600213F RID: 8511 RVA: 0x00052CB2 File Offset: 0x00050EB2
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string abstractNumId
		{
			get
			{
				return this.abstractNumIdField;
			}
			set
			{
				this.abstractNumIdField = value;
			}
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x00052CBC File Offset: 0x00050EBC
		public CT_AbstractNum Copy()
		{
			return new CT_AbstractNum
			{
				abstractNumIdField = this.abstractNumIdField,
				lvlField = new List<CT_Lvl>(this.lvlField),
				multiLevelTypeField = this.multiLevelTypeField,
				nameField = this.nameField,
				nsidField = this.nsidField,
				numStyleLinkField = this.numStyleLinkField,
				styleLinkField = this.styleLinkField,
				tmplField = this.tmplField
			};
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x00052D35 File Offset: 0x00050F35
		public bool ValueEquals(CT_AbstractNum cT_AbstractNum)
		{
			return this.abstractNumIdField == cT_AbstractNum.abstractNumIdField;
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x00052D48 File Offset: 0x00050F48
		public void Set(CT_AbstractNum cT_AbstractNum)
		{
			this.abstractNumIdField = cT_AbstractNum.abstractNumIdField;
			this.lvlField = new List<CT_Lvl>(cT_AbstractNum.lvlField);
			this.multiLevelTypeField = cT_AbstractNum.multiLevelTypeField;
			this.nameField = cT_AbstractNum.nameField;
			this.nsidField = cT_AbstractNum.nsidField;
			this.numStyleLinkField = cT_AbstractNum.numStyleLinkField;
			this.styleLinkField = cT_AbstractNum.styleLinkField;
			this.tmplField = cT_AbstractNum.tmplField;
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x00052DBC File Offset: 0x00050FBC
		public static CT_AbstractNum Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AbstractNum ct_AbstractNum = new CT_AbstractNum();
			ct_AbstractNum.abstractNumId = XmlHelper.ReadString(node.Attributes["w:abstractNumId"]);
			ct_AbstractNum.lvl = new List<CT_Lvl>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nsid")
				{
					ct_AbstractNum.nsid = CT_LongHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "multiLevelType")
				{
					ct_AbstractNum.multiLevelType = CT_MultiLevelType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tmpl")
				{
					ct_AbstractNum.tmpl = CT_LongHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "name")
				{
					ct_AbstractNum.name = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "styleLink")
				{
					ct_AbstractNum.styleLink = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numStyleLink")
				{
					ct_AbstractNum.numStyleLink = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl")
				{
					ct_AbstractNum.lvl.Add(CT_Lvl.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_AbstractNum;
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x00052F48 File Offset: 0x00051148
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:abstractNumId", this.abstractNumId);
			sw.Write(">");
			if (this.nsid != null)
			{
				this.nsid.Write(sw, "nsid");
			}
			if (this.multiLevelType != null)
			{
				this.multiLevelType.Write(sw, "multiLevelType");
			}
			if (this.tmpl != null)
			{
				this.tmpl.Write(sw, "tmpl");
			}
			if (this.name != null)
			{
				this.name.Write(sw, "name");
			}
			if (this.styleLink != null)
			{
				this.styleLink.Write(sw, "styleLink");
			}
			if (this.numStyleLink != null)
			{
				this.numStyleLink.Write(sw, "numStyleLink");
			}
			if (this.lvl != null)
			{
				foreach (CT_Lvl ct_Lvl in this.lvl)
				{
					ct_Lvl.Write(sw, "lvl");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x0005307C File Offset: 0x0005127C
		public int SizeOfLvlArray()
		{
			if (this.lvlField != null)
			{
				return this.lvlField.Count;
			}
			return 0;
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x00053093 File Offset: 0x00051293
		public CT_Lvl GetLvlArray(int i)
		{
			if (this.lvlField != null)
			{
				return this.lvlField[i];
			}
			return null;
		}

		// Token: 0x0400125C RID: 4700
		private CT_LongHexNumber nsidField;

		// Token: 0x0400125D RID: 4701
		private CT_MultiLevelType multiLevelTypeField;

		// Token: 0x0400125E RID: 4702
		private CT_LongHexNumber tmplField;

		// Token: 0x0400125F RID: 4703
		private CT_String nameField;

		// Token: 0x04001260 RID: 4704
		private CT_String styleLinkField;

		// Token: 0x04001261 RID: 4705
		private CT_String numStyleLinkField;

		// Token: 0x04001262 RID: 4706
		private List<CT_Lvl> lvlField;

		// Token: 0x04001263 RID: 4707
		private string abstractNumIdField;
	}
}
