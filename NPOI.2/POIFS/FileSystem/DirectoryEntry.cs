using System;
using System.Collections;
using System.IO;
using NPOI.POIFS.EventFileSystem;
using NPOI.Util;

namespace NPOI.POIFS.FileSystem
{
	// Token: 0x0200019F RID: 415
	public interface DirectoryEntry : Entry
	{
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000FF1 RID: 4081
		IEnumerator Entries { get; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000FF2 RID: 4082
		bool IsEmpty { get; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000FF3 RID: 4083
		int EntryCount { get; }

		// Token: 0x06000FF4 RID: 4084
		Entry GetEntry(string name);

		// Token: 0x06000FF5 RID: 4085
		DocumentEntry CreateDocument(string name, Stream stream);

		// Token: 0x06000FF6 RID: 4086
		DocumentEntry CreateDocument(string name, int size);

		// Token: 0x06000FF7 RID: 4087
		DocumentEntry CreateDocument(string name, int size, POIFSWriterEventHandler beforewriting);

		// Token: 0x06000FF8 RID: 4088
		DirectoryEntry CreateDirectory(string name);

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000FF9 RID: 4089
		// (set) Token: 0x06000FFA RID: 4090
		ClassID StorageClsid { get; set; }
	}
}
