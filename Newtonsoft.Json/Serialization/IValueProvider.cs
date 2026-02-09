using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000044 RID: 68
	public interface IValueProvider
	{
		// Token: 0x060002BA RID: 698
		void SetValue(object target, object value);

		// Token: 0x060002BB RID: 699
		object GetValue(object target);
	}
}
