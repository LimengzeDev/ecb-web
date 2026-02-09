using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D9 RID: 729
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocPartName
	{
		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0004FA12 File Offset: 0x0004DC12
		// (set) Token: 0x06001FB4 RID: 8116 RVA: 0x0004FA1A File Offset: 0x0004DC1A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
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

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06001FB5 RID: 8117 RVA: 0x0004FA23 File Offset: 0x0004DC23
		// (set) Token: 0x06001FB6 RID: 8118 RVA: 0x0004FA2B File Offset: 0x0004DC2B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff decorated
		{
			get
			{
				return this.decoratedField;
			}
			set
			{
				this.decoratedField = value;
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x0004FA34 File Offset: 0x0004DC34
		// (set) Token: 0x06001FB8 RID: 8120 RVA: 0x0004FA3C File Offset: 0x0004DC3C
		[XmlIgnore]
		public bool decoratedSpecified
		{
			get
			{
				return this.decoratedFieldSpecified;
			}
			set
			{
				this.decoratedFieldSpecified = value;
			}
		}

		// Token: 0x0400111C RID: 4380
		private string valField;

		// Token: 0x0400111D RID: 4381
		private ST_OnOff decoratedField;

		// Token: 0x0400111E RID: 4382
		private bool decoratedFieldSpecified;
	}
}
