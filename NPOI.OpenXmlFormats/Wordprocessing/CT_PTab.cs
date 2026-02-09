using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200034A RID: 842
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PTab
	{
		// Token: 0x060022E6 RID: 8934 RVA: 0x0005A0BC File Offset: 0x000582BC
		public static CT_PTab Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PTab ct_PTab = new CT_PTab();
			if (node.Attributes["w:alignment"] != null)
			{
				ct_PTab.alignment = (ST_PTabAlignment)Enum.Parse(typeof(ST_PTabAlignment), node.Attributes["w:alignment"].Value);
			}
			if (node.Attributes["w:relativeTo"] != null)
			{
				ct_PTab.relativeTo = (ST_PTabRelativeTo)Enum.Parse(typeof(ST_PTabRelativeTo), node.Attributes["w:relativeTo"].Value);
			}
			if (node.Attributes["w:leader"] != null)
			{
				ct_PTab.leader = (ST_PTabLeader)Enum.Parse(typeof(ST_PTabLeader), node.Attributes["w:leader"].Value);
			}
			return ct_PTab;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x0005A198 File Offset: 0x00058398
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:alignment", this.alignment.ToString());
			XmlHelper.WriteAttribute(sw, "w:relativeTo", this.relativeTo.ToString());
			XmlHelper.WriteAttribute(sw, "w:leader", this.leader.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x0005A223 File Offset: 0x00058423
		// (set) Token: 0x060022E9 RID: 8937 RVA: 0x0005A22B File Offset: 0x0005842B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PTabAlignment alignment
		{
			get
			{
				return this.alignmentField;
			}
			set
			{
				this.alignmentField = value;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x0005A234 File Offset: 0x00058434
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x0005A23C File Offset: 0x0005843C
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PTabRelativeTo relativeTo
		{
			get
			{
				return this.relativeToField;
			}
			set
			{
				this.relativeToField = value;
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x0005A245 File Offset: 0x00058445
		// (set) Token: 0x060022ED RID: 8941 RVA: 0x0005A24D File Offset: 0x0005844D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_PTabLeader leader
		{
			get
			{
				return this.leaderField;
			}
			set
			{
				this.leaderField = value;
			}
		}

		// Token: 0x040013AD RID: 5037
		private ST_PTabAlignment alignmentField;

		// Token: 0x040013AE RID: 5038
		private ST_PTabRelativeTo relativeToField;

		// Token: 0x040013AF RID: 5039
		private ST_PTabLeader leaderField;
	}
}
