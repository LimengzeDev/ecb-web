using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200060C RID: 1548
	public interface INameCreationService
	{
		// Token: 0x060038BA RID: 14522
		string CreateName(IContainer container, Type dataType);

		// Token: 0x060038BB RID: 14523
		bool IsValidName(string name);

		// Token: 0x060038BC RID: 14524
		void ValidateName(string name);
	}
}
