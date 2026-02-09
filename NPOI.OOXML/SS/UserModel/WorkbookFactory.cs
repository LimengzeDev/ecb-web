using System;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.OpenXml4Net.OPC;
using NPOI.POIFS.FileSystem;
using NPOI.Util;
using NPOI.XSSF.UserModel;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000011 RID: 17
	public class WorkbookFactory
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x00005B40 File Offset: 0x00003D40
		public static IWorkbook Create(POIFSFileSystem fs)
		{
			return new HSSFWorkbook(fs);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005B48 File Offset: 0x00003D48
		public static IWorkbook Create(NPOIFSFileSystem fs)
		{
			return new HSSFWorkbook(fs.Root, true);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00005B56 File Offset: 0x00003D56
		public static IWorkbook Create(OPCPackage pkg)
		{
			return new XSSFWorkbook(pkg);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005B5E File Offset: 0x00003D5E
		public static IWorkbook Create(Stream inputStream)
		{
			inputStream = new PushbackStream(inputStream);
			if (POIFSFileSystem.HasPOIFSHeader(inputStream))
			{
				return new HSSFWorkbook(inputStream);
			}
			inputStream.Position = 0L;
			if (POIXMLDocument.HasOOXMLHeader(inputStream))
			{
				return new XSSFWorkbook(OPCPackage.Open(inputStream));
			}
			throw new ArgumentException("Your stream was neither an OLE2 stream, nor an OOXML stream.");
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00005BA0 File Offset: 0x00003DA0
		public static IWorkbook Create(string file)
		{
			if (!File.Exists(file))
			{
				throw new FileNotFoundException(file);
			}
			IWorkbook result;
			try
			{
				FileStream fileStream;
				FileStream s = fileStream = new FileStream(file, FileMode.Open, FileAccess.Read);
				try
				{
					IWorkbook workbook = new HSSFWorkbook(s);
					result = workbook;
				}
				finally
				{
					if (fileStream != null)
					{
						((IDisposable)fileStream).Dispose();
					}
				}
			}
			catch (OfficeXmlFileException)
			{
				OPCPackage opcpackage = OPCPackage.Open(file);
				try
				{
					result = new XSSFWorkbook(opcpackage);
				}
				catch (IOException ex)
				{
					opcpackage.Revert();
					throw ex;
				}
				catch (ArgumentException ex2)
				{
					opcpackage.Revert();
					throw ex2;
				}
			}
			return result;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00005C40 File Offset: 0x00003E40
		public static IWorkbook Create(Stream inputStream, ImportOption importOption)
		{
			WorkbookFactory.SetImportOption(importOption);
			return WorkbookFactory.Create(inputStream);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005C5B File Offset: 0x00003E5B
		public static IFormulaEvaluator CreateFormulaEvaluator(IWorkbook workbook)
		{
			if (typeof(HSSFWorkbook) == workbook.GetType())
			{
				return new HSSFFormulaEvaluator(workbook as HSSFWorkbook);
			}
			return new XSSFFormulaEvaluator(workbook as XSSFWorkbook);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00005C8C File Offset: 0x00003E8C
		public static void SetImportOption(ImportOption importOption)
		{
			if (ImportOption.SheetContentOnly == importOption)
			{
				XSSFRelation.AddRelation(XSSFRelation.WORKSHEET);
				XSSFRelation.AddRelation(XSSFRelation.SHARED_STRINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACROS_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.TEMPLATE_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACRO_TEMPLATE_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACRO_ADDIN_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.CHARTSHEET);
				XSSFRelation.RemoveRelation(XSSFRelation.STYLES);
				XSSFRelation.RemoveRelation(XSSFRelation.DRAWINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.CHART);
				XSSFRelation.RemoveRelation(XSSFRelation.VML_DRAWINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.CUSTOM_XML_MAPPINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.TABLE);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGES);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_EMF);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_WMF);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_PICT);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_JPEG);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_PNG);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_DIB);
				XSSFRelation.RemoveRelation(XSSFRelation.SHEET_COMMENTS);
				XSSFRelation.RemoveRelation(XSSFRelation.SHEET_HYPERLINKS);
				XSSFRelation.RemoveRelation(XSSFRelation.OLEEMBEDDINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.PACKEMBEDDINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.VBA_MACROS);
				XSSFRelation.RemoveRelation(XSSFRelation.ACTIVEX_CONTROLS);
				XSSFRelation.RemoveRelation(XSSFRelation.ACTIVEX_BINS);
				XSSFRelation.RemoveRelation(XSSFRelation.THEME);
				XSSFRelation.RemoveRelation(XSSFRelation.CALC_CHAIN);
				XSSFRelation.RemoveRelation(XSSFRelation.PRINTER_SETTINGS);
				return;
			}
			if (ImportOption.TextOnly == importOption)
			{
				XSSFRelation.AddRelation(XSSFRelation.WORKSHEET);
				XSSFRelation.AddRelation(XSSFRelation.SHARED_STRINGS);
				XSSFRelation.AddRelation(XSSFRelation.SHEET_COMMENTS);
				XSSFRelation.RemoveRelation(XSSFRelation.WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACROS_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.TEMPLATE_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACRO_TEMPLATE_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.MACRO_ADDIN_WORKBOOK);
				XSSFRelation.RemoveRelation(XSSFRelation.CHARTSHEET);
				XSSFRelation.RemoveRelation(XSSFRelation.STYLES);
				XSSFRelation.RemoveRelation(XSSFRelation.DRAWINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.CHART);
				XSSFRelation.RemoveRelation(XSSFRelation.VML_DRAWINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.CUSTOM_XML_MAPPINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.TABLE);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGES);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_EMF);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_WMF);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_PICT);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_JPEG);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_PNG);
				XSSFRelation.RemoveRelation(XSSFRelation.IMAGE_DIB);
				XSSFRelation.RemoveRelation(XSSFRelation.SHEET_HYPERLINKS);
				XSSFRelation.RemoveRelation(XSSFRelation.OLEEMBEDDINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.PACKEMBEDDINGS);
				XSSFRelation.RemoveRelation(XSSFRelation.VBA_MACROS);
				XSSFRelation.RemoveRelation(XSSFRelation.ACTIVEX_CONTROLS);
				XSSFRelation.RemoveRelation(XSSFRelation.ACTIVEX_BINS);
				XSSFRelation.RemoveRelation(XSSFRelation.THEME);
				XSSFRelation.RemoveRelation(XSSFRelation.CALC_CHAIN);
				XSSFRelation.RemoveRelation(XSSFRelation.PRINTER_SETTINGS);
				return;
			}
			XSSFRelation.AddRelation(XSSFRelation.WORKBOOK);
			XSSFRelation.AddRelation(XSSFRelation.MACROS_WORKBOOK);
			XSSFRelation.AddRelation(XSSFRelation.TEMPLATE_WORKBOOK);
			XSSFRelation.AddRelation(XSSFRelation.MACRO_TEMPLATE_WORKBOOK);
			XSSFRelation.AddRelation(XSSFRelation.MACRO_ADDIN_WORKBOOK);
			XSSFRelation.AddRelation(XSSFRelation.WORKSHEET);
			XSSFRelation.AddRelation(XSSFRelation.CHARTSHEET);
			XSSFRelation.AddRelation(XSSFRelation.SHARED_STRINGS);
			XSSFRelation.AddRelation(XSSFRelation.STYLES);
			XSSFRelation.AddRelation(XSSFRelation.DRAWINGS);
			XSSFRelation.AddRelation(XSSFRelation.CHART);
			XSSFRelation.AddRelation(XSSFRelation.VML_DRAWINGS);
			XSSFRelation.AddRelation(XSSFRelation.CUSTOM_XML_MAPPINGS);
			XSSFRelation.AddRelation(XSSFRelation.TABLE);
			XSSFRelation.AddRelation(XSSFRelation.IMAGES);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_EMF);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_WMF);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_PICT);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_JPEG);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_PNG);
			XSSFRelation.AddRelation(XSSFRelation.IMAGE_DIB);
			XSSFRelation.AddRelation(XSSFRelation.SHEET_COMMENTS);
			XSSFRelation.AddRelation(XSSFRelation.SHEET_HYPERLINKS);
			XSSFRelation.AddRelation(XSSFRelation.OLEEMBEDDINGS);
			XSSFRelation.AddRelation(XSSFRelation.PACKEMBEDDINGS);
			XSSFRelation.AddRelation(XSSFRelation.VBA_MACROS);
			XSSFRelation.AddRelation(XSSFRelation.ACTIVEX_CONTROLS);
			XSSFRelation.AddRelation(XSSFRelation.ACTIVEX_BINS);
			XSSFRelation.AddRelation(XSSFRelation.THEME);
			XSSFRelation.AddRelation(XSSFRelation.CALC_CHAIN);
			XSSFRelation.AddRelation(XSSFRelation.PRINTER_SETTINGS);
		}
	}
}
