using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000540 RID: 1344
	public interface IPersonalizable
	{
		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060044BE RID: 17598
		bool IsDirty { get; }

		// Token: 0x060044BF RID: 17599
		void Load(PersonalizationDictionary state);

		// Token: 0x060044C0 RID: 17600
		void Save(PersonalizationDictionary state);
	}
}
