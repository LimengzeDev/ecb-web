using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Dev
{
	// Token: 0x020002BD RID: 701
	public class POIFSLister
	{
		// Token: 0x06001991 RID: 6545 RVA: 0x00047E04 File Offset: 0x00046004
		public static void ViewFile(string filename)
		{
			POIFSFileSystem poifsfileSystem = new POIFSFileSystem(new FileStream(filename, FileMode.Open));
			POIFSLister.DisplayDirectory(poifsfileSystem.Root, "");
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00047E30 File Offset: 0x00046030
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
