using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200048B RID: 1163
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/bibliography")]
	[Serializable]
	public class CT_SourceType
	{
		// Token: 0x06002DDB RID: 11739 RVA: 0x00077317 File Offset: 0x00075517
		public CT_SourceType()
		{
			this.itemsElementNameField = new List<ItemsChoiceType1>();
			this.itemsField = new List<object>();
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06002DDC RID: 11740 RVA: 0x00077335 File Offset: 0x00075535
		// (set) Token: 0x06002DDD RID: 11741 RVA: 0x0007733D File Offset: 0x0007553D
		[XmlElement("RefOrder", typeof(string))]
		[XmlElement("Title", typeof(string))]
		[XmlElement("Month", typeof(string))]
		[XmlElement("MonthAccessed", typeof(string))]
		[XmlElement("AlbumTitle", typeof(string))]
		[XmlElement("PeriodicalTitle", typeof(string))]
		[XmlElement("Reporter", typeof(string))]
		[XmlElement("ShortTitle", typeof(string))]
		[XmlElement("NumberVolumes", typeof(string))]
		[XmlElement("ProductionCompany", typeof(string))]
		[XmlElement("Pages", typeof(string))]
		[XmlElement("PatentNumber", typeof(string))]
		[XmlElement("URL", typeof(string))]
		[XmlElement("Day", typeof(string))]
		[XmlElement("BookTitle", typeof(string))]
		[XmlElement("CaseNumber", typeof(string))]
		[XmlElement("StateProvince", typeof(string))]
		[XmlElement("Issue", typeof(string))]
		[XmlElement("JournalName", typeof(string))]
		[XmlElement("Station", typeof(string))]
		[XmlElement("Edition", typeof(string))]
		[XmlElement("SourceType", typeof(ST_SourceType))]
		[XmlElement("City", typeof(string))]
		[XmlElement("Tag", typeof(string))]
		[XmlElement("StandardNumber", typeof(string))]
		[XmlElement("InternetSiteTitle", typeof(string))]
		[XmlElement("Theater", typeof(string))]
		[XmlElement("ThesisType", typeof(string))]
		[XmlElement("Comments", typeof(string))]
		[XmlElement("Guid", typeof(string))]
		[XmlElement("Institution", typeof(string))]
		[XmlElement("ConferenceName", typeof(string))]
		[XmlElement("Distributor", typeof(string))]
		[XmlElement("ChapterNumber", typeof(string))]
		[XmlElement("CountryRegion", typeof(string))]
		[XmlElement("LCID", typeof(string))]
		[XmlElement("Medium", typeof(string))]
		[XmlElement("Type", typeof(string))]
		[XmlElement("AbbreviatedCaseNumber", typeof(string))]
		[XmlElement("Court", typeof(string))]
		[XmlElement("BroadcastTitle", typeof(string))]
		[XmlElement("Version", typeof(string))]
		[XmlElement("Volume", typeof(string))]
		[XmlElement("Year", typeof(string))]
		[XmlElement("YearAccessed", typeof(string))]
		[XmlChoiceIdentifier("ItemsElementName")]
		[XmlElement("Broadcaster", typeof(string))]
		[XmlElement("DayAccessed", typeof(string))]
		[XmlElement("PublicationTitle", typeof(string))]
		[XmlElement("Author", typeof(CT_AuthorType))]
		[XmlElement("Publisher", typeof(string))]
		[XmlElement("RecordingNumber", typeof(string))]
		[XmlElement("Department", typeof(string))]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06002DDE RID: 11742 RVA: 0x00077346 File Offset: 0x00075546
		// (set) Token: 0x06002DDF RID: 11743 RVA: 0x0007734E File Offset: 0x0007554E
		[XmlIgnore]
		public List<ItemsChoiceType1> ItemsElementName
		{
			get
			{
				return this.itemsElementNameField;
			}
			set
			{
				this.itemsElementNameField = value;
			}
		}

		// Token: 0x04001D36 RID: 7478
		private List<object> itemsField;

		// Token: 0x04001D37 RID: 7479
		private List<ItemsChoiceType1> itemsElementNameField;
	}
}
