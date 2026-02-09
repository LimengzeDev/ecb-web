using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000319 RID: 793
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_LsdException
	{
		// Token: 0x0600218A RID: 8586 RVA: 0x00053A22 File Offset: 0x00051C22
		public CT_LsdException()
		{
			this.semiHidden = ST_OnOff.off;
			this.unhideWhenUsed = ST_OnOff.off;
			this.locked = ST_OnOff.off;
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x00053A40 File Offset: 0x00051C40
		public static CT_LsdException Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LsdException ex = new CT_LsdException();
			ex.name = XmlHelper.ReadString(node.Attributes["w:name"]);
			if (node.Attributes["w:locked"] != null)
			{
				ex.locked = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:locked"].Value);
			}
			ex.uiPriority = XmlHelper.ReadString(node.Attributes["w:uiPriority"]);
			if (node.Attributes["w:semiHidden"] != null)
			{
				ex.semiHidden = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:semiHidden"].Value);
			}
			if (node.Attributes["w:unhideWhenUsed"] != null)
			{
				ex.unhideWhenUsed = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:unhideWhenUsed"].Value);
			}
			if (node.Attributes["w:qFormat"] != null)
			{
				ex.qFormat = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:qFormat"].Value);
			}
			return ex;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x00053B94 File Offset: 0x00051D94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			if (this.locked != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:locked", this.locked.ToString());
			}
			if (this.semiHidden == ST_OnOff.on)
			{
				XmlHelper.WriteAttribute(sw, "w:semiHidden", "1");
			}
			XmlHelper.WriteAttribute(sw, "w:uiPriority", this.uiPriority);
			if (this.unhideWhenUsed == ST_OnOff.on)
			{
				XmlHelper.WriteAttribute(sw, "w:unhideWhenUsed", "1");
			}
			if (this.qFormat != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:qFormat", this.qFormat.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x00053C57 File Offset: 0x00051E57
		// (set) Token: 0x0600218E RID: 8590 RVA: 0x00053C5F File Offset: 0x00051E5F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x00053C68 File Offset: 0x00051E68
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x00053C70 File Offset: 0x00051E70
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff locked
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

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x00053C79 File Offset: 0x00051E79
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x00053C81 File Offset: 0x00051E81
		[XmlIgnore]
		public bool lockedSpecified
		{
			get
			{
				return this.lockedFieldSpecified;
			}
			set
			{
				this.lockedFieldSpecified = value;
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x00053C8A File Offset: 0x00051E8A
		// (set) Token: 0x06002194 RID: 8596 RVA: 0x00053C92 File Offset: 0x00051E92
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string uiPriority
		{
			get
			{
				return this.uiPriorityField;
			}
			set
			{
				this.uiPriorityField = value;
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x00053C9B File Offset: 0x00051E9B
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x00053CA3 File Offset: 0x00051EA3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff semiHidden
		{
			get
			{
				return this.semiHiddenField;
			}
			set
			{
				this.semiHiddenField = value;
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x00053CAC File Offset: 0x00051EAC
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x00053CB4 File Offset: 0x00051EB4
		[XmlIgnore]
		public bool semiHiddenSpecified
		{
			get
			{
				return this.semiHiddenFieldSpecified;
			}
			set
			{
				this.semiHiddenFieldSpecified = value;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x00053CBD File Offset: 0x00051EBD
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x00053CC5 File Offset: 0x00051EC5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff unhideWhenUsed
		{
			get
			{
				return this.unhideWhenUsedField;
			}
			set
			{
				this.unhideWhenUsedField = value;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x00053CCE File Offset: 0x00051ECE
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x00053CD6 File Offset: 0x00051ED6
		[XmlIgnore]
		public bool unhideWhenUsedSpecified
		{
			get
			{
				return this.unhideWhenUsedFieldSpecified;
			}
			set
			{
				this.unhideWhenUsedFieldSpecified = value;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x00053CDF File Offset: 0x00051EDF
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x00053CE7 File Offset: 0x00051EE7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff qFormat
		{
			get
			{
				return this.qFormatField;
			}
			set
			{
				this.qFormatField = value;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x00053CF0 File Offset: 0x00051EF0
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x00053CF8 File Offset: 0x00051EF8
		[XmlIgnore]
		public bool qFormatSpecified
		{
			get
			{
				return this.qFormatFieldSpecified;
			}
			set
			{
				this.qFormatFieldSpecified = value;
			}
		}

		// Token: 0x04001286 RID: 4742
		private string nameField;

		// Token: 0x04001287 RID: 4743
		private ST_OnOff lockedField;

		// Token: 0x04001288 RID: 4744
		private bool lockedFieldSpecified;

		// Token: 0x04001289 RID: 4745
		private string uiPriorityField;

		// Token: 0x0400128A RID: 4746
		private ST_OnOff semiHiddenField;

		// Token: 0x0400128B RID: 4747
		private bool semiHiddenFieldSpecified;

		// Token: 0x0400128C RID: 4748
		private ST_OnOff unhideWhenUsedField;

		// Token: 0x0400128D RID: 4749
		private bool unhideWhenUsedFieldSpecified;

		// Token: 0x0400128E RID: 4750
		private ST_OnOff qFormatField;

		// Token: 0x0400128F RID: 4751
		private bool qFormatFieldSpecified;
	}
}
