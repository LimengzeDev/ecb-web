using System;

namespace Ionic.Zip
{
	// Token: 0x0200001A RID: 26
	internal static class ZipConstants
	{
		// Token: 0x04000093 RID: 147
		public const uint PackedToRemovableMedia = 808471376U;

		// Token: 0x04000094 RID: 148
		public const uint Zip64EndOfCentralDirectoryRecordSignature = 101075792U;

		// Token: 0x04000095 RID: 149
		public const uint Zip64EndOfCentralDirectoryLocatorSignature = 117853008U;

		// Token: 0x04000096 RID: 150
		public const uint EndOfCentralDirectorySignature = 101010256U;

		// Token: 0x04000097 RID: 151
		public const int ZipEntrySignature = 67324752;

		// Token: 0x04000098 RID: 152
		public const int ZipEntryDataDescriptorSignature = 134695760;

		// Token: 0x04000099 RID: 153
		public const int SplitArchiveSignature = 134695760;

		// Token: 0x0400009A RID: 154
		public const int ZipDirEntrySignature = 33639248;

		// Token: 0x0400009B RID: 155
		public const int AesKeySize = 192;

		// Token: 0x0400009C RID: 156
		public const int AesBlockSize = 128;

		// Token: 0x0400009D RID: 157
		public const ushort AesAlgId128 = 26126;

		// Token: 0x0400009E RID: 158
		public const ushort AesAlgId192 = 26127;

		// Token: 0x0400009F RID: 159
		public const ushort AesAlgId256 = 26128;
	}
}
