using System;
using System.Security.Permissions;

namespace System.Web.Caching
{
	// Token: 0x02000884 RID: 2180
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Unrestricted)]
	[Serializable]
	public class MemoryResponseElement : ResponseElement
	{
		// Token: 0x17001CB6 RID: 7350
		// (get) Token: 0x060066A2 RID: 26274 RVA: 0x001695D4 File Offset: 0x001677D4
		public byte[] Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x17001CB7 RID: 7351
		// (get) Token: 0x060066A3 RID: 26275 RVA: 0x001695DC File Offset: 0x001677DC
		public long Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x060066A4 RID: 26276 RVA: 0x00169532 File Offset: 0x00167732
		private MemoryResponseElement()
		{
		}

		// Token: 0x060066A5 RID: 26277 RVA: 0x001695E4 File Offset: 0x001677E4
		public MemoryResponseElement(byte[] buffer, long length)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (length < 0L || length > (long)buffer.Length)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			this._buffer = buffer;
			this._length = length;
		}

		// Token: 0x040034E9 RID: 13545
		private byte[] _buffer;

		// Token: 0x040034EA RID: 13546
		private long _length;
	}
}
