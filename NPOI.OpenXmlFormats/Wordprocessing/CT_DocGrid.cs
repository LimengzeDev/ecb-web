using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DE RID: 734
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocGrid
	{
		// Token: 0x06001FC4 RID: 8132 RVA: 0x0004FAAC File Offset: 0x0004DCAC
		public CT_DocGrid()
		{
			this.type = ST_DocGrid.@default;
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x0004FABC File Offset: 0x0004DCBC
		public static CT_DocGrid Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DocGrid ct_DocGrid = new CT_DocGrid();
			if (node.Attributes["w:type"] != null)
			{
				ct_DocGrid.type = (ST_DocGrid)Enum.Parse(typeof(ST_DocGrid), node.Attributes["w:type"].Value);
			}
			ct_DocGrid.linePitch = XmlHelper.ReadString(node.Attributes["w:linePitch"]);
			ct_DocGrid.charSpace = XmlHelper.ReadString(node.Attributes["w:charSpace"]);
			return ct_DocGrid;
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x0004FB4C File Offset: 0x0004DD4C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.type != ST_DocGrid.@default)
			{
				XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:linePitch", this.linePitch);
			XmlHelper.WriteAttribute(sw, "w:charSpace", this.charSpace);
			sw.Write("/>");
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x0004FBBA File Offset: 0x0004DDBA
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x0004FBC2 File Offset: 0x0004DDC2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocGrid type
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

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x0004FBCB File Offset: 0x0004DDCB
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x0004FBD3 File Offset: 0x0004DDD3
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x0004FBDC File Offset: 0x0004DDDC
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x0004FBE4 File Offset: 0x0004DDE4
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string linePitch
		{
			get
			{
				return this.linePitchField;
			}
			set
			{
				this.linePitchField = value;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x0004FBED File Offset: 0x0004DDED
		// (set) Token: 0x06001FCE RID: 8142 RVA: 0x0004FBF5 File Offset: 0x0004DDF5
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string charSpace
		{
			get
			{
				return this.charSpaceField;
			}
			set
			{
				this.charSpaceField = value;
			}
		}

		// Token: 0x04001133 RID: 4403
		private ST_DocGrid typeField;

		// Token: 0x04001134 RID: 4404
		private bool typeFieldSpecified;

		// Token: 0x04001135 RID: 4405
		private string linePitchField;

		// Token: 0x04001136 RID: 4406
		private string charSpaceField;
	}
}
