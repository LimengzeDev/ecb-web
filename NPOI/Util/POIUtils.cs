using System;
using System.Collections;
using System.Collections.Generic;
using NPOI.POIFS.FileSystem;

namespace NPOI.Util
{
	// Token: 0x02000086 RID: 134
	public class POIUtils
	{
		// Token: 0x06000353 RID: 851 RVA: 0x0000D084 File Offset: 0x0000B284
		public static void CopyNodeRecursively(Entry entry, DirectoryEntry target)
		{
			if (entry.IsDirectoryEntry)
			{
				DirectoryEntry target2 = target.CreateDirectory(entry.Name);
				IEnumerator entries = ((DirectoryEntry)entry).Entries;
				while (entries.MoveNext())
				{
					object obj = entries.Current;
					POIUtils.CopyNodeRecursively((Entry)obj, target2);
				}
				return;
			}
			DocumentEntry documentEntry = (DocumentEntry)entry;
			using (DocumentInputStream documentInputStream = new DocumentInputStream(documentEntry))
			{
				target.CreateDocument(documentEntry.Name, documentInputStream);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000D108 File Offset: 0x0000B308
		public static void CopyNodes(DirectoryEntry sourceRoot, DirectoryEntry targetRoot, List<string> excepts)
		{
			IEnumerator entries = sourceRoot.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				Entry entry = (Entry)obj;
				if (!excepts.Contains(entry.Name))
				{
					POIUtils.CopyNodeRecursively(entry, targetRoot);
				}
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000D147 File Offset: 0x0000B347
		public static void CopyNodes(POIFSFileSystem source, POIFSFileSystem target, List<string> excepts)
		{
			POIUtils.CopyNodes(source.Root, target.Root, excepts);
		}
	}
}
