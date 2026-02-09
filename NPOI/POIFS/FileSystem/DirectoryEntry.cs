using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using NPOI.POIFS.EventFileSystem;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x02000081 RID: 129
	public interface DirectoryEntry : Entry, IEnumerable<Entry>, IEnumerable
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000322 RID: 802
		IEnumerator<Entry> Entries { get; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000323 RID: 803
		List<string> EntryNames { get; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000324 RID: 804
		bool IsEmpty { get; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000325 RID: 805
		int EntryCount { get; }

		// Token: 0x06000326 RID: 806
		Entry GetEntry(string name);

		// Token: 0x06000327 RID: 807
		DocumentEntry CreateDocument(string name, Stream stream);

		// Token: 0x06000328 RID: 808
		DocumentEntry CreateDocument(string name, int size, POIFSWriterListener writer);

		// Token: 0x06000329 RID: 809
		DirectoryEntry CreateDirectory(string name);

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600032A RID: 810
		// (set) Token: 0x0600032B RID: 811
		ClassID StorageClsid { get; set; }

		// Token: 0x0600032C RID: 812
		bool HasEntry(string name);
	}
}
