using System;
using System.Web.Configuration;

namespace System.Web.Util
{
	// Token: 0x02000219 RID: 537
	public class RequestValidator
	{
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x060019F2 RID: 6642 RVA: 0x00050FF1 File Offset: 0x0004F1F1
		// (set) Token: 0x060019F3 RID: 6643 RVA: 0x0005100E File Offset: 0x0004F20E
		public static RequestValidator Current
		{
			get
			{
				if (RequestValidator._customValidator == null)
				{
					RequestValidator._customValidator = RequestValidator._customValidatorResolver.Value;
				}
				return RequestValidator._customValidator;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				RequestValidator._customValidator = value;
			}
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00051024 File Offset: 0x0004F224
		private static RequestValidator GetCustomValidatorFromConfig()
		{
			RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
			HttpRuntimeSection httpRuntime = appConfig.HttpRuntime;
			string requestValidationType = httpRuntime.RequestValidationType;
			Type type = ConfigUtil.GetType(requestValidationType, "requestValidationType", httpRuntime);
			ConfigUtil.CheckBaseType(typeof(RequestValidator), type, "requestValidationType", httpRuntime);
			return (RequestValidator)HttpRuntime.CreatePublicInstanceByWebObjectActivator(type);
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x00051078 File Offset: 0x0004F278
		internal static void InitializeOnFirstRequest()
		{
			RequestValidator value = RequestValidator._customValidatorResolver.Value;
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00051090 File Offset: 0x0004F290
		public bool InvokeIsValidRequestString(HttpContext context, string value, RequestValidationSource requestValidationSource, string collectionKey, out int validationFailureIndex)
		{
			return this.IsValidRequestString(context, value, requestValidationSource, collectionKey, out validationFailureIndex);
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x00007E6B File Offset: 0x0000606B
		private static bool IsAtoZ(char c)
		{
			return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0005109F File Offset: 0x0004F29F
		protected internal virtual bool IsValidRequestString(HttpContext context, string value, RequestValidationSource requestValidationSource, string collectionKey, out int validationFailureIndex)
		{
			if (requestValidationSource == RequestValidationSource.Headers)
			{
				validationFailureIndex = 0;
				return true;
			}
			return !CrossSiteScriptingValidation.IsDangerousString(value, out validationFailureIndex);
		}

		// Token: 0x04001800 RID: 6144
		private static RequestValidator _customValidator;

		// Token: 0x04001801 RID: 6145
		private static readonly Lazy<RequestValidator> _customValidatorResolver = new Lazy<RequestValidator>(new Func<RequestValidator>(RequestValidator.GetCustomValidatorFromConfig));
	}
}
