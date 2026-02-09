using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http
{
	// Token: 0x02000049 RID: 73
	public class HttpRouteCollection : ICollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable, IDisposable
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00007E9B File Offset: 0x0000609B
		public HttpRouteCollection() : this("/")
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00007EA8 File Offset: 0x000060A8
		public HttpRouteCollection(string virtualPathRoot)
		{
			if (virtualPathRoot == null)
			{
				throw Error.ArgumentNull("virtualPathRoot");
			}
			Uri uri = new Uri(HttpRouteCollection._referenceBaseAddress, virtualPathRoot);
			this._virtualPathRoot = uri.AbsolutePath;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00007EFC File Offset: 0x000060FC
		public virtual string VirtualPathRoot
		{
			get
			{
				return this._virtualPathRoot;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00007F04 File Offset: 0x00006104
		public virtual int Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00007F11 File Offset: 0x00006111
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004E RID: 78
		public virtual IHttpRoute this[int index]
		{
			get
			{
				return this._collection[index];
			}
		}

		// Token: 0x1700004F RID: 79
		public virtual IHttpRoute this[string name]
		{
			get
			{
				return this._dictionary[name];
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00007F30 File Offset: 0x00006130
		public virtual IHttpRouteData GetRouteData(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			foreach (IHttpRoute httpRoute in this._collection)
			{
				IHttpRouteData routeData = httpRoute.GetRouteData(this._virtualPathRoot, request);
				if (routeData != null)
				{
					return routeData;
				}
			}
			return null;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00007F9C File Offset: 0x0000619C
		public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, string name, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute httpRoute;
			if (!this._dictionary.TryGetValue(name, out httpRoute))
			{
				throw Error.Argument("name", SRResources.RouteCollection_NameNotFound, new object[]
				{
					name
				});
			}
			IHttpVirtualPathData virtualPath = httpRoute.GetVirtualPath(request, values);
			if (virtualPath == null)
			{
				return null;
			}
			string text = this._virtualPathRoot;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return new HttpVirtualPathData(virtualPath.Route, text + virtualPath.VirtualPath);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00008038 File Offset: 0x00006238
		public IHttpRoute CreateRoute(string routeTemplate, object defaults, object constraints)
		{
			IDictionary<string, object> dataTokens = new Dictionary<string, object>();
			HttpMessageHandler handler = null;
			return this.CreateRoute(routeTemplate, new HttpRouteValueDictionary(defaults), new HttpRouteValueDictionary(constraints), dataTokens, handler);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00008064 File Offset: 0x00006264
		public IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens)
		{
			HttpMessageHandler handler = null;
			return this.CreateRoute(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00008080 File Offset: 0x00006280
		public virtual IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
		{
			HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary constraints2 = new HttpRouteValueDictionary(constraints);
			HttpRouteValueDictionary dataTokens2 = new HttpRouteValueDictionary(dataTokens);
			return new HttpRoute(routeTemplate, defaults2, constraints2, dataTokens2, handler);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000080B0 File Offset: 0x000062B0
		void ICollection<IHttpRoute>.Add(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[]
			{
				typeof(HttpRouteCollection).Name
			});
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000080E1 File Offset: 0x000062E1
		public virtual void Add(string name, IHttpRoute route)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			this._dictionary.Add(name, route);
			this._collection.Add(route);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00008118 File Offset: 0x00006318
		public virtual void Clear()
		{
			this._dictionary.Clear();
			this._collection.Clear();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00008130 File Offset: 0x00006330
		public virtual bool Contains(IHttpRoute item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			return this._collection.Contains(item);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000814C File Offset: 0x0000634C
		public virtual bool ContainsKey(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			return this._dictionary.ContainsKey(name);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00008168 File Offset: 0x00006368
		public virtual void CopyTo(IHttpRoute[] array, int arrayIndex)
		{
			this._collection.CopyTo(array, arrayIndex);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00008177 File Offset: 0x00006377
		public virtual void CopyTo(KeyValuePair<string, IHttpRoute>[] array, int arrayIndex)
		{
			this._dictionary.CopyTo(array, arrayIndex);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00008188 File Offset: 0x00006388
		public virtual void Insert(int index, string name, IHttpRoute value)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			if (this._collection[index] != null)
			{
				this._dictionary.Add(name, value);
				this._collection.Insert(index, value);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000081DC File Offset: 0x000063DC
		bool ICollection<IHttpRoute>.Remove(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[]
			{
				typeof(HttpRouteCollection).Name
			});
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008210 File Offset: 0x00006410
		public virtual bool Remove(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute item;
			if (this._dictionary.TryGetValue(name, out item))
			{
				bool result = this._dictionary.Remove(name);
				this._collection.Remove(item);
				return result;
			}
			return false;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008258 File Offset: 0x00006458
		public virtual IEnumerator<IHttpRoute> GetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00008265 File Offset: 0x00006465
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.OnGetEnumerator();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000826D File Offset: 0x0000646D
		protected virtual IEnumerator OnGetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000827A File Offset: 0x0000647A
		public virtual bool TryGetValue(string name, out IHttpRoute route)
		{
			return this._dictionary.TryGetValue(name, out route);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00008289 File Offset: 0x00006489
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00008298 File Offset: 0x00006498
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
			}
		}

		// Token: 0x0400007A RID: 122
		private static readonly Uri _referenceBaseAddress = new Uri("http://localhost");

		// Token: 0x0400007B RID: 123
		private readonly string _virtualPathRoot;

		// Token: 0x0400007C RID: 124
		private readonly Collection<IHttpRoute> _collection = new Collection<IHttpRoute>();

		// Token: 0x0400007D RID: 125
		private readonly IDictionary<string, IHttpRoute> _dictionary = new Dictionary<string, IHttpRoute>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400007E RID: 126
		private bool _disposed;
	}
}
