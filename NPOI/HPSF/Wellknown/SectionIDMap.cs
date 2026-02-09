using System;
using System.Collections;
using System.Text;

namespace NPOI.HPSF.Wellknown
{
	// Token: 0x02000164 RID: 356
	public class SectionIDMap : Hashtable
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x00028B60 File Offset: 0x00026D60
		public static SectionIDMap GetInstance()
		{
			if (SectionIDMap.defaultMap == null)
			{
				SectionIDMap sectionIDMap = new SectionIDMap();
				sectionIDMap.Put(SectionIDMap.SUMMARY_INFORMATION_ID, PropertyIDMap.SummaryInformationProperties);
				sectionIDMap.Put(SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID1, PropertyIDMap.DocumentSummaryInformationProperties);
				SectionIDMap.defaultMap = sectionIDMap;
			}
			return SectionIDMap.defaultMap;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x00028BA8 File Offset: 0x00026DA8
		public static string GetPIDString(byte[] sectionFormatID, long pid)
		{
			PropertyIDMap propertyIDMap = SectionIDMap.GetInstance().Get(sectionFormatID);
			if (propertyIDMap == null)
			{
				return "[undefined]";
			}
			string text = (string)propertyIDMap.Get(pid);
			if (text == null)
			{
				return "[undefined]";
			}
			return text;
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00028BE1 File Offset: 0x00026DE1
		public PropertyIDMap Get(byte[] sectionFormatID)
		{
			return (PropertyIDMap)this[Encoding.UTF8.GetString(sectionFormatID)];
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x00028BF9 File Offset: 0x00026DF9
		public object Get(object sectionFormatID)
		{
			return this.Get((byte[])sectionFormatID);
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x00028C08 File Offset: 0x00026E08
		public object Put(byte[] sectionFormatID, PropertyIDMap propertyIDMap)
		{
			this[sectionFormatID] = propertyIDMap;
			return propertyIDMap;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x00028C20 File Offset: 0x00026E20
		public object Put(object key, object value)
		{
			return this.Put((byte[])key, (PropertyIDMap)value);
		}

		// Token: 0x0400076D RID: 1901
		public const string UNDEFINED = "[undefined]";

		// Token: 0x0400076E RID: 1902
		public static readonly byte[] SUMMARY_INFORMATION_ID = new byte[]
		{
			242,
			159,
			133,
			224,
			79,
			249,
			16,
			104,
			171,
			145,
			8,
			0,
			43,
			39,
			179,
			217
		};

		// Token: 0x0400076F RID: 1903
		public static readonly byte[] DOCUMENT_SUMMARY_INFORMATION_ID1 = new byte[]
		{
			213,
			205,
			213,
			2,
			46,
			156,
			16,
			27,
			147,
			151,
			8,
			0,
			43,
			44,
			249,
			174
		};

		// Token: 0x04000770 RID: 1904
		public static readonly byte[] DOCUMENT_SUMMARY_INFORMATION_ID2 = new byte[]
		{
			213,
			205,
			213,
			5,
			46,
			156,
			16,
			27,
			147,
			151,
			8,
			0,
			43,
			44,
			249,
			174
		};

		// Token: 0x04000771 RID: 1905
		private static SectionIDMap defaultMap;
	}
}
