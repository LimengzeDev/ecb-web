using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000308 RID: 776
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_NumLvl
	{
		// Token: 0x060020F1 RID: 8433 RVA: 0x00052130 File Offset: 0x00050330
		public static CT_NumLvl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumLvl ct_NumLvl = new CT_NumLvl();
			ct_NumLvl.ilvl = XmlHelper.ReadString(node.Attributes["w:ilvl"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "startOverride")
				{
					ct_NumLvl.startOverride = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvl")
				{
					ct_NumLvl.lvl = CT_Lvl.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NumLvl;
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000521EC File Offset: 0x000503EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:ilvl", this.ilvl);
			sw.Write(">");
			if (this.startOverride != null)
			{
				this.startOverride.Write(sw, "startOverride");
			}
			if (this.lvl != null)
			{
				this.lvl.Write(sw, "lvl");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060020F3 RID: 8435 RVA: 0x00052269 File Offset: 0x00050469
		// (set) Token: 0x060020F4 RID: 8436 RVA: 0x00052271 File Offset: 0x00050471
		[XmlElement(Order = 0)]
		public CT_DecimalNumber startOverride
		{
			get
			{
				return this.startOverrideField;
			}
			set
			{
				this.startOverrideField = value;
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060020F5 RID: 8437 RVA: 0x0005227A File Offset: 0x0005047A
		// (set) Token: 0x060020F6 RID: 8438 RVA: 0x00052282 File Offset: 0x00050482
		[XmlElement(Order = 1)]
		public CT_Lvl lvl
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

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060020F7 RID: 8439 RVA: 0x0005228B File Offset: 0x0005048B
		// (set) Token: 0x060020F8 RID: 8440 RVA: 0x00052293 File Offset: 0x00050493
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string ilvl
		{
			get
			{
				return this.ilvlField;
			}
			set
			{
				this.ilvlField = value;
			}
		}

		// Token: 0x0400120A RID: 4618
		private CT_DecimalNumber startOverrideField;

		// Token: 0x0400120B RID: 4619
		private CT_Lvl lvlField;

		// Token: 0x0400120C RID: 4620
		private string ilvlField;
	}
}
