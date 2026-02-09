using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000307 RID: 775
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Num
	{
		// Token: 0x060020E5 RID: 8421 RVA: 0x00051F24 File Offset: 0x00050124
		public static CT_Num Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Num ct_Num = new CT_Num();
			ct_Num.numId = XmlHelper.ReadString(node.Attributes["w:numId"]);
			ct_Num.lvlOverride = new List<CT_NumLvl>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "abstractNumId")
				{
					ct_Num.abstractNumId = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lvlOverride")
				{
					ct_Num.lvlOverride.Add(CT_NumLvl.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Num;
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x00051FF0 File Offset: 0x000501F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:numId", this.numId);
			sw.Write(">");
			if (this.abstractNumId != null)
			{
				this.abstractNumId.Write(sw, "abstractNumId");
			}
			if (this.lvlOverride != null)
			{
				foreach (CT_NumLvl ct_NumLvl in this.lvlOverride)
				{
					ct_NumLvl.Write(sw, "lvlOverride");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060020E7 RID: 8423 RVA: 0x000520A8 File Offset: 0x000502A8
		// (set) Token: 0x060020E8 RID: 8424 RVA: 0x000520B0 File Offset: 0x000502B0
		[XmlElement(Order = 0)]
		public CT_DecimalNumber abstractNumId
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

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060020E9 RID: 8425 RVA: 0x000520B9 File Offset: 0x000502B9
		// (set) Token: 0x060020EA RID: 8426 RVA: 0x000520C1 File Offset: 0x000502C1
		[XmlElement("lvlOverride", Order = 1)]
		public List<CT_NumLvl> lvlOverride
		{
			get
			{
				return this.lvlOverrideField;
			}
			set
			{
				this.lvlOverrideField = value;
			}
		}

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060020EB RID: 8427 RVA: 0x000520CA File Offset: 0x000502CA
		// (set) Token: 0x060020EC RID: 8428 RVA: 0x000520D2 File Offset: 0x000502D2
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string numId
		{
			get
			{
				return this.numIdField;
			}
			set
			{
				this.numIdField = value;
			}
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000520DB File Offset: 0x000502DB
		public CT_DecimalNumber AddNewAbstractNumId()
		{
			if (this.abstractNumIdField == null)
			{
				this.abstractNumIdField = new CT_DecimalNumber();
			}
			return this.abstractNumIdField;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000520F6 File Offset: 0x000502F6
		public int SizeOfLvlOverrideArray()
		{
			if (this.lvlOverrideField != null)
			{
				return this.lvlOverrideField.Count;
			}
			return 0;
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0005210D File Offset: 0x0005030D
		public CT_NumLvl GetLvlOverrideArray(int i)
		{
			if (this.lvlOverrideField != null)
			{
				return this.lvlOverrideField[i];
			}
			return null;
		}

		// Token: 0x04001207 RID: 4615
		private CT_DecimalNumber abstractNumIdField;

		// Token: 0x04001208 RID: 4616
		private List<CT_NumLvl> lvlOverrideField;

		// Token: 0x04001209 RID: 4617
		private string numIdField;
	}
}
