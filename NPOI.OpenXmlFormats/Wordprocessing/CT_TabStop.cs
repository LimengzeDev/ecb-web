using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000349 RID: 841
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TabStop
	{
		// Token: 0x060022DB RID: 8923 RVA: 0x00059F3C File Offset: 0x0005813C
		public static CT_TabStop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TabStop ct_TabStop = new CT_TabStop();
			if (node.Attributes["w:val"] != null)
			{
				ct_TabStop.val = (ST_TabJc)Enum.Parse(typeof(ST_TabJc), node.Attributes["w:val"].Value);
			}
			if (node.Attributes["w:leader"] != null)
			{
				ct_TabStop.leader = (ST_TabTlc)Enum.Parse(typeof(ST_TabTlc), node.Attributes["w:leader"].Value);
			}
			ct_TabStop.pos = XmlHelper.ReadString(node.Attributes["w:pos"]);
			return ct_TabStop;
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x00059FF4 File Offset: 0x000581F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			if (this.leader != ST_TabTlc.none)
			{
				XmlHelper.WriteAttribute(sw, "w:leader", this.leader.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:pos", this.pos, true);
			sw.Write("/>");
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060022DD RID: 8925 RVA: 0x0005A06D File Offset: 0x0005826D
		// (set) Token: 0x060022DE RID: 8926 RVA: 0x0005A075 File Offset: 0x00058275
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TabJc val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x0005A07E File Offset: 0x0005827E
		// (set) Token: 0x060022E0 RID: 8928 RVA: 0x0005A086 File Offset: 0x00058286
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TabTlc leader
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

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x0005A08F File Offset: 0x0005828F
		// (set) Token: 0x060022E2 RID: 8930 RVA: 0x0005A097 File Offset: 0x00058297
		[XmlIgnore]
		public bool leaderSpecified
		{
			get
			{
				return this.leaderFieldSpecified;
			}
			set
			{
				this.leaderFieldSpecified = value;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x0005A0A0 File Offset: 0x000582A0
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x0005A0A8 File Offset: 0x000582A8
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x040013A9 RID: 5033
		private ST_TabJc valField;

		// Token: 0x040013AA RID: 5034
		private ST_TabTlc leaderField;

		// Token: 0x040013AB RID: 5035
		private bool leaderFieldSpecified;

		// Token: 0x040013AC RID: 5036
		private string posField;
	}
}
