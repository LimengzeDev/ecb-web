using System;

namespace System.Web
{
	// Token: 0x020000FF RID: 255
	internal class SafeStringResource
	{
		// Token: 0x06000F4C RID: 3916 RVA: 0x0002C0E4 File Offset: 0x0002A2E4
		internal SafeStringResource(IntPtr stringResourcePointer, int resourceSize)
		{
			this._stringResourcePointer = stringResourcePointer;
			this._resourceSize = resourceSize;
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0002C0FA File Offset: 0x0002A2FA
		internal IntPtr StringResourcePointer
		{
			get
			{
				return this._stringResourcePointer;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x0002C102 File Offset: 0x0002A302
		internal int ResourceSize
		{
			get
			{
				return this._resourceSize;
			}
		}

		// Token: 0x040005DA RID: 1498
		private IntPtr _stringResourcePointer;

		// Token: 0x040005DB RID: 1499
		private int _resourceSize;
	}
}
