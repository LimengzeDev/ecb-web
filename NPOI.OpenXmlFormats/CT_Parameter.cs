using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000565 RID: 1381
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_Parameter
	{
		// Token: 0x060036B4 RID: 14004 RVA: 0x0008656D File Offset: 0x0008476D
		public CT_Parameter()
		{
			this.sqlTypeField = 0;
			this.parameterTypeField = ST_ParameterType.prompt;
			this.refreshOnChangeField = false;
		}

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060036B5 RID: 14005 RVA: 0x0008658A File Offset: 0x0008478A
		// (set) Token: 0x060036B6 RID: 14006 RVA: 0x00086592 File Offset: 0x00084792
		[XmlAttribute]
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

		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060036B7 RID: 14007 RVA: 0x0008659B File Offset: 0x0008479B
		// (set) Token: 0x060036B8 RID: 14008 RVA: 0x000865A3 File Offset: 0x000847A3
		[DefaultValue(0)]
		[XmlAttribute]
		public int sqlType
		{
			get
			{
				return this.sqlTypeField;
			}
			set
			{
				this.sqlTypeField = value;
			}
		}

		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060036B9 RID: 14009 RVA: 0x000865AC File Offset: 0x000847AC
		// (set) Token: 0x060036BA RID: 14010 RVA: 0x000865B4 File Offset: 0x000847B4
		[XmlAttribute]
		[DefaultValue(ST_ParameterType.prompt)]
		public ST_ParameterType parameterType
		{
			get
			{
				return this.parameterTypeField;
			}
			set
			{
				this.parameterTypeField = value;
			}
		}

		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060036BB RID: 14011 RVA: 0x000865BD File Offset: 0x000847BD
		// (set) Token: 0x060036BC RID: 14012 RVA: 0x000865C5 File Offset: 0x000847C5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool refreshOnChange
		{
			get
			{
				return this.refreshOnChangeField;
			}
			set
			{
				this.refreshOnChangeField = value;
			}
		}

		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060036BD RID: 14013 RVA: 0x000865CE File Offset: 0x000847CE
		// (set) Token: 0x060036BE RID: 14014 RVA: 0x000865D6 File Offset: 0x000847D6
		[XmlAttribute]
		public string prompt
		{
			get
			{
				return this.promptField;
			}
			set
			{
				this.promptField = value;
			}
		}

		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060036BF RID: 14015 RVA: 0x000865DF File Offset: 0x000847DF
		// (set) Token: 0x060036C0 RID: 14016 RVA: 0x000865E7 File Offset: 0x000847E7
		[XmlAttribute]
		public bool boolean
		{
			get
			{
				return this.booleanField;
			}
			set
			{
				this.booleanField = value;
			}
		}

		// Token: 0x1700143F RID: 5183
		// (get) Token: 0x060036C1 RID: 14017 RVA: 0x000865F0 File Offset: 0x000847F0
		// (set) Token: 0x060036C2 RID: 14018 RVA: 0x000865F8 File Offset: 0x000847F8
		[XmlIgnore]
		public bool booleanSpecified
		{
			get
			{
				return this.booleanFieldSpecified;
			}
			set
			{
				this.booleanFieldSpecified = value;
			}
		}

		// Token: 0x17001440 RID: 5184
		// (get) Token: 0x060036C3 RID: 14019 RVA: 0x00086601 File Offset: 0x00084801
		// (set) Token: 0x060036C4 RID: 14020 RVA: 0x00086609 File Offset: 0x00084809
		[XmlAttribute]
		public double @double
		{
			get
			{
				return this.doubleField;
			}
			set
			{
				this.doubleField = value;
			}
		}

		// Token: 0x17001441 RID: 5185
		// (get) Token: 0x060036C5 RID: 14021 RVA: 0x00086612 File Offset: 0x00084812
		// (set) Token: 0x060036C6 RID: 14022 RVA: 0x0008661A File Offset: 0x0008481A
		[XmlIgnore]
		public bool doubleSpecified
		{
			get
			{
				return this.doubleFieldSpecified;
			}
			set
			{
				this.doubleFieldSpecified = value;
			}
		}

		// Token: 0x17001442 RID: 5186
		// (get) Token: 0x060036C7 RID: 14023 RVA: 0x00086623 File Offset: 0x00084823
		// (set) Token: 0x060036C8 RID: 14024 RVA: 0x0008662B File Offset: 0x0008482B
		[XmlAttribute]
		public int integer
		{
			get
			{
				return this.integerField;
			}
			set
			{
				this.integerField = value;
			}
		}

		// Token: 0x17001443 RID: 5187
		// (get) Token: 0x060036C9 RID: 14025 RVA: 0x00086634 File Offset: 0x00084834
		// (set) Token: 0x060036CA RID: 14026 RVA: 0x0008663C File Offset: 0x0008483C
		[XmlIgnore]
		public bool integerSpecified
		{
			get
			{
				return this.integerFieldSpecified;
			}
			set
			{
				this.integerFieldSpecified = value;
			}
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x060036CB RID: 14027 RVA: 0x00086645 File Offset: 0x00084845
		// (set) Token: 0x060036CC RID: 14028 RVA: 0x0008664D File Offset: 0x0008484D
		[XmlAttribute]
		public string @string
		{
			get
			{
				return this.stringField;
			}
			set
			{
				this.stringField = value;
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x060036CD RID: 14029 RVA: 0x00086656 File Offset: 0x00084856
		// (set) Token: 0x060036CE RID: 14030 RVA: 0x0008665E File Offset: 0x0008485E
		[XmlAttribute]
		public string cell
		{
			get
			{
				return this.cellField;
			}
			set
			{
				this.cellField = value;
			}
		}

		// Token: 0x040022CB RID: 8907
		private string nameField;

		// Token: 0x040022CC RID: 8908
		private int sqlTypeField;

		// Token: 0x040022CD RID: 8909
		private ST_ParameterType parameterTypeField;

		// Token: 0x040022CE RID: 8910
		private bool refreshOnChangeField;

		// Token: 0x040022CF RID: 8911
		private string promptField;

		// Token: 0x040022D0 RID: 8912
		private bool booleanField;

		// Token: 0x040022D1 RID: 8913
		private bool booleanFieldSpecified;

		// Token: 0x040022D2 RID: 8914
		private double doubleField;

		// Token: 0x040022D3 RID: 8915
		private bool doubleFieldSpecified;

		// Token: 0x040022D4 RID: 8916
		private int integerField;

		// Token: 0x040022D5 RID: 8917
		private bool integerFieldSpecified;

		// Token: 0x040022D6 RID: 8918
		private string stringField;

		// Token: 0x040022D7 RID: 8919
		private string cellField;
	}
}
