using System;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000016 RID: 22
	public static class ParameterBindingExtensions
	{
		// Token: 0x06000087 RID: 135 RVA: 0x000046A0 File Offset: 0x000028A0
		public static HttpParameterBinding BindAsError(this HttpParameterDescriptor parameter, string message)
		{
			return new ErrorParameterBinding(parameter, message);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000046A9 File Offset: 0x000028A9
		public static HttpParameterBinding BindWithAttribute(this HttpParameterDescriptor parameter, ParameterBindingAttribute attribute)
		{
			return attribute.GetBinding(parameter);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000046B2 File Offset: 0x000028B2
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter)
		{
			return parameter.BindWithAttribute(new ModelBinderAttribute());
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000046C0 File Offset: 0x000028C0
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IEnumerable<ValueProviderFactory> valueProviderFactories = new ModelBinderAttribute().GetValueProviderFactories(configuration);
			return parameter.BindWithModelBinding(binder, valueProviderFactories);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000046E8 File Offset: 0x000028E8
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, params ValueProviderFactory[] valueProviderFactories)
		{
			return parameter.BindWithModelBinding((IEnumerable<ValueProviderFactory>)valueProviderFactories);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000046F8 File Offset: 0x000028F8
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IEnumerable<ValueProviderFactory> valueProviderFactories)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IModelBinder modelBinder = new ModelBinderAttribute().GetModelBinder(configuration, parameter.ParameterType);
			return new ModelBinderParameterBinding(parameter, modelBinder, valueProviderFactories);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004726 File Offset: 0x00002926
		public static HttpParameterBinding BindWithModelBinding(this HttpParameterDescriptor parameter, IModelBinder binder, IEnumerable<ValueProviderFactory> valueProviderFactories)
		{
			return new ModelBinderParameterBinding(parameter, binder, valueProviderFactories);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004730 File Offset: 0x00002930
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IEnumerable<MediaTypeFormatter> formatters = configuration.Formatters;
			IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000475F File Offset: 0x0000295F
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, params MediaTypeFormatter[] formatters)
		{
			return parameter.BindWithFormatter((IEnumerable<MediaTypeFormatter>)formatters);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004770 File Offset: 0x00002970
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IBodyModelValidator bodyModelValidator = configuration.Services.GetBodyModelValidator();
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004798 File Offset: 0x00002998
		public static HttpParameterBinding BindWithFormatter(this HttpParameterDescriptor parameter, IEnumerable<MediaTypeFormatter> formatters, IBodyModelValidator bodyModelValidator)
		{
			return new FormatterParameterBinding(parameter, formatters, bodyModelValidator);
		}
	}
}
