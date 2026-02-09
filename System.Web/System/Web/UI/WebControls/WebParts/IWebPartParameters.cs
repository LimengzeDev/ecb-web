using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000549 RID: 1353
	public interface IWebPartParameters
	{
		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x060044EB RID: 17643
		PropertyDescriptorCollection Schema { get; }

		// Token: 0x060044EC RID: 17644
		void GetParametersData(ParametersCallback callback);

		// Token: 0x060044ED RID: 17645
		void SetConsumerSchema(PropertyDescriptorCollection schema);
	}
}
