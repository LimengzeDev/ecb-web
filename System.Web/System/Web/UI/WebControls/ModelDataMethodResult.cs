using System;
using System.Collections.Specialized;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000368 RID: 872
	public class ModelDataMethodResult
	{
		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x00082807 File Offset: 0x00080A07
		// (set) Token: 0x06002857 RID: 10327 RVA: 0x0008280F File Offset: 0x00080A0F
		public object ReturnValue { get; private set; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x00082818 File Offset: 0x00080A18
		public OrderedDictionary OutputParameters
		{
			get
			{
				return this._outputParameters;
			}
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x00082820 File Offset: 0x00080A20
		public ModelDataMethodResult(object returnValue, OrderedDictionary outputParameters)
		{
			this.ReturnValue = returnValue;
			outputParameters = (outputParameters ?? new OrderedDictionary(StringComparer.OrdinalIgnoreCase));
			this._outputParameters = outputParameters.AsReadOnly();
		}

		// Token: 0x04001DEC RID: 7660
		private OrderedDictionary _outputParameters;
	}
}
