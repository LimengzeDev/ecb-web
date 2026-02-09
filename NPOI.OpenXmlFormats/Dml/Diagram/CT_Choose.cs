using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Diagram
{
	// Token: 0x02000056 RID: 86
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/diagram")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Choose
	{
		// Token: 0x06000363 RID: 867 RVA: 0x0000A0EA File Offset: 0x000082EA
		public CT_Choose()
		{
			this.elseField = new CT_Otherwise();
			this.ifField = new List<CT_When>();
			this.nameField = "";
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000364 RID: 868 RVA: 0x0000A113 File Offset: 0x00008313
		// (set) Token: 0x06000365 RID: 869 RVA: 0x0000A11B File Offset: 0x0000831B
		[XmlElement("if", Order = 0)]
		public List<CT_When> @if
		{
			get
			{
				return this.ifField;
			}
			set
			{
				this.ifField = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000A124 File Offset: 0x00008324
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000A12C File Offset: 0x0000832C
		[XmlElement(Order = 1)]
		public CT_Otherwise @else
		{
			get
			{
				return this.elseField;
			}
			set
			{
				this.elseField = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000A135 File Offset: 0x00008335
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000A13D File Offset: 0x0000833D
		[DefaultValue("")]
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

		// Token: 0x040001CF RID: 463
		private List<CT_When> ifField;

		// Token: 0x040001D0 RID: 464
		private CT_Otherwise elseField;

		// Token: 0x040001D1 RID: 465
		private string nameField;
	}
}
