using System;
using System.Collections;

namespace NPOI.HPSF.Wellknown
{
	// Token: 0x02000163 RID: 355
	public class PropertyIDMap : Hashtable
	{
		// Token: 0x06000A57 RID: 2647 RVA: 0x000288BF File Offset: 0x00026ABF
		public PropertyIDMap(int initialCapacity, float loadFactor) : base(initialCapacity, loadFactor)
		{
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x000288C9 File Offset: 0x00026AC9
		public PropertyIDMap(IDictionary map) : base(map)
		{
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000288D4 File Offset: 0x00026AD4
		public object Put(long id, string idString)
		{
			this[id] = idString;
			return idString;
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000288F1 File Offset: 0x00026AF1
		public object Get(long id)
		{
			return this[id];
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x00028900 File Offset: 0x00026B00
		public static PropertyIDMap SummaryInformationProperties
		{
			get
			{
				if (PropertyIDMap.summaryInformationProperties == null)
				{
					PropertyIDMap propertyIDMap = new PropertyIDMap(18, 1f);
					propertyIDMap.Put(2L, "PID_TITLE");
					propertyIDMap.Put(3L, "PID_SUBJECT");
					propertyIDMap.Put(4L, "PID_AUTHOR");
					propertyIDMap.Put(5L, "PID_KEYWORDS");
					propertyIDMap.Put(6L, "PID_COMMENTS");
					propertyIDMap.Put(7L, "PID_TEMPLATE");
					propertyIDMap.Put(8L, "PID_LASTAUTHOR");
					propertyIDMap.Put(9L, "PID_REVNUMBER");
					propertyIDMap.Put(10L, "PID_EDITTIME");
					propertyIDMap.Put(11L, "PID_LASTPRINTED");
					propertyIDMap.Put(12L, "PID_Create_DTM");
					propertyIDMap.Put(13L, "PID_LASTSAVE_DTM");
					propertyIDMap.Put(14L, "PID_PAGECOUNT");
					propertyIDMap.Put(15L, "PID_WORDCOUNT");
					propertyIDMap.Put(16L, "PID_CHARCOUNT");
					propertyIDMap.Put(17L, "PID_THUMBNAIL");
					propertyIDMap.Put(18L, "PID_APPNAME");
					propertyIDMap.Put(19L, "PID_SECURITY");
					PropertyIDMap.summaryInformationProperties = propertyIDMap;
				}
				return PropertyIDMap.summaryInformationProperties;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x00028A38 File Offset: 0x00026C38
		public static PropertyIDMap DocumentSummaryInformationProperties
		{
			get
			{
				if (PropertyIDMap.documentSummaryInformationProperties == null)
				{
					PropertyIDMap propertyIDMap = new PropertyIDMap(17, 1f);
					propertyIDMap.Put(0L, "PID_DICTIONARY");
					propertyIDMap.Put(1L, "PID_CODEPAGE");
					propertyIDMap.Put(2L, "PID_CATEGORY");
					propertyIDMap.Put(3L, "PID_PRESFORMAT");
					propertyIDMap.Put(4L, "PID_BYTECOUNT");
					propertyIDMap.Put(5L, "PID_LINECOUNT");
					propertyIDMap.Put(6L, "PID_PARCOUNT");
					propertyIDMap.Put(7L, "PID_SLIDECOUNT");
					propertyIDMap.Put(8L, "PID_NOTECOUNT");
					propertyIDMap.Put(9L, "PID_HIDDENCOUNT");
					propertyIDMap.Put(10L, "PID_MMCLIPCOUNT");
					propertyIDMap.Put(11L, "PID_SCALE");
					propertyIDMap.Put(12L, "PID_HEADINGPAIR");
					propertyIDMap.Put(13L, "PID_DOCPARTS");
					propertyIDMap.Put(14L, "PID_MANAGER");
					propertyIDMap.Put(15L, "PID_COMPANY");
					propertyIDMap.Put(16L, "PID_LINKSDIRTY");
					PropertyIDMap.documentSummaryInformationProperties = propertyIDMap;
				}
				return PropertyIDMap.documentSummaryInformationProperties;
			}
		}

		// Token: 0x04000747 RID: 1863
		public const int PID_TITLE = 2;

		// Token: 0x04000748 RID: 1864
		public const int PID_SUBJECT = 3;

		// Token: 0x04000749 RID: 1865
		public const int PID_AUTHOR = 4;

		// Token: 0x0400074A RID: 1866
		public const int PID_KEYWORDS = 5;

		// Token: 0x0400074B RID: 1867
		public const int PID_COMMENTS = 6;

		// Token: 0x0400074C RID: 1868
		public const int PID_TEMPLATE = 7;

		// Token: 0x0400074D RID: 1869
		public const int PID_LASTAUTHOR = 8;

		// Token: 0x0400074E RID: 1870
		public const int PID_REVNUMBER = 9;

		// Token: 0x0400074F RID: 1871
		public const int PID_EDITTIME = 10;

		// Token: 0x04000750 RID: 1872
		public const int PID_LASTPRINTED = 11;

		// Token: 0x04000751 RID: 1873
		public const int PID_Create_DTM = 12;

		// Token: 0x04000752 RID: 1874
		public const int PID_LASTSAVE_DTM = 13;

		// Token: 0x04000753 RID: 1875
		public const int PID_PAGECOUNT = 14;

		// Token: 0x04000754 RID: 1876
		public const int PID_WORDCOUNT = 15;

		// Token: 0x04000755 RID: 1877
		public const int PID_CHARCOUNT = 16;

		// Token: 0x04000756 RID: 1878
		public const int PID_THUMBNAIL = 17;

		// Token: 0x04000757 RID: 1879
		public const int PID_APPNAME = 18;

		// Token: 0x04000758 RID: 1880
		public const int PID_SECURITY = 19;

		// Token: 0x04000759 RID: 1881
		public const int PID_DICTIONARY = 0;

		// Token: 0x0400075A RID: 1882
		public const int PID_CODEPAGE = 1;

		// Token: 0x0400075B RID: 1883
		public const int PID_CATEGORY = 2;

		// Token: 0x0400075C RID: 1884
		public const int PID_PRESFORMAT = 3;

		// Token: 0x0400075D RID: 1885
		public const int PID_BYTECOUNT = 4;

		// Token: 0x0400075E RID: 1886
		public const int PID_LINECOUNT = 5;

		// Token: 0x0400075F RID: 1887
		public const int PID_PARCOUNT = 6;

		// Token: 0x04000760 RID: 1888
		public const int PID_SLIDECOUNT = 7;

		// Token: 0x04000761 RID: 1889
		public const int PID_NOTECOUNT = 8;

		// Token: 0x04000762 RID: 1890
		public const int PID_HIDDENCOUNT = 9;

		// Token: 0x04000763 RID: 1891
		public const int PID_MMCLIPCOUNT = 10;

		// Token: 0x04000764 RID: 1892
		public const int PID_SCALE = 11;

		// Token: 0x04000765 RID: 1893
		public const int PID_HEADINGPAIR = 12;

		// Token: 0x04000766 RID: 1894
		public const int PID_DOCPARTS = 13;

		// Token: 0x04000767 RID: 1895
		public const int PID_MANAGER = 14;

		// Token: 0x04000768 RID: 1896
		public const int PID_COMPANY = 15;

		// Token: 0x04000769 RID: 1897
		public const int PID_LINKSDIRTY = 16;

		// Token: 0x0400076A RID: 1898
		public const int PID_MAX = 16;

		// Token: 0x0400076B RID: 1899
		private static PropertyIDMap summaryInformationProperties;

		// Token: 0x0400076C RID: 1900
		private static PropertyIDMap documentSummaryInformationProperties;
	}
}
