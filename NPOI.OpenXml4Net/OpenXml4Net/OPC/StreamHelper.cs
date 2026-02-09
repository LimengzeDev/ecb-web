using System;
using System.IO;
using System.Text;
using System.Xml;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000027 RID: 39
	public class StreamHelper
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x000087AC File Offset: 0x000069AC
		private StreamHelper()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000087B4 File Offset: 0x000069B4
		public static void SaveXmlInStream(XmlDocument xmlContent, Stream outStream)
		{
			XmlWriter xmlWriter = XmlWriter.Create(outStream, new XmlWriterSettings
			{
				Encoding = Encoding.UTF8,
				OmitXmlDeclaration = false
			});
			xmlContent.WriteContentTo(xmlWriter);
			xmlWriter.Flush();
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000087F0 File Offset: 0x000069F0
		public static void CopyStream(Stream inStream, Stream outStream)
		{
			byte[] array = new byte[1024];
			int num = 0;
			int num2;
			while ((num2 = inStream.Read(array, 0, array.Length)) > 0)
			{
				outStream.Write(array, 0, num2);
				num += num2;
			}
		}
	}
}
