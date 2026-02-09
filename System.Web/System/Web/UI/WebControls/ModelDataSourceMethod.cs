using System;
using System.Collections.Specialized;
using System.Reflection;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000369 RID: 873
	public class ModelDataSourceMethod
	{
		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600285A RID: 10330 RVA: 0x0008284C File Offset: 0x00080A4C
		// (set) Token: 0x0600285B RID: 10331 RVA: 0x00082854 File Offset: 0x00080A54
		public object Instance { get; internal set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600285C RID: 10332 RVA: 0x0008285D File Offset: 0x00080A5D
		public OrderedDictionary Parameters
		{
			get
			{
				return this._parameters.Value;
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x0008286A File Offset: 0x00080A6A
		// (set) Token: 0x0600285E RID: 10334 RVA: 0x00082872 File Offset: 0x00080A72
		public MethodInfo MethodInfo { get; private set; }

		// Token: 0x0600285F RID: 10335 RVA: 0x0008287B File Offset: 0x00080A7B
		public ModelDataSourceMethod(object instance, MethodInfo methodInfo)
		{
			if (methodInfo == null)
			{
				throw new ArgumentNullException("methodInfo");
			}
			this.Instance = instance;
			this.MethodInfo = methodInfo;
		}

		// Token: 0x04001DEE RID: 7662
		private Lazy<OrderedDictionary> _parameters = new Lazy<OrderedDictionary>();
	}
}
