using System;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;

namespace NPOI.OpenXml4Net.OPC.Internal.Marshallers
{
	// Token: 0x02000010 RID: 16
	public class ZipPackagePropertiesMarshaller : PackagePropertiesMarshaller
	{
		// Token: 0x06000043 RID: 67 RVA: 0x0000391C File Offset: 0x00001B1C
		public override bool Marshall(PackagePart part, Stream out1)
		{
			if (!(out1 is ZipOutputStream))
			{
				throw new ArgumentException("ZipOutputStream expected!");
			}
			ZipOutputStream zipOutputStream = (ZipOutputStream)out1;
			string zipItemNameFromOPCName = ZipHelper.GetZipItemNameFromOPCName(part.PartName.URI.ToString());
			ZipEntry entry = new ZipEntry(zipItemNameFromOPCName);
			try
			{
				zipOutputStream.PutNextEntry(entry);
				base.Marshall(part, out1);
				StreamHelper.SaveXmlInStream(this.xmlDoc, out1);
				zipOutputStream.CloseEntry();
			}
			catch (IOException ex)
			{
				throw new OpenXml4NetException(ex.Message);
			}
			catch
			{
				return false;
			}
			return true;
		}
	}
}
