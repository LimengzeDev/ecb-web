using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200007F RID: 127
	public class EntryUtils
	{
		// Token: 0x06000313 RID: 787 RVA: 0x0000C654 File Offset: 0x0000A854
		public static void CopyNodeRecursively(Entry entry, DirectoryEntry target)
		{
			if (entry.IsDirectoryEntry)
			{
				DirectoryEntry directoryEntry = (DirectoryEntry)entry;
				DirectoryEntry directoryEntry2 = target.CreateDirectory(entry.Name);
				directoryEntry2.StorageClsid = directoryEntry.StorageClsid;
				IEnumerator<Entry> entries = directoryEntry.Entries;
				while (entries.MoveNext())
				{
					Entry entry2 = entries.Current;
					EntryUtils.CopyNodeRecursively(entry2, directoryEntry2);
				}
				return;
			}
			DocumentEntry documentEntry = (DocumentEntry)entry;
			DocumentInputStream documentInputStream = new DocumentInputStream(documentEntry);
			target.CreateDocument(documentEntry.Name, documentInputStream);
			documentInputStream.Close();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000C6D0 File Offset: 0x0000A8D0
		public static void CopyNodes(DirectoryEntry sourceRoot, DirectoryEntry targetRoot)
		{
			foreach (Entry entry in sourceRoot)
			{
				EntryUtils.CopyNodeRecursively(entry, targetRoot);
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000C718 File Offset: 0x0000A918
		public static void CopyNodes(FilteringDirectoryNode filteredSource, FilteringDirectoryNode filteredTarget)
		{
			EntryUtils.CopyNodes(filteredSource, filteredTarget);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000C724 File Offset: 0x0000A924
		[Obsolete]
		public static void CopyNodes(DirectoryEntry sourceRoot, DirectoryEntry targetRoot, List<string> excepts)
		{
			IEnumerator entries = sourceRoot.Entries;
			while (entries.MoveNext())
			{
				object obj = entries.Current;
				Entry entry = (Entry)obj;
				if (!excepts.Contains(entry.Name))
				{
					EntryUtils.CopyNodeRecursively(entry, targetRoot);
				}
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000C763 File Offset: 0x0000A963
		public static void CopyNodes(POIFSFileSystem source, POIFSFileSystem target)
		{
			EntryUtils.CopyNodes(source.Root, target.Root);
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000C776 File Offset: 0x0000A976
		public static void CopyNodes(POIFSFileSystem source, POIFSFileSystem target, List<string> excepts)
		{
			EntryUtils.CopyNodes(new FilteringDirectoryNode(source.Root, excepts), new FilteringDirectoryNode(target.Root, excepts));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000C798 File Offset: 0x0000A998
		public static bool AreDirectoriesIdentical(DirectoryEntry dirA, DirectoryEntry dirB)
		{
			if (!dirA.Name.Equals(dirB.Name))
			{
				return false;
			}
			if (dirA.EntryCount != dirB.EntryCount)
			{
				return false;
			}
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			int num = -12345;
			foreach (Entry entry in dirA)
			{
				string name = entry.Name;
				if (entry.IsDirectoryEntry)
				{
					dictionary.Add(name, num);
				}
				else
				{
					dictionary.Add(name, ((DocumentNode)entry).Size);
				}
			}
			foreach (Entry entry2 in dirB)
			{
				string name2 = entry2.Name;
				if (!dictionary.ContainsKey(name2))
				{
					return false;
				}
				int num2;
				if (entry2.IsDirectoryEntry)
				{
					num2 = num;
				}
				else
				{
					num2 = ((DocumentNode)entry2).Size;
				}
				if (num2 != dictionary[name2])
				{
					return false;
				}
				dictionary.Remove(name2);
			}
			if (dictionary.Count != 0)
			{
				return false;
			}
			foreach (Entry entry3 in dirA)
			{
				try
				{
					Entry entry4 = dirB.GetEntry(entry3.Name);
					bool flag;
					if (entry3.IsDirectoryEntry)
					{
						flag = EntryUtils.AreDirectoriesIdentical((DirectoryEntry)entry3, (DirectoryEntry)entry4);
					}
					else
					{
						flag = EntryUtils.AreDocumentsIdentical((DocumentEntry)entry3, (DocumentEntry)entry4);
					}
					if (!flag)
					{
						return false;
					}
				}
				catch (FileNotFoundException)
				{
					return false;
				}
				catch (IOException)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000C97C File Offset: 0x0000AB7C
		public static bool AreDocumentsIdentical(DocumentEntry docA, DocumentEntry docB)
		{
			if (!docA.Name.Equals(docB.Name))
			{
				return false;
			}
			if (docA.Size != docB.Size)
			{
				return false;
			}
			bool result = true;
			DocumentInputStream documentInputStream = null;
			DocumentInputStream documentInputStream2 = null;
			try
			{
				documentInputStream = new DocumentInputStream(docA);
				documentInputStream2 = new DocumentInputStream(docB);
				for (;;)
				{
					int num = documentInputStream.Read();
					int num2 = documentInputStream2.Read();
					if (num != num2)
					{
						break;
					}
					if (num == -1 || num2 == -1)
					{
						goto IL_5A;
					}
				}
				result = false;
				IL_5A:;
			}
			finally
			{
				if (documentInputStream != null)
				{
					documentInputStream.Close();
				}
				if (documentInputStream2 != null)
				{
					documentInputStream2.Close();
				}
			}
			return result;
		}
	}
}
