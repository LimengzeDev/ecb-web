using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000651 RID: 1617
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AutoCaptions
	{
		// Token: 0x06004447 RID: 17479 RVA: 0x000A26E8 File Offset: 0x000A08E8
		public CT_AutoCaptions()
		{
			this.autoCaptionField = new List<CT_AutoCaption>();
		}

		// Token: 0x17001A07 RID: 6663
		// (get) Token: 0x06004448 RID: 17480 RVA: 0x000A26FB File Offset: 0x000A08FB
		// (set) Token: 0x06004449 RID: 17481 RVA: 0x000A2703 File Offset: 0x000A0903
		[XmlElement("autoCaption", Order = 0)]
		public List<CT_AutoCaption> autoCaption
		{
			get
			{
				return this.autoCaptionField;
			}
			set
			{
				this.autoCaptionField = value;
			}
		}

		// Token: 0x04002B28 RID: 11048
		private List<CT_AutoCaption> autoCaptionField;
	}
}
