using System;

namespace Ionic.Zip
{
	// Token: 0x0200002A RID: 42
	public enum ZipProgressEventType
	{
		// Token: 0x040000AF RID: 175
		Adding_Started,
		// Token: 0x040000B0 RID: 176
		Adding_AfterAddEntry,
		// Token: 0x040000B1 RID: 177
		Adding_Completed,
		// Token: 0x040000B2 RID: 178
		Reading_Started,
		// Token: 0x040000B3 RID: 179
		Reading_BeforeReadEntry,
		// Token: 0x040000B4 RID: 180
		Reading_AfterReadEntry,
		// Token: 0x040000B5 RID: 181
		Reading_Completed,
		// Token: 0x040000B6 RID: 182
		Reading_ArchiveBytesRead,
		// Token: 0x040000B7 RID: 183
		Saving_Started,
		// Token: 0x040000B8 RID: 184
		Saving_BeforeWriteEntry,
		// Token: 0x040000B9 RID: 185
		Saving_AfterWriteEntry,
		// Token: 0x040000BA RID: 186
		Saving_Completed,
		// Token: 0x040000BB RID: 187
		Saving_AfterSaveTempArchive,
		// Token: 0x040000BC RID: 188
		Saving_BeforeRenameTempArchive,
		// Token: 0x040000BD RID: 189
		Saving_AfterRenameTempArchive,
		// Token: 0x040000BE RID: 190
		Saving_AfterCompileSelfExtractor,
		// Token: 0x040000BF RID: 191
		Saving_EntryBytesRead,
		// Token: 0x040000C0 RID: 192
		Extracting_BeforeExtractEntry,
		// Token: 0x040000C1 RID: 193
		Extracting_AfterExtractEntry,
		// Token: 0x040000C2 RID: 194
		Extracting_ExtractEntryWouldOverwrite,
		// Token: 0x040000C3 RID: 195
		Extracting_EntryBytesWritten,
		// Token: 0x040000C4 RID: 196
		Extracting_BeforeExtractAll,
		// Token: 0x040000C5 RID: 197
		Extracting_AfterExtractAll,
		// Token: 0x040000C6 RID: 198
		Error_Saving
	}
}
