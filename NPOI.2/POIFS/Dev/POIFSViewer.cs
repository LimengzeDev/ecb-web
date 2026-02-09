using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Dev
{
	// Token: 0x02000386 RID: 902
	public class POIFSViewer
	{
		// Token: 0x06002176 RID: 8566 RVA: 0x0006233C File Offset: 0x0006053C
		public static void ViewFile(string filename, bool printName)
		{
			if (printName)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(".");
				for (int i = 0; i < filename.Length; i++)
				{
					stringBuilder.Append("-");
				}
				stringBuilder.Append(".");
				Console.WriteLine(stringBuilder);
				Console.WriteLine("|" + filename + "|");
				Console.WriteLine(stringBuilder);
			}
			try
			{
				POIFSViewable viewable = new POIFSFileSystem(File.OpenRead(filename));
				IList list = POIFSViewEngine.InspectViewable(viewable, true, 0, "  ");
				foreach (object value in list)
				{
					Console.Write(value);
				}
			}
			catch (IOException ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
	}
}
