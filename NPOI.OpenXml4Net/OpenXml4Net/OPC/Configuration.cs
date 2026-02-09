using System;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000007 RID: 7
	public class Configuration
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020FF File Offset: 0x000002FF
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002106 File Offset: 0x00000306
		public static string PathForXmlSchema
		{
			get
			{
				return Configuration.pathForXmlSchema;
			}
			set
			{
				Configuration.pathForXmlSchema = value;
			}
		}

		// Token: 0x0400000D RID: 13
		private static string pathForXmlSchema = Environment.CurrentDirectory + "\\src\\schemas";
	}
}
