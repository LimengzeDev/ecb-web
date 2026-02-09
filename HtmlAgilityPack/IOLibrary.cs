using System;
using System.IO;

namespace HtmlAgilityPack
{
	// Token: 0x02000018 RID: 24
	internal struct IOLibrary
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000087F2 File Offset: 0x000069F2
		internal static void CopyAlways(string source, string target)
		{
			if (!File.Exists(source))
			{
				return;
			}
			Directory.CreateDirectory(Path.GetDirectoryName(target));
			IOLibrary.MakeWritable(target);
			File.Copy(source, target, true);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00008817 File Offset: 0x00006A17
		internal static void MakeWritable(string path)
		{
			if (!File.Exists(path))
			{
				return;
			}
			File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
		}
	}
}
