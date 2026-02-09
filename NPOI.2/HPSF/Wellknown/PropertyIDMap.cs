using System;
using System.Collections;

namespace NPOI.HPSF.Wellknown
{
	// Token: 0x020002DE RID: 734
	public class PropertyIDMap : Hashtable
	{
		// Token: 0x06001AB4 RID: 6836 RVA: 0x0004B1C3 File Offset: 0x000493C3
		public PropertyIDMap(int initialCapacity, float loadFactor) : base(initialCapacity, loadFactor)
		{
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x0004B1CD File Offset: 0x000493CD
		public PropertyIDMap(IDictionary map) : base(map)
		{
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x0004B1D8 File Offset: 0x000493D8
		public object Put(long id, string idString)
		{
			this[id] = idString;
			return idString;
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x0004B1F5 File Offset: 0x000493F5
		public object Get(long id)
		{
			return this[id];
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x0004B204 File Offset: 0x00049404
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

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001AB9 RID: 6841 RVA: 0x0004B33C File Offset: 0x0004953C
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

		// Token: 0x04000CAA RID: 3242
		public const int PID_TITLE = 2;

		// Token: 0x04000CAB RID: 3243
		public const int PID_SUBJECT = 3;

		// Token: 0x04000CAC RID: 3244
		public const int PID_AUTHOR = 4;

		// Token: 0x04000CAD RID: 3245
		public const int PID_KEYWORDS = 5;

		// Token: 0x04000CAE RID: 3246
		public const int PID_COMMENTS = 6;

		// Token: 0x04000CAF RID: 3247
		public const int PID_TEMPLATE = 7;

		// Token: 0x04000CB0 RID: 3248
		public const int PID_LASTAUTHOR = 8;

		// Token: 0x04000CB1 RID: 3249
		public const int PID_REVNUMBER = 9;

		// Token: 0x04000CB2 RID: 3250
		public const int PID_EDITTIME = 10;

		// Token: 0x04000CB3 RID: 3251
		public const int PID_LASTPRINTED = 11;

		// Token: 0x04000CB4 RID: 3252
		public const int PID_Create_DTM = 12;

		// Token: 0x04000CB5 RID: 3253
		public const int PID_LASTSAVE_DTM = 13;

		// Token: 0x04000CB6 RID: 3254
		public const int PID_PAGECOUNT = 14;

		// Token: 0x04000CB7 RID: 3255
		public const int PID_WORDCOUNT = 15;

		// Token: 0x04000CB8 RID: 3256
		public const int PID_CHARCOUNT = 16;

		// Token: 0x04000CB9 RID: 3257
		public const int PID_THUMBNAIL = 17;

		// Token: 0x04000CBA RID: 3258
		public const int PID_APPNAME = 18;

		// Token: 0x04000CBB RID: 3259
		public const int PID_SECURITY = 19;

		// Token: 0x04000CBC RID: 3260
		public const int PID_DICTIONARY = 0;

		// Token: 0x04000CBD RID: 3261
		public const int PID_CODEPAGE = 1;

		// Token: 0x04000CBE RID: 3262
		public const int PID_CATEGORY = 2;

		// Token: 0x04000CBF RID: 3263
		public const int PID_PRESFORMAT = 3;

		// Token: 0x04000CC0 RID: 3264
		public const int PID_BYTECOUNT = 4;

		// Token: 0x04000CC1 RID: 3265
		public const int PID_LINECOUNT = 5;

		// Token: 0x04000CC2 RID: 3266
		public const int PID_PARCOUNT = 6;

		// Token: 0x04000CC3 RID: 3267
		public const int PID_SLIDECOUNT = 7;

		// Token: 0x04000CC4 RID: 3268
		public const int PID_NOTECOUNT = 8;

		// Token: 0x04000CC5 RID: 3269
		public const int PID_HIDDENCOUNT = 9;

		// Token: 0x04000CC6 RID: 3270
		public const int PID_MMCLIPCOUNT = 10;

		// Token: 0x04000CC7 RID: 3271
		public const int PID_SCALE = 11;

		// Token: 0x04000CC8 RID: 3272
		public const int PID_HEADINGPAIR = 12;

		// Token: 0x04000CC9 RID: 3273
		public const int PID_DOCPARTS = 13;

		// Token: 0x04000CCA RID: 3274
		public const int PID_MANAGER = 14;

		// Token: 0x04000CCB RID: 3275
		public const int PID_COMPANY = 15;

		// Token: 0x04000CCC RID: 3276
		public const int PID_LINKSDIRTY = 16;

		// Token: 0x04000CCD RID: 3277
		public const int PID_MAX = 16;

		// Token: 0x04000CCE RID: 3278
		private static PropertyIDMap summaryInformationProperties;

		// Token: 0x04000CCF RID: 3279
		private static PropertyIDMap documentSummaryInformationProperties;
	}
}
