using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A5 RID: 933
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_LatentStyles
	{
		// Token: 0x06002522 RID: 9506 RVA: 0x00064894 File Offset: 0x00062A94
		public static CT_LatentStyles Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LatentStyles ct_LatentStyles = new CT_LatentStyles();
			if (node.Attributes["w:defLockedState"] != null)
			{
				ct_LatentStyles.defLockedState = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:defLockedState"].Value);
			}
			ct_LatentStyles.defUIPriority = XmlHelper.ReadString(node.Attributes["w:defUIPriority"]);
			if (node.Attributes["w:defSemiHidden"] != null)
			{
				ct_LatentStyles.defSemiHidden = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:defSemiHidden"].Value);
			}
			if (node.Attributes["w:defUnhideWhenUsed"] != null)
			{
				ct_LatentStyles.defUnhideWhenUsed = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:defUnhideWhenUsed"].Value);
			}
			if (node.Attributes["w:defQFormat"] != null)
			{
				ct_LatentStyles.defQFormat = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:defQFormat"].Value);
			}
			ct_LatentStyles.count = XmlHelper.ReadString(node.Attributes["w:count"]);
			ct_LatentStyles.lsdException = new List<CT_LsdException>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "lsdException")
				{
					ct_LatentStyles.lsdException.Add(CT_LsdException.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_LatentStyles;
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x00064A5C File Offset: 0x00062C5C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:defLockedState", this.defLockedState.ToString());
			XmlHelper.WriteAttribute(sw, "w:defUIPriority", this.defUIPriority);
			XmlHelper.WriteAttribute(sw, "w:defSemiHidden", this.defSemiHidden.ToString());
			XmlHelper.WriteAttribute(sw, "w:defUnhideWhenUsed", this.defUnhideWhenUsed.ToString());
			XmlHelper.WriteAttribute(sw, "w:defQFormat", this.defQFormat.ToString());
			XmlHelper.WriteAttribute(sw, "w:count", this.count);
			sw.Write(">");
			if (this.lsdException != null)
			{
				foreach (CT_LsdException ex in this.lsdException)
				{
					ex.Write(sw, "lsdException");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x00064B80 File Offset: 0x00062D80
		// (set) Token: 0x06002526 RID: 9510 RVA: 0x00064B88 File Offset: 0x00062D88
		[XmlElement("lsdException", Order = 0)]
		public List<CT_LsdException> lsdException
		{
			get
			{
				return this.lsdExceptionField;
			}
			set
			{
				this.lsdExceptionField = value;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x00064B91 File Offset: 0x00062D91
		// (set) Token: 0x06002528 RID: 9512 RVA: 0x00064B99 File Offset: 0x00062D99
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff defLockedState
		{
			get
			{
				return this.defLockedStateField;
			}
			set
			{
				this.defLockedStateField = value;
			}
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x00064BA2 File Offset: 0x00062DA2
		// (set) Token: 0x0600252A RID: 9514 RVA: 0x00064BAA File Offset: 0x00062DAA
		[XmlIgnore]
		public bool defLockedStateSpecified
		{
			get
			{
				return this.defLockedStateFieldSpecified;
			}
			set
			{
				this.defLockedStateFieldSpecified = value;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x0600252B RID: 9515 RVA: 0x00064BB3 File Offset: 0x00062DB3
		// (set) Token: 0x0600252C RID: 9516 RVA: 0x00064BBB File Offset: 0x00062DBB
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string defUIPriority
		{
			get
			{
				return this.defUIPriorityField;
			}
			set
			{
				this.defUIPriorityField = value;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x0600252D RID: 9517 RVA: 0x00064BC4 File Offset: 0x00062DC4
		// (set) Token: 0x0600252E RID: 9518 RVA: 0x00064BCC File Offset: 0x00062DCC
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff defSemiHidden
		{
			get
			{
				return this.defSemiHiddenField;
			}
			set
			{
				this.defSemiHiddenField = value;
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x0600252F RID: 9519 RVA: 0x00064BD5 File Offset: 0x00062DD5
		// (set) Token: 0x06002530 RID: 9520 RVA: 0x00064BDD File Offset: 0x00062DDD
		[XmlIgnore]
		public bool defSemiHiddenSpecified
		{
			get
			{
				return this.defSemiHiddenFieldSpecified;
			}
			set
			{
				this.defSemiHiddenFieldSpecified = value;
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002531 RID: 9521 RVA: 0x00064BE6 File Offset: 0x00062DE6
		// (set) Token: 0x06002532 RID: 9522 RVA: 0x00064BEE File Offset: 0x00062DEE
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff defUnhideWhenUsed
		{
			get
			{
				return this.defUnhideWhenUsedField;
			}
			set
			{
				this.defUnhideWhenUsedField = value;
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x00064BF7 File Offset: 0x00062DF7
		// (set) Token: 0x06002534 RID: 9524 RVA: 0x00064BFF File Offset: 0x00062DFF
		[XmlIgnore]
		public bool defUnhideWhenUsedSpecified
		{
			get
			{
				return this.defUnhideWhenUsedFieldSpecified;
			}
			set
			{
				this.defUnhideWhenUsedFieldSpecified = value;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06002535 RID: 9525 RVA: 0x00064C08 File Offset: 0x00062E08
		// (set) Token: 0x06002536 RID: 9526 RVA: 0x00064C10 File Offset: 0x00062E10
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff defQFormat
		{
			get
			{
				return this.defQFormatField;
			}
			set
			{
				this.defQFormatField = value;
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002537 RID: 9527 RVA: 0x00064C19 File Offset: 0x00062E19
		// (set) Token: 0x06002538 RID: 9528 RVA: 0x00064C21 File Offset: 0x00062E21
		[XmlIgnore]
		public bool defQFormatSpecified
		{
			get
			{
				return this.defQFormatFieldSpecified;
			}
			set
			{
				this.defQFormatFieldSpecified = value;
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002539 RID: 9529 RVA: 0x00064C2A File Offset: 0x00062E2A
		// (set) Token: 0x0600253A RID: 9530 RVA: 0x00064C32 File Offset: 0x00062E32
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string count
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

		// Token: 0x0600253B RID: 9531 RVA: 0x00064C3C File Offset: 0x00062E3C
		public CT_LsdException AddNewLsdException()
		{
			CT_LsdException ex = new CT_LsdException();
			if (this.lsdExceptionField == null)
			{
				this.lsdExceptionField = new List<CT_LsdException>();
			}
			this.lsdExceptionField.Add(ex);
			return ex;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00064C6F File Offset: 0x00062E6F
		public int SizeOfLsdExceptionArray()
		{
			if (this.lsdExceptionField != null)
			{
				return this.lsdExceptionField.Count;
			}
			return 0;
		}

		// Token: 0x04001612 RID: 5650
		private List<CT_LsdException> lsdExceptionField;

		// Token: 0x04001613 RID: 5651
		private ST_OnOff defLockedStateField;

		// Token: 0x04001614 RID: 5652
		private bool defLockedStateFieldSpecified;

		// Token: 0x04001615 RID: 5653
		private string defUIPriorityField;

		// Token: 0x04001616 RID: 5654
		private ST_OnOff defSemiHiddenField;

		// Token: 0x04001617 RID: 5655
		private bool defSemiHiddenFieldSpecified;

		// Token: 0x04001618 RID: 5656
		private ST_OnOff defUnhideWhenUsedField;

		// Token: 0x04001619 RID: 5657
		private bool defUnhideWhenUsedFieldSpecified;

		// Token: 0x0400161A RID: 5658
		private ST_OnOff defQFormatField;

		// Token: 0x0400161B RID: 5659
		private bool defQFormatFieldSpecified;

		// Token: 0x0400161C RID: 5660
		private string countField;
	}
}
