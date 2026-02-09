using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200048E RID: 1166
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[Serializable]
	public class CT_NameType
	{
		// Token: 0x06002DE5 RID: 11749 RVA: 0x00077397 File Offset: 0x00075597
		public CT_NameType()
		{
			this.nameListField = new List<CT_PersonType>();
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06002DE6 RID: 11750 RVA: 0x000773AA File Offset: 0x000755AA
		// (set) Token: 0x06002DE7 RID: 11751 RVA: 0x000773B2 File Offset: 0x000755B2
		[XmlArrayItem("Person", IsNullable = false)]
		[XmlArray(Order = 0)]
		public List<CT_PersonType> NameList
		{
			get
			{
				return this.nameListField;
			}
			set
			{
				this.nameListField = value;
			}
		}

		// Token: 0x04001D6F RID: 7535
		private List<CT_PersonType> nameListField;
	}
}
