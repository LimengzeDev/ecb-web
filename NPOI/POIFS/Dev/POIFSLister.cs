using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Dev
{
	// Token: 0x020002D9 RID: 729
	public class POIFSLister
	{
		// Token: 0x06001C2C RID: 7212 RVA: 0x00063150 File Offset: 0x00061350
		public static void ViewFile(string filename)
		{
			using (Stream stream = new FileStream(filename, FileMode.Open))
			{
				POIFSFileSystem poifsfileSystem = new POIFSFileSystem(stream);
				POIFSLister.DisplayDirectory(poifsfileSystem.Root, "");
			}
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x00063198 File Offset: 0x00061398
		public static void DisplayDirectory(DirectoryNode dir, string indent)
		{
			Console.WriteLine(indent + dir.Name + " -");
			string text = indent + "  ";
			IEnumerator entries = dir.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				if (obj is DirectoryNode)
				{
					POIFSLister.DisplayDirectory((DirectoryNode)obj, text);
				}
				else
				{
					DocumentNode documentNode = (DocumentNode)obj;
					string text2 = documentNode.Name;
					if (text2[0] < '\n')
					{
						string str = string.Concat(new object[]
						{
							"(0x0",
							(int)text2[0],
							")",
							text2.Substring(1)
						});
						text2 = text2.Substring(1) + " <" + str + ">";
					}
					Console.WriteLine(text + text2);
				}
			}
		}
	}
}
