using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005EA RID: 1514
	public interface IDictionaryService
	{
		// Token: 0x0600380F RID: 14351
		object GetKey(object value);

		// Token: 0x06003810 RID: 14352
		object GetValue(object key);

		// Token: 0x06003811 RID: 14353
		void SetValue(object key, object value);
	}
}
