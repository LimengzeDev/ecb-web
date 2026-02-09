using System;
using System.IO;
using NPOI.HPSF.Wellknown;

namespace NPOI.HPSF
{
	// Token: 0x0200018A RID: 394
	public class PropertySetFactory
	{
		// Token: 0x06000E8D RID: 3725 RVA: 0x00026050 File Offset: 0x00024250
		public static PropertySet Create(Stream stream)
		{
			PropertySet propertySet = new PropertySet(stream);
			PropertySet result;
			try
			{
				if (propertySet.IsSummaryInformation)
				{
					result = new SummaryInformation(propertySet);
				}
				else if (propertySet.IsDocumentSummaryInformation)
				{
					result = new DocumentSummaryInformation(propertySet);
				}
				else
				{
					result = propertySet;
				}
			}
			catch (UnexpectedPropertySetTypeException)
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000260A0 File Offset: 0x000242A0
		public static SummaryInformation CreateSummaryInformation()
		{
			MutablePropertySet mutablePropertySet = new MutablePropertySet();
			MutableSection mutableSection = (MutableSection)mutablePropertySet.FirstSection;
			mutableSection.SetFormatID(SectionIDMap.SUMMARY_INFORMATION_ID);
			SummaryInformation result;
			try
			{
				result = new SummaryInformation(mutablePropertySet);
			}
			catch (UnexpectedPropertySetTypeException reason)
			{
				throw new HPSFRuntimeException(reason);
			}
			return result;
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000260EC File Offset: 0x000242EC
		public static DocumentSummaryInformation CreateDocumentSummaryInformation()
		{
			MutablePropertySet mutablePropertySet = new MutablePropertySet();
			MutableSection mutableSection = (MutableSection)mutablePropertySet.FirstSection;
			mutableSection.SetFormatID(SectionIDMap.DOCUMENT_SUMMARY_INFORMATION_ID1);
			DocumentSummaryInformation result;
			try
			{
				result = new DocumentSummaryInformation(mutablePropertySet);
			}
			catch (UnexpectedPropertySetTypeException reason)
			{
				throw new HPSFRuntimeException(reason);
			}
			return result;
		}
	}
}
