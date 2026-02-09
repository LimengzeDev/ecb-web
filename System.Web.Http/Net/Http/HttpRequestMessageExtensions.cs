using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Web.Http;
using System.Web.Http.Dependencies;
using System.Web.Http.Hosting;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Net.Http
{
	// Token: 0x02000056 RID: 86
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpRequestMessageExtensions
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00008913 File Offset: 0x00006B13
		public static HttpConfiguration GetConfiguration(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.GetProperty(HttpPropertyKeys.HttpConfigurationKey);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008930 File Offset: 0x00006B30
		public static IDependencyScope GetDependencyScope(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			IDependencyScope dependencyScope;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.DependencyScope, out dependencyScope))
			{
				dependencyScope = request.GetConfiguration().DependencyResolver.BeginScope();
				request.Properties[HttpPropertyKeys.DependencyScope] = dependencyScope;
				request.RegisterForDispose(dependencyScope);
			}
			return dependencyScope;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00008989 File Offset: 0x00006B89
		public static SynchronizationContext GetSynchronizationContext(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.GetProperty(HttpPropertyKeys.SynchronizationContextKey);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000089A4 File Offset: 0x00006BA4
		public static X509Certificate2 GetClientCertificate(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			X509Certificate2 x509Certificate = null;
			Func<HttpRequestMessage, X509Certificate2> func;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.ClientCertificateKey, out x509Certificate) && request.Properties.TryGetValue(HttpPropertyKeys.RetrieveClientCertificateDelegateKey, out func))
			{
				x509Certificate = func(request);
				if (x509Certificate != null)
				{
					request.Properties.Add(HttpPropertyKeys.ClientCertificateKey, x509Certificate);
				}
			}
			return x509Certificate;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00008A06 File Offset: 0x00006C06
		public static IHttpRouteData GetRouteData(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.GetProperty(HttpPropertyKeys.HttpRouteDataKey);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00008A24 File Offset: 0x00006C24
		private static T GetProperty<T>(this HttpRequestMessage request, string key)
		{
			T result;
			request.Properties.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00008A41 File Offset: 0x00006C41
		public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message)
		{
			return request.CreateErrorResponse(statusCode, new HttpError(message));
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00008A7C File Offset: 0x00006C7C
		internal static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message, string messageDetail)
		{
			return request.CreateErrorResponse(statusCode, delegate(bool includeErrorDetail)
			{
				if (!includeErrorDetail)
				{
					return new HttpError(message);
				}
				return new HttpError(message, messageDetail);
			});
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00008AE0 File Offset: 0x00006CE0
		public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, string message, Exception exception)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(exception, includeErrorDetail)
			{
				Message = message
			});
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00008B38 File Offset: 0x00006D38
		public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, Exception exception)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(exception, includeErrorDetail));
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00008B8C File Offset: 0x00006D8C
		public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, ModelStateDictionary modelState)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => new HttpError(modelState, includeErrorDetail));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008BD8 File Offset: 0x00006DD8
		public static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, HttpError error)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return request.CreateErrorResponse(statusCode, (bool includeErrorDetail) => error);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00008C14 File Offset: 0x00006E14
		private static HttpResponseMessage CreateErrorResponse(this HttpRequestMessage request, HttpStatusCode statusCode, Func<bool, HttpError> errorCreator)
		{
			HttpConfiguration configuration = request.GetConfiguration();
			if (configuration == null)
			{
				using (HttpConfiguration httpConfiguration = new HttpConfiguration())
				{
					HttpError value = errorCreator(httpConfiguration.ShouldIncludeErrorDetail(request));
					return request.CreateResponse(statusCode, value, httpConfiguration);
				}
			}
			HttpError value2 = errorCreator(configuration.ShouldIncludeErrorDetail(request));
			return request.CreateResponse(statusCode, value2, configuration);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00008C80 File Offset: 0x00006E80
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value)
		{
			HttpConfiguration configuration = null;
			return request.CreateResponse(statusCode, value, configuration);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00008C98 File Offset: 0x00006E98
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, HttpConfiguration configuration)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			configuration = (configuration ?? request.GetConfiguration());
			if (configuration == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration, new object[0]);
			}
			IContentNegotiator contentNegotiator = configuration.Services.GetContentNegotiator();
			if (contentNegotiator == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoContentNegotiator, new object[]
				{
					typeof(IContentNegotiator).FullName
				});
			}
			IEnumerable<MediaTypeFormatter> formatters = configuration.Formatters;
			ContentNegotiationResult contentNegotiationResult = contentNegotiator.Negotiate(typeof(T), request, formatters);
			if (contentNegotiationResult == null)
			{
				return new HttpResponseMessage
				{
					StatusCode = HttpStatusCode.NotAcceptable,
					RequestMessage = request
				};
			}
			MediaTypeHeaderValue mediaType = contentNegotiationResult.MediaType;
			return new HttpResponseMessage
			{
				Content = new ObjectContent<T>(value, contentNegotiationResult.Formatter, mediaType),
				StatusCode = statusCode,
				RequestMessage = request
			};
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00008D78 File Offset: 0x00006F78
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, string mediaType)
		{
			return request.CreateResponse(statusCode, value, new MediaTypeHeaderValue(mediaType));
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00008D88 File Offset: 0x00006F88
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeHeaderValue mediaType)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (mediaType == null)
			{
				throw Error.ArgumentNull("mediaType");
			}
			HttpConfiguration configuration = request.GetConfiguration();
			if (configuration == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoConfiguration, new object[0]);
			}
			MediaTypeFormatter mediaTypeFormatter = configuration.Formatters.FindWriter(typeof(T), mediaType);
			if (mediaTypeFormatter == null)
			{
				throw Error.InvalidOperation(SRResources.HttpRequestMessageExtensions_NoMatchingFormatter, new object[]
				{
					mediaType,
					typeof(T).Name
				});
			}
			return request.CreateResponse(statusCode, value, mediaTypeFormatter, mediaType);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00008E19 File Offset: 0x00007019
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter)
		{
			return request.CreateResponse(statusCode, value, formatter, null);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00008E28 File Offset: 0x00007028
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter, string mediaType)
		{
			MediaTypeHeaderValue mediaType2 = (mediaType != null) ? new MediaTypeHeaderValue(mediaType) : null;
			return request.CreateResponse(statusCode, value, formatter, mediaType2);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008E50 File Offset: 0x00007050
		public static HttpResponseMessage CreateResponse<T>(this HttpRequestMessage request, HttpStatusCode statusCode, T value, MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			HttpResponseMessage httpResponseMessage = request.CreateResponse(statusCode);
			httpResponseMessage.Content = new ObjectContent<T>(value, formatter, mediaType);
			return httpResponseMessage;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00008E94 File Offset: 0x00007094
		public static void RegisterForDispose(this HttpRequestMessage request, IDisposable resource)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (resource == null)
			{
				return;
			}
			List<IDisposable> list;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.DisposableRequestResourcesKey, out list))
			{
				list = new List<IDisposable>();
				request.Properties[HttpPropertyKeys.DisposableRequestResourcesKey] = list;
			}
			list.Add(resource);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00008EE8 File Offset: 0x000070E8
		public static void DisposeRequestResources(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			List<IDisposable> list;
			if (request.Properties.TryGetValue(HttpPropertyKeys.DisposableRequestResourcesKey, out list))
			{
				foreach (IDisposable disposable in list)
				{
					try
					{
						disposable.Dispose();
					}
					catch
					{
					}
				}
				list.Clear();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00008F70 File Offset: 0x00007170
		public static Guid GetCorrelationId(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			Guid guid;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.RequestCorrelationKey, out guid))
			{
				guid = Guid.NewGuid();
				request.Properties.Add(HttpPropertyKeys.RequestCorrelationKey, guid);
			}
			return guid;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008FBC File Offset: 0x000071BC
		public static IEnumerable<KeyValuePair<string, string>> GetQueryNameValuePairs(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			Uri requestUri = request.RequestUri;
			if (requestUri == null || string.IsNullOrEmpty(requestUri.Query))
			{
				return Enumerable.Empty<KeyValuePair<string, string>>();
			}
			IEnumerable<KeyValuePair<string, string>> jqueryNameValuePairs;
			if (!request.Properties.TryGetValue(HttpPropertyKeys.RequestQueryNameValuePairsKey, out jqueryNameValuePairs))
			{
				FormDataCollection formData = new FormDataCollection(requestUri);
				jqueryNameValuePairs = formData.GetJQueryNameValuePairs();
				request.Properties.Add(HttpPropertyKeys.RequestQueryNameValuePairsKey, jqueryNameValuePairs);
			}
			return jqueryNameValuePairs;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000902E File Offset: 0x0000722E
		public static UrlHelper GetUrlHelper(this HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			return new UrlHelper(request);
		}
	}
}
