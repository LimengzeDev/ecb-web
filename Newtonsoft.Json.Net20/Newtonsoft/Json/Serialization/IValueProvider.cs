using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200004F RID: 79
	public interface IValueProvider
	{
		// Token: 0x0600042B RID: 1067
		void SetValue(object target, object value);

		// Token: 0x0600042C RID: 1068
		object GetValue(object target);
	}
}
