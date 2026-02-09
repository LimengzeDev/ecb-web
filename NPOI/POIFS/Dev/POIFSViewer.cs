using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Dev
{
	// Token: 0x020002DB RID: 731
	public class POIFSViewer
	{
		// Token: 0x06001C33 RID: 7219 RVA: 0x00063440 File Offset: 0x00061640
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
				using (Stream stream = File.OpenRead(filename))
				{
					POIFSViewable viewable = new POIFSFileSystem(stream);
					IList list = POIFSViewEngine.InspectViewable(viewable, true, 0, "  ");
					foreach (object value in list)
					{
						Console.Write(value);
					}
				}
			}
			catch (IOException ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
	}
}
