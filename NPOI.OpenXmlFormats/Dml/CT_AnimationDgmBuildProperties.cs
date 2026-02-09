using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003EB RID: 1003
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AnimationDgmBuildProperties
	{
		// Token: 0x06002719 RID: 10009 RVA: 0x0006A314 File Offset: 0x00068514
		public CT_AnimationDgmBuildProperties()
		{
			this.bldField = "allAtOnce";
			this.revField = false;
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x0600271A RID: 10010 RVA: 0x0006A32E File Offset: 0x0006852E
		// (set) Token: 0x0600271B RID: 10011 RVA: 0x0006A336 File Offset: 0x00068536
		[XmlAttribute]
		[DefaultValue("allAtOnce")]
		public string bld
		{
			get
			{
				return this.bldField;
			}
			set
			{
				this.bldField = value;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600271C RID: 10012 RVA: 0x0006A33F File Offset: 0x0006853F
		// (set) Token: 0x0600271D RID: 10013 RVA: 0x0006A347 File Offset: 0x00068547
		[DefaultValue(false)]
		[XmlAttribute]
		public bool rev
		{
			get
			{
				return this.revField;
			}
			set
			{
				this.revField = value;
			}
		}

		// Token: 0x04001911 RID: 6417
		private string bldField;

		// Token: 0x04001912 RID: 6418
		private bool revField;
	}
}
