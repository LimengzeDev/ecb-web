using System;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200001B RID: 27
	public interface IReferenceResolver
	{
		// Token: 0x06000170 RID: 368
		object ResolveReference(string reference);

		// Token: 0x06000171 RID: 369
		string GetReference(object value);

		// Token: 0x06000172 RID: 370
		bool IsReferenced(object value);

		// Token: 0x06000173 RID: 371
		void AddReference(string reference, object value);
	}
}
