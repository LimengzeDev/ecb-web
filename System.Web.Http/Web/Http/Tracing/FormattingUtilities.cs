using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Routing;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.Tracing
{
	// Token: 0x020000E8 RID: 232
	internal static class FormattingUtilities
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x00015350 File Offset: 0x00013550
		public static string ActionArgumentsToString(IDictionary<string, object> actionArguments)
		{
			return string.Join(", ", from k in actionArguments.Keys
			select k + "=" + FormattingUtilities.ValueToString(actionArguments[k], CultureInfo.CurrentCulture));
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000153B0 File Offset: 0x000135B0
		public static string ActionDescriptorToString(HttpActionDescriptor actionDescriptor)
		{
			string str = string.Join(", ", from p in actionDescriptor.GetParameters()
			select p.ParameterType.Name + " " + p.ParameterName);
			return actionDescriptor.ActionName + "(" + str + ")";
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00015406 File Offset: 0x00013606
		public static string ActionInvokeToString(HttpActionContext actionContext)
		{
			return FormattingUtilities.ActionInvokeToString(actionContext.ActionDescriptor.ActionName, actionContext.ActionArguments);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001541E File Offset: 0x0001361E
		public static string ActionInvokeToString(string actionName, IDictionary<string, object> arguments)
		{
			return actionName + "(" + FormattingUtilities.ActionArgumentsToString(arguments) + ")";
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00015443 File Offset: 0x00013643
		public static string FormattersToString(IEnumerable<MediaTypeFormatter> formatters)
		{
			return string.Join(", ", from f in formatters
			select f.GetType().Name);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00015474 File Offset: 0x00013674
		public static string ModelBinderToString(ModelBinderProvider provider)
		{
			CompositeModelBinderProvider compositeModelBinderProvider = provider as CompositeModelBinderProvider;
			if (compositeModelBinderProvider == null)
			{
				return provider.GetType().Name;
			}
			string str = string.Join(", ", compositeModelBinderProvider.Providers.Select(new Func<ModelBinderProvider, string>(FormattingUtilities.ModelBinderToString)));
			return provider.GetType().Name + "(" + str + ")";
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x000154D4 File Offset: 0x000136D4
		public static string ModelStateToString(ModelStateDictionary modelState)
		{
			if (modelState.IsValid)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in modelState.Keys)
			{
				ModelState modelState2 = modelState[text];
				if (modelState2.Errors.Count > 0)
				{
					foreach (ModelError modelError in modelState2.Errors)
					{
						string value = Error.Format(SRResources.TraceModelStateErrorMessage, new object[]
						{
							text,
							modelError.ErrorMessage
						});
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(',');
						}
						stringBuilder.Append(value);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00015603 File Offset: 0x00013803
		public static string RouteToString(IHttpRouteData routeData)
		{
			return string.Join(",", from pair in routeData.Values
			select Error.Format("{0}:{1}", new object[]
			{
				pair.Key,
				pair.Value
			}));
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00015638 File Offset: 0x00013838
		public static string ValueProviderToString(IValueProvider provider)
		{
			CompositeValueProvider compositeValueProvider = provider as CompositeValueProvider;
			if (compositeValueProvider == null)
			{
				return provider.GetType().Name;
			}
			string str = string.Join(", ", compositeValueProvider.Select(new Func<IValueProvider, string>(FormattingUtilities.ValueProviderToString)));
			return provider.GetType().Name + "(" + str + ")";
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00015693 File Offset: 0x00013893
		public static string ValueToString(object value, CultureInfo cultureInfo)
		{
			if (value == null)
			{
				return FormattingUtilities.NullMessage;
			}
			return Convert.ToString(value, cultureInfo);
		}

		// Token: 0x040001CE RID: 462
		public static readonly string NullMessage = "null";
	}
}
