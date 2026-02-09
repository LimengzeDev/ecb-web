using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000033 RID: 51
	public class FormatterParameterBinding : HttpParameterBinding
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00005AB4 File Offset: 0x00003CB4
		public FormatterParameterBinding(HttpParameterDescriptor descriptor, IEnumerable<MediaTypeFormatter> formatters, IBodyModelValidator bodyModelValidator) : base(descriptor)
		{
			if (descriptor.IsOptional)
			{
				this._errorMessage = Error.Format(SRResources.OptionalBodyParameterNotSupported, new object[]
				{
					descriptor.Prefix ?? descriptor.ParameterName,
					base.GetType().Name
				});
			}
			this.Formatters = formatters;
			this.BodyModelValidator = bodyModelValidator;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00005B17 File Offset: 0x00003D17
		public override bool WillReadBody
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00005B1A File Offset: 0x00003D1A
		public override string ErrorMessage
		{
			get
			{
				return this._errorMessage;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00005B22 File Offset: 0x00003D22
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00005B2A File Offset: 0x00003D2A
		public IEnumerable<MediaTypeFormatter> Formatters
		{
			get
			{
				return this._formatters;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("formatters");
				}
				this._formatters = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00005B41 File Offset: 0x00003D41
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00005B49 File Offset: 0x00003D49
		public IBodyModelValidator BodyModelValidator { get; set; }

		// Token: 0x06000112 RID: 274 RVA: 0x00005B54 File Offset: 0x00003D54
		public virtual Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			HttpContent content = request.Content;
			if (content != null)
			{
				return content.ReadAsAsync(type, formatters, formatterLogger);
			}
			object defaultValueForType = MediaTypeFormatter.GetDefaultValueForType(type);
			if (defaultValueForType == null)
			{
				return TaskHelpers.NullResult();
			}
			return TaskHelpers.FromResult<object>(defaultValueForType);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00005BF0 File Offset: 0x00003DF0
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			HttpParameterDescriptor paramFromBody = base.Descriptor;
			Type type = paramFromBody.ParameterType;
			HttpRequestMessage request = actionContext.ControllerContext.Request;
			IFormatterLogger formatterLogger = new ModelStateFormatterLogger(actionContext.ModelState, paramFromBody.ParameterName);
			Task<object> task = this.ReadContentAsync(request, type, this._formatters, formatterLogger);
			return task.Then(delegate(object model)
			{
				this.SetValue(actionContext, model);
				if (this.BodyModelValidator != null)
				{
					this.BodyModelValidator.Validate(model, type, metadataProvider, actionContext, paramFromBody.ParameterName);
				}
			}, default(CancellationToken), false);
		}

		// Token: 0x0400004B RID: 75
		private IEnumerable<MediaTypeFormatter> _formatters;

		// Token: 0x0400004C RID: 76
		private string _errorMessage;
	}
}
