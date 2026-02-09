using System;
using System.IO;

namespace NPOI.Util
{
	// Token: 0x02000578 RID: 1400
	public interface FixedField
	{
		// Token: 0x06002F6F RID: 12143
		void ReadFromBytes(byte[] data);

		// Token: 0x06002F70 RID: 12144
		void ReadFromStream(Stream stream);

		// Token: 0x06002F71 RID: 12145
		string ToString();

		// Token: 0x06002F72 RID: 12146
		void WriteToBytes(byte[] data);
	}
}
