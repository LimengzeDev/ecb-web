using System;
using System.IO;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;
using NPOI.Util;

namespace NPOI.OpenXml4Net.OPC.Internal
{
	// Token: 0x0200001B RID: 27
	public class ZipContentTypeManager : ContentTypeManager
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00005158 File Offset: 0x00003358
		public ZipContentTypeManager(Stream in1, OPCPackage pkg) : base(in1, pkg)
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005164 File Offset: 0x00003364
		public override bool SaveImpl(XmlDocument content, Stream out1)
		{
			ZipOutputStream zipOutputStream;
			if (out1 is ZipOutputStream)
			{
				zipOutputStream = (ZipOutputStream)out1;
			}
			else
			{
				zipOutputStream = new ZipOutputStream(out1);
			}
			ZipEntry entry = new ZipEntry("[Content_Types].xml");
			try
			{
				zipOutputStream.PutNextEntry(entry);
				StreamHelper.SaveXmlInStream(content, out1);
				Stream stream = new MemoryStream();
				byte[] buffer = new byte[ZipHelper.READ_WRITE_FILE_BUFFER_SIZE];
				for (;;)
				{
					int num = stream.Read(buffer, 0, ZipHelper.READ_WRITE_FILE_BUFFER_SIZE);
					if (num == 0)
					{
						break;
					}
					zipOutputStream.Write(buffer, 0, num);
				}
				zipOutputStream.CloseEntry();
			}
			catch (IOException exception)
			{
				ZipContentTypeManager.logger.Log(7, "Cannot write: [Content_Types].xml in Zip !", exception);
				return false;
			}
			return true;
		}

		// Token: 0x04000085 RID: 133
		private static POILogger logger = POILogFactory.GetLogger(typeof(ZipContentTypeManager));
	}
}
