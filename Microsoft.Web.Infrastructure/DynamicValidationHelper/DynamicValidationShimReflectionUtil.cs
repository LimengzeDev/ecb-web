using System;
using System.Collections.Specialized;
using System.Reflection;
using System.Security;
using System.Web;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000014 RID: 20
	[SecurityCritical]
	internal sealed class DynamicValidationShimReflectionUtil
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003300 File Offset: 0x00001500
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003308 File Offset: 0x00001508
		public Action<HttpContext> EnableDynamicValidation { get; private set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003311 File Offset: 0x00001511
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003319 File Offset: 0x00001519
		public GetUnvalidatedCollectionsCallback GetUnvalidatedCollections { get; private set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003322 File Offset: 0x00001522
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000332A File Offset: 0x0000152A
		public Func<HttpContext, bool> IsValidationEnabled { get; private set; }

		// Token: 0x0600005D RID: 93 RVA: 0x00003333 File Offset: 0x00001533
		private DynamicValidationShimReflectionUtil()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0000333C File Offset: 0x0000153C
		private static DynamicValidationShimReflectionUtil GetInstance()
		{
			DynamicValidationShimReflectionUtil result;
			try
			{
				DynamicValidationShimReflectionUtil dynamicValidationShimReflectionUtil = new DynamicValidationShimReflectionUtil();
				Assembly systemWeb = CommonAssemblies.SystemWeb;
				bool throwOnError = false;
				Type type = systemWeb.GetType("Microsoft.Web.Infrastructure.DynamicValidationHelper.DynamicValidationShim", throwOnError);
				if (type == null)
				{
					result = null;
				}
				else
				{
					Type containingType = type;
					string methodName = "EnableDynamicValidation";
					bool isStatic = true;
					Type[] argumentTypes = new Type[]
					{
						typeof(HttpContext)
					};
					Type typeFromHandle = typeof(void);
					MethodInfo method = CommonReflectionUtil.FindMethod(containingType, methodName, isStatic, argumentTypes, typeFromHandle);
					dynamicValidationShimReflectionUtil.EnableDynamicValidation = CommonReflectionUtil.MakeDelegate<Action<HttpContext>>(method);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.EnableDynamicValidation != null);
					Type containingType2 = type;
					string methodName2 = "IsValidationEnabled";
					bool isStatic2 = true;
					Type[] argumentTypes2 = new Type[]
					{
						typeof(HttpContext)
					};
					Type typeFromHandle2 = typeof(bool);
					MethodInfo method2 = CommonReflectionUtil.FindMethod(containingType2, methodName2, isStatic2, argumentTypes2, typeFromHandle2);
					dynamicValidationShimReflectionUtil.IsValidationEnabled = CommonReflectionUtil.MakeDelegate<Func<HttpContext, bool>>(method2);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.IsValidationEnabled != null);
					Type containingType3 = type;
					string methodName3 = "GetUnvalidatedCollections";
					bool isStatic3 = true;
					Type[] argumentTypes3 = new Type[]
					{
						typeof(HttpContext),
						typeof(Func<NameValueCollection>).MakeByRefType(),
						typeof(Func<NameValueCollection>).MakeByRefType()
					};
					Type typeFromHandle3 = typeof(void);
					MethodInfo method3 = CommonReflectionUtil.FindMethod(containingType3, methodName3, isStatic3, argumentTypes3, typeFromHandle3);
					dynamicValidationShimReflectionUtil.GetUnvalidatedCollections = CommonReflectionUtil.MakeDelegate<GetUnvalidatedCollectionsCallback>(method3);
					CommonReflectionUtil.Assert(dynamicValidationShimReflectionUtil.GetUnvalidatedCollections != null);
					result = dynamicValidationShimReflectionUtil;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0400002E RID: 46
		public static readonly DynamicValidationShimReflectionUtil Instance = DynamicValidationShimReflectionUtil.GetInstance();
	}
}
