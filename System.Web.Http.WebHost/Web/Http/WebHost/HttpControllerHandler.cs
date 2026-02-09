using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;
using System.Web.Http.WebHost.Properties;
using System.Web.Http.WebHost.Routing;
using System.Web.Routing;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000022 RID: 34
	public class HttpControllerHandler : IHttpAsyncHandler, IHttpHandler
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00005188 File Offset: 0x00003388
		public HttpControllerHandler(RouteData routeData)
		{
			if (routeData == null)
			{
				throw Error.ArgumentNull("routeData");
			}
			this._routeData = new HostedHttpRouteData(routeData);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000051AA File Offset: 0x000033AA
		bool IHttpHandler.IsReusable
		{
			get
			{
				return this.IsReusable;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000051B2 File Offset: 0x000033B2
		protected virtual bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000051B5 File Offset: 0x000033B5
		void IHttpHandler.ProcessRequest(HttpContext httpContext)
		{
			this.ProcessRequest(new HttpContextWrapper(httpContext));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000051C3 File Offset: 0x000033C3
		IAsyncResult IHttpAsyncHandler.BeginProcessRequest(HttpContext httpContext, AsyncCallback callback, object state)
		{
			return this.BeginProcessRequest(new HttpContextWrapper(httpContext), callback, state);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000051D3 File Offset: 0x000033D3
		void IHttpAsyncHandler.EndProcessRequest(IAsyncResult result)
		{
			this.EndProcessRequest(result);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000051DC File Offset: 0x000033DC
		protected virtual void ProcessRequest(HttpContextBase httpContextBase)
		{
			throw Error.NotSupported(SRResources.ProcessRequestNotSupported, new object[]
			{
				typeof(HttpControllerHandler)
			});
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005238 File Offset: 0x00003438
		protected virtual IAsyncResult BeginProcessRequest(HttpContextBase httpContextBase, AsyncCallback callback, object state)
		{
			HttpRequestMessage request = httpContextBase.GetHttpRequestMessage() ?? HttpControllerHandler.ConvertRequest(httpContextBase);
			request.Properties[HttpPropertyKeys.HttpRouteDataKey] = this._routeData;
			Task task = HttpControllerHandler._server.Value.SendAsync(request, CancellationToken.None).Then((HttpResponseMessage response) => HttpControllerHandler.ConvertResponse(httpContextBase, response, request), default(CancellationToken), false);
			TaskWrapperAsyncResult result = new TaskWrapperAsyncResult(task, state);
			if (callback != null)
			{
				if (result.IsCompleted)
				{
					result.CompletedSynchronously = true;
					callback(result);
				}
				else
				{
					result.CompletedSynchronously = false;
					task.ContinueWith(delegate(Task _)
					{
						callback(result);
					});
				}
			}
			return result;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005340 File Offset: 0x00003540
		protected virtual void EndProcessRequest(IAsyncResult result)
		{
			TaskWrapperAsyncResult taskWrapperAsyncResult = (TaskWrapperAsyncResult)result;
			Task task = taskWrapperAsyncResult.Task;
			if (task.IsCanceled)
			{
				throw Error.OperationCanceled();
			}
			if (task.IsFaulted)
			{
				throw task.Exception.GetBaseException();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005380 File Offset: 0x00003580
		private static void CopyHeaders(HttpHeaders from, HttpContextBase to)
		{
			foreach (KeyValuePair<string, IEnumerable<string>> keyValuePair in from)
			{
				string key = keyValuePair.Key;
				foreach (string value in keyValuePair.Value)
				{
					to.Response.AppendHeader(key, value);
				}
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005414 File Offset: 0x00003614
		private static void AddHeaderToHttpRequestMessage(HttpRequestMessage httpRequestMessage, string headerName, string[] headerValues)
		{
			if (!httpRequestMessage.Headers.TryAddWithoutValidation(headerName, headerValues))
			{
				httpRequestMessage.Content.Headers.TryAddWithoutValidation(headerName, headerValues);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005464 File Offset: 0x00003664
		internal static Task ConvertResponse(HttpContextBase httpContextBase, HttpResponseMessage response, HttpRequestMessage request)
		{
			if (response == null)
			{
				HttpControllerHandler.CreateEmptyErrorResponse(httpContextBase.Response);
				return TaskHelpers.Completed();
			}
			HttpControllerHandler.CopyResponseStatusAndHeaders(httpContextBase, response);
			if (response.Headers.CacheControl == null)
			{
				httpContextBase.Response.Cache.SetCacheability(HttpCacheability.NoCache);
			}
			Task task = (response.Content == null) ? TaskHelpers.Completed() : HttpControllerHandler.WriteResponseContentAsync(httpContextBase, response, request);
			return task.Finally(delegate()
			{
				request.DisposeRequestResources();
				request.Dispose();
				response.Dispose();
			}, false);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005530 File Offset: 0x00003730
		internal static HttpRequestMessage ConvertRequest(HttpContextBase httpContextBase)
		{
			HttpRequestBase requestBase = httpContextBase.Request;
			HttpMethod httpMethod = HttpMethodHelper.GetHttpMethod(requestBase.HttpMethod);
			Uri url = requestBase.Url;
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(httpMethod, url);
			IHostBufferPolicySelector value = HttpControllerHandler._bufferPolicySelector.Value;
			Stream content = (value == null || value.UseBufferedInputStream(httpContextBase)) ? requestBase.InputStream : httpContextBase.ApplicationInstance.Request.GetBufferlessInputStream();
			httpRequestMessage.Content = new StreamContent(content);
			foreach (object obj in requestBase.Headers)
			{
				string text = (string)obj;
				string[] values = requestBase.Headers.GetValues(text);
				HttpControllerHandler.AddHeaderToHttpRequestMessage(httpRequestMessage, text, values);
			}
			httpRequestMessage.Properties.Add(HttpControllerHandler.HttpContextBaseKey, httpContextBase);
			httpRequestMessage.Properties.Add(HttpPropertyKeys.RetrieveClientCertificateDelegateKey, HttpControllerHandler._retrieveClientCertificate);
			httpRequestMessage.Properties.Add(HttpPropertyKeys.IsLocalKey, new Lazy<bool>(() => requestBase.IsLocal));
			httpRequestMessage.Properties.Add(HttpPropertyKeys.IncludeErrorDetailKey, new Lazy<bool>(() => !httpContextBase.IsCustomErrorEnabled));
			return httpRequestMessage;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000056C0 File Offset: 0x000038C0
		internal static void EnsureSuppressFormsAuthenticationRedirect(HttpContextBase httpContextBase)
		{
			if (httpContextBase.Response.StatusCode == 401)
			{
				HttpControllerHandler._suppressRedirectAction.Value(httpContextBase);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000056E4 File Offset: 0x000038E4
		internal static Task WriteResponseContentAsync(HttpContextBase httpContextBase, HttpResponseMessage response, HttpRequestMessage request)
		{
			HttpResponseBase response2 = httpContextBase.Response;
			HttpContent content = response.Content;
			long? contentLength = response.Content.Headers.ContentLength;
			HttpControllerHandler.CopyHeaders(response.Content.Headers, httpContextBase);
			bool flag = HttpControllerHandler._bufferPolicySelector.Value == null || HttpControllerHandler._bufferPolicySelector.Value.UseBufferedOutputStream(response);
			response2.BufferOutput = flag;
			if (!flag)
			{
				return HttpControllerHandler.WriteStreamedResponseContentAsync(response2, content);
			}
			return HttpControllerHandler.WriteBufferedResponseContentAsync(httpContextBase, content, request);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005778 File Offset: 0x00003978
		internal static Task WriteStreamedResponseContentAsync(HttpResponseBase httpResponseBase, HttpContent responseContent)
		{
			Task task = null;
			try
			{
				task = responseContent.CopyToAsync(httpResponseBase.OutputStream);
			}
			catch
			{
				HttpControllerHandler.AbortConnection(httpResponseBase);
				return TaskHelpers.Completed();
			}
			return task.Catch(delegate(CatchInfo info)
			{
				HttpControllerHandler.AbortConnection(httpResponseBase);
				return info.Handled();
			}, default(CancellationToken));
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005828 File Offset: 0x00003A28
		internal static Task WriteBufferedResponseContentAsync(HttpContextBase httpContextBase, HttpContent responseContent, HttpRequestMessage request)
		{
			HttpResponseBase response = httpContextBase.Response;
			Task task = null;
			try
			{
				task = responseContent.CopyToAsync(response.OutputStream);
			}
			catch (Exception exception)
			{
				task = TaskHelpers.FromError(exception);
			}
			return task.Catch(delegate(CatchInfo info)
			{
				Task task2 = HttpControllerHandler.CreateErrorResponseAsync(httpContextBase, responseContent, request, info.Exception);
				return info.Task(task2);
			}, default(CancellationToken));
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000058D0 File Offset: 0x00003AD0
		internal static Task CreateErrorResponseAsync(HttpContextBase httpContextBase, HttpContent responseContent, HttpRequestMessage request, Exception exception)
		{
			HttpResponseBase httpResponseBase = httpContextBase.Response;
			HttpResponseMessage errorResponse = null;
			HttpResponseException ex = exception as HttpResponseException;
			HttpControllerHandler.ClearContentAndHeaders(httpResponseBase);
			if (ex != null)
			{
				errorResponse = ex.Response;
			}
			else
			{
				try
				{
					MediaTypeHeaderValue contentType = responseContent.Headers.ContentType;
					string message = (contentType != null) ? Error.Format(SRResources.Serialize_Response_Failed_MediaType, new object[]
					{
						responseContent.GetType().Name,
						contentType
					}) : Error.Format(SRResources.Serialize_Response_Failed, new object[]
					{
						responseContent.GetType().Name
					});
					errorResponse = request.CreateErrorResponse(HttpStatusCode.InternalServerError, new InvalidOperationException(message, exception));
					errorResponse.StatusCode = HttpStatusCode.InternalServerError;
				}
				catch
				{
					HttpControllerHandler.CreateEmptyErrorResponse(httpResponseBase);
					return TaskHelpers.Completed();
				}
			}
			HttpControllerHandler.CopyResponseStatusAndHeaders(httpContextBase, errorResponse);
			if (errorResponse.Content == null)
			{
				errorResponse.Dispose();
				return TaskHelpers.Completed();
			}
			long? contentLength = errorResponse.Content.Headers.ContentLength;
			HttpControllerHandler.CopyHeaders(errorResponse.Content.Headers, httpContextBase);
			Task task = null;
			try
			{
				task = errorResponse.Content.CopyToAsync(httpResponseBase.OutputStream);
			}
			catch (Exception exception2)
			{
				task = TaskHelpers.FromError(exception2);
			}
			return task.Catch(delegate(CatchInfo info)
			{
				HttpControllerHandler.CreateEmptyErrorResponse(httpResponseBase);
				return info.Handled();
			}, default(CancellationToken)).Finally(delegate()
			{
				errorResponse.Dispose();
			}, false);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00005A9C File Offset: 0x00003C9C
		private static void CopyResponseStatusAndHeaders(HttpContextBase httpContextBase, HttpResponseMessage response)
		{
			HttpResponseBase response2 = httpContextBase.Response;
			response2.StatusCode = (int)response.StatusCode;
			response2.StatusDescription = response.ReasonPhrase;
			response2.TrySkipIisCustomErrors = true;
			HttpControllerHandler.EnsureSuppressFormsAuthenticationRedirect(httpContextBase);
			HttpControllerHandler.CopyHeaders(response.Headers, httpContextBase);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005AE1 File Offset: 0x00003CE1
		private static void ClearContentAndHeaders(HttpResponseBase httpResponseBase)
		{
			httpResponseBase.Clear();
			httpResponseBase.ClearHeaders();
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005AEF File Offset: 0x00003CEF
		private static void CreateEmptyErrorResponse(HttpResponseBase httpResponseBase)
		{
			HttpControllerHandler.ClearContentAndHeaders(httpResponseBase);
			httpResponseBase.StatusCode = 500;
			httpResponseBase.SuppressContent = true;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005B09 File Offset: 0x00003D09
		private static void AbortConnection(HttpResponseBase httpResponseBase)
		{
			httpResponseBase.Close();
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005B14 File Offset: 0x00003D14
		private static X509Certificate2 RetrieveClientCertificate(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			X509Certificate2 result = null;
			HttpContextBase httpContextBase;
			if (request.Properties.TryGetValue(HttpControllerHandler.HttpContextBaseKey, out httpContextBase) && httpContextBase.Request.ClientCertificate.Certificate != null && httpContextBase.Request.ClientCertificate.Certificate.Length > 0)
			{
				result = new X509Certificate2(httpContextBase.Request.ClientCertificate.Certificate);
			}
			return result;
		}

		// Token: 0x04000028 RID: 40
		internal static readonly string HttpContextBaseKey = "MS_HttpContext";

		// Token: 0x04000029 RID: 41
		private static readonly Lazy<Action<HttpContextBase>> _suppressRedirectAction = new Lazy<Action<HttpContextBase>>(delegate()
		{
			if (!SuppressFormsAuthRedirectModule.GetEnabled(WebConfigurationManager.AppSettings))
			{
				return delegate(HttpContextBase httpContext)
				{
				};
			}
			PropertyInfo property = typeof(HttpResponseBase).GetProperty(SuppressFormsAuthRedirectModule.SuppressFormsAuthenticationRedirectPropertyName, BindingFlags.Instance | BindingFlags.Public);
			if (property != null)
			{
				HttpControllerHandler.<>c__DisplayClass21 CS$<>8__locals1 = new HttpControllerHandler.<>c__DisplayClass21();
				HttpControllerHandler.<>c__DisplayClass21 CS$<>8__locals2 = CS$<>8__locals1;
				bool throwOnBindFailure = false;
				CS$<>8__locals2.setter = (Action<HttpResponseBase, bool>)Delegate.CreateDelegate(typeof(Action<HttpResponseBase, bool>), property.GetSetMethod(), throwOnBindFailure);
				return delegate(HttpContextBase httpContext)
				{
					CS$<>8__locals1.setter(httpContext.Response, true);
				};
			}
			return delegate(HttpContextBase httpContext)
			{
				SuppressFormsAuthRedirectModule.DisableAuthenticationRedirect(httpContext);
			};
		});

		// Token: 0x0400002A RID: 42
		private static readonly Lazy<HttpMessageInvoker> _server = new Lazy<HttpMessageInvoker>(delegate()
		{
			HttpServer handler = new HttpServer(GlobalConfiguration.Configuration, GlobalConfiguration.DefaultHandler);
			return new HttpMessageInvoker(handler);
		});

		// Token: 0x0400002B RID: 43
		private static readonly Lazy<IHostBufferPolicySelector> _bufferPolicySelector = new Lazy<IHostBufferPolicySelector>(() => GlobalConfiguration.Configuration.Services.GetHostBufferPolicySelector());

		// Token: 0x0400002C RID: 44
		private static readonly Func<HttpRequestMessage, X509Certificate2> _retrieveClientCertificate = new Func<HttpRequestMessage, X509Certificate2>(HttpControllerHandler.RetrieveClientCertificate);

		// Token: 0x0400002D RID: 45
		private IHttpRouteData _routeData;
	}
}
