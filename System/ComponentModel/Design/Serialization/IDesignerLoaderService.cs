using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000608 RID: 1544
	public interface IDesignerLoaderService
	{
		// Token: 0x060038A5 RID: 14501
		void AddLoadDependency();

		// Token: 0x060038A6 RID: 14502
		void DependentLoadComplete(bool successful, ICollection errorCollection);

		// Token: 0x060038A7 RID: 14503
		bool Reload();
	}
}
