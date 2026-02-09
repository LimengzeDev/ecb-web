using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000491 RID: 1169
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NameListType
	{
		// Token: 0x06002DF2 RID: 11762 RVA: 0x00077430 File Offset: 0x00075630
		public CT_NameListType()
		{
			this.personField = new List<CT_PersonType>();
		}

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x00077443 File Offset: 0x00075643
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x0007744B File Offset: 0x0007564B
		[XmlElement("Person")]
		public List<CT_PersonType> Person
		{
			get
			{
				return this.personField;
			}
			set
			{
				this.personField = value;
			}
		}

		// Token: 0x04001D74 RID: 7540
		private List<CT_PersonType> personField;
	}
}
