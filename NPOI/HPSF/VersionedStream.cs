using System;

namespace NPOI.HPSF
{
	// Token: 0x0200001D RID: 29
	public class VersionedStream
	{
		// Token: 0x0600009A RID: 154 RVA: 0x00004072 File Offset: 0x00002272
		public VersionedStream(byte[] data, int offset)
		{
			this._versionGuid = new GUID(data, offset);
			this._streamName = new IndirectPropertyName(data, offset + 16);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004097 File Offset: 0x00002297
		public int Size
		{
			get
			{
				return 16 + this._streamName.Size;
			}
		}

		// Token: 0x04000050 RID: 80
		private GUID _versionGuid;

		// Token: 0x04000051 RID: 81
		private IndirectPropertyName _streamName;
	}
}
