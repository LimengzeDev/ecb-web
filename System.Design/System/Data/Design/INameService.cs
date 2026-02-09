using System;

namespace System.Data.Design
{
	// Token: 0x02000254 RID: 596
	internal interface INameService
	{
		// Token: 0x060016E7 RID: 5863
		string CreateUniqueName(INamedObjectCollection container, Type type);

		// Token: 0x060016E8 RID: 5864
		string CreateUniqueName(INamedObjectCollection container, string proposed);

		// Token: 0x060016E9 RID: 5865
		string CreateUniqueName(INamedObjectCollection container, string proposedNameRoot, int startSuffix);

		// Token: 0x060016EA RID: 5866
		void ValidateName(string name);

		// Token: 0x060016EB RID: 5867
		void ValidateUniqueName(INamedObjectCollection container, string name);

		// Token: 0x060016EC RID: 5868
		void ValidateUniqueName(INamedObjectCollection container, INamedObject namedObject, string proposedName);
	}
}
