using System;
using System.Collections;
using System.Text;

namespace NPOI.HPSF.Wellknown
{
	// Token: 0x020003D7 RID: 983
	public class SectionIDMap : Hashtable
	{
		// Token: 0x060023A5 RID: 9125 RVA: 0x00068CA8 File Offset: 0x00066EA8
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

		// Token: 0x060023A6 RID: 9126 RVA: 0x00068CF0 File Offset: 0x00066EF0
		public static string GetPIDString(byte[] sectionFormatID, long pid)
		{
			PropertyIDMap propertyIDMap = SectionIDMap.GetInstance().Get(sectionFormatID);
			if (propertyIDMap == null)
			{
				return SectionIDMap.UNDEFINED;
			}
			string text = (string)propertyIDMap.Get(pid);
			if (text == null)
			{
				return SectionIDMap.UNDEFINED;
			}
			return text;
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x00068D29 File Offset: 0x00066F29
		public PropertyIDMap Get(byte[] sectionFormatID)
		{
			return (PropertyIDMap)this[Encoding.UTF8.GetString(sectionFormatID)];
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x00068D41 File Offset: 0x00066F41
		public object Get(object sectionFormatID)
		{
			return this.Get((byte[])sectionFormatID);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x00068D50 File Offset: 0x00066F50
		public object Put(byte[] sectionFormatID, PropertyIDMap propertyIDMap)
		{
			this[sectionFormatID] = propertyIDMap;
			return propertyIDMap;
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x00068D68 File Offset: 0x00066F68
		public object Put(object key, object value)
		{
			return this.Put((byte[])key, (PropertyIDMap)value);
		}

		// Token: 0x040010D9 RID: 4313
		public static byte[] SUMMARY_INFORMATION_ID = new byte[]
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

		// Token: 0x040010DA RID: 4314
		public static byte[] DOCUMENT_SUMMARY_INFORMATION_ID1 = new byte[]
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

		// Token: 0x040010DB RID: 4315
		public static byte[] DOCUMENT_SUMMARY_INFORMATION_ID2 = new byte[]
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

		// Token: 0x040010DC RID: 4316
		public static string UNDEFINED = "[undefined]";

		// Token: 0x040010DD RID: 4317
		private static SectionIDMap defaultMap;
	}
}
