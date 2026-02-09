using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032A RID: 810
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_LineNumber
	{
		// Token: 0x06002212 RID: 8722 RVA: 0x00054BE4 File Offset: 0x00052DE4
		public static CT_LineNumber Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LineNumber ct_LineNumber = new CT_LineNumber();
			ct_LineNumber.countBy = XmlHelper.ReadString(node.Attributes["w:countBy"]);
			ct_LineNumber.start = XmlHelper.ReadString(node.Attributes["w:start"]);
			ct_LineNumber.distance = XmlHelper.ReadULong(node.Attributes["w:distance"]);
			if (node.Attributes["w:restart"] != null)
			{
				ct_LineNumber.restart = (ST_LineNumberRestart)Enum.Parse(typeof(ST_LineNumberRestart), node.Attributes["w:restart"].Value);
			}
			return ct_LineNumber;
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x00054C90 File Offset: 0x00052E90
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:countBy", this.countBy);
			XmlHelper.WriteAttribute(sw, "w:start", this.start);
			XmlHelper.WriteAttribute(sw, "w:distance", this.distance);
			XmlHelper.WriteAttribute(sw, "w:restart", this.restart.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x00054D1A File Offset: 0x00052F1A
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x00054D22 File Offset: 0x00052F22
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string countBy
		{
			get
			{
				return this.countByField;
			}
			set
			{
				this.countByField = value;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x00054D2B File Offset: 0x00052F2B
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x00054D33 File Offset: 0x00052F33
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x00054D3C File Offset: 0x00052F3C
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x00054D44 File Offset: 0x00052F44
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong distance
		{
			get
			{
				return this.distanceField;
			}
			set
			{
				this.distanceField = value;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x00054D4D File Offset: 0x00052F4D
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x00054D55 File Offset: 0x00052F55
		[XmlIgnore]
		public bool distanceSpecified
		{
			get
			{
				return this.distanceFieldSpecified;
			}
			set
			{
				this.distanceFieldSpecified = value;
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x00054D5E File Offset: 0x00052F5E
		// (set) Token: 0x0600221D RID: 8733 RVA: 0x00054D66 File Offset: 0x00052F66
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_LineNumberRestart restart
		{
			get
			{
				return this.restartField;
			}
			set
			{
				this.restartField = value;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x00054D6F File Offset: 0x00052F6F
		// (set) Token: 0x0600221F RID: 8735 RVA: 0x00054D77 File Offset: 0x00052F77
		[XmlIgnore]
		public bool restartSpecified
		{
			get
			{
				return this.restartFieldSpecified;
			}
			set
			{
				this.restartFieldSpecified = value;
			}
		}

		// Token: 0x040012DB RID: 4827
		private string countByField;

		// Token: 0x040012DC RID: 4828
		private string startField;

		// Token: 0x040012DD RID: 4829
		private ulong distanceField;

		// Token: 0x040012DE RID: 4830
		private bool distanceFieldSpecified;

		// Token: 0x040012DF RID: 4831
		private ST_LineNumberRestart restartField;

		// Token: 0x040012E0 RID: 4832
		private bool restartFieldSpecified;
	}
}
