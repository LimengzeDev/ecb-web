using System;
using System.IO;
using NPOI.HPSF.Wellknown;
using NPOI.POIFS.FileSystem;

namespace NPOI.HPSF
{
	// Token: 0x02000159 RID: 345
	public class PropertySetFactory
	{
		// Token: 0x060009E9 RID: 2537 RVA: 0x000270E4 File Offset: 0x000252E4
		public static PropertySet Create(DirectoryEntry dir, string name)
		{
			Stream stream = null;
			PropertySet result;
			try
			{
				DocumentEntry document = (DocumentEntry)dir.GetEntry(name);
				stream = new DocumentInputStream(document);
				try
				{
					result = PropertySetFactory.Create(stream);
				}
				catch (MarkUnsupportedException)
				{
					result = null;
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return result;
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002713C File Offset: 0x0002533C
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
			catch (UnexpectedPropertySetTypeException ex)
			{
				throw new InvalidOperationException(ex.Message, ex);
			}
			return result;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00027198 File Offset: 0x00025398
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

		// Token: 0x060009EC RID: 2540 RVA: 0x000271E4 File Offset: 0x000253E4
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
