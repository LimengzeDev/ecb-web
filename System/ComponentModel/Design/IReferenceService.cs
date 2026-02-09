using System;

namespace System.ComponentModel.Design
{
	// Token: 0x020005F1 RID: 1521
	public interface IReferenceService
	{
		// Token: 0x0600382E RID: 14382
		IComponent GetComponent(object reference);

		// Token: 0x0600382F RID: 14383
		object GetReference(string name);

		// Token: 0x06003830 RID: 14384
		string GetName(object reference);

		// Token: 0x06003831 RID: 14385
		object[] GetReferences();

		// Token: 0x06003832 RID: 14386
		object[] GetReferences(Type baseType);
	}
}
