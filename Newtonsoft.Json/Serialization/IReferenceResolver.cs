using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000048 RID: 72
	public interface IReferenceResolver
	{
		// Token: 0x060002CF RID: 719
		object ResolveReference(object context, string reference);

		// Token: 0x060002D0 RID: 720
		string GetReference(object context, object value);

		// Token: 0x060002D1 RID: 721
		bool IsReferenced(object context, object value);

		// Token: 0x060002D2 RID: 722
		void AddReference(object context, string reference, object value);
	}
}
