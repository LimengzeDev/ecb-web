using System;
using System.ComponentModel;

namespace Newtonsoft.Json.Linq.ComponentModel
{
	// Token: 0x02000012 RID: 18
	internal class JTypeDescriptionProvider : TypeDescriptionProvider
	{
		// Token: 0x060000D5 RID: 213 RVA: 0x00005280 File Offset: 0x00003480
		public override ICustomTypeDescriptor GetTypeDescriptor(Type type, object instance)
		{
			JObject jobject = instance as JObject;
			if (jobject != null)
			{
				return new JTypeDescriptor(jobject);
			}
			return base.GetTypeDescriptor(type, instance);
		}
	}
}
