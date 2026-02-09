using System;

namespace ICSharpCode.SharpZipLib.Checksums
{
	// Token: 0x02000008 RID: 8
	public interface IChecksum
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000066 RID: 102
		long Value { get; }

		// Token: 0x06000067 RID: 103
		void Reset();

		// Token: 0x06000068 RID: 104
		void Update(int value);

		// Token: 0x06000069 RID: 105
		void Update(byte[] buffer);

		// Token: 0x0600006A RID: 106
		void Update(byte[] buffer, int offset, int count);
	}
}
