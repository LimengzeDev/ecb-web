using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000002 RID: 2
	public interface FixedField
	{
		// Token: 0x06000001 RID: 1
		void ReadFromBytes(byte[] data);

		// Token: 0x06000002 RID: 2
		void ReadFromStream(Stream stream);

		// Token: 0x06000003 RID: 3
		string ToString();

		// Token: 0x06000004 RID: 4
		void WriteToBytes(byte[] data);
	}
}
