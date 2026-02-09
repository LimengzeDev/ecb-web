using System;
using System.Runtime.InteropServices;

namespace Ionic.Zip
{
	// Token: 0x02000007 RID: 7
	[ComVisible(true)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000F")]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class ComHelper
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00003490 File Offset: 0x00001690
		public bool IsZipFile(string filename)
		{
			return ZipFile.IsZipFile(filename);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003498 File Offset: 0x00001698
		public bool IsZipFileWithExtract(string filename)
		{
			return ZipFile.IsZipFile(filename, true);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x000034A4 File Offset: 0x000016A4
		public bool CheckZip(string filename)
		{
			return ZipFile.CheckZip(filename);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000034AC File Offset: 0x000016AC
		public void FixZipDirectory(string filename)
		{
			ZipFile.FixZipDirectory(filename);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000034B4 File Offset: 0x000016B4
		public string GetZipLibraryVersion()
		{
			return ZipFile.LibraryVersion.ToString();
		}
	}
}
