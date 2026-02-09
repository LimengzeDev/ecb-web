using System;
using System.Collections.Generic;
using System.IO;

namespace System.Web.UI
{
	// Token: 0x020002F4 RID: 756
	public abstract class RenderTraceListener
	{
		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x0600230C RID: 8972 RVA: 0x00072201 File Offset: 0x00070401
		public static IList<Func<RenderTraceListener>> ListenerFactories
		{
			get
			{
				if (RenderTraceListener._factories == null)
				{
					RenderTraceListener._factories = new List<Func<RenderTraceListener>>();
				}
				return RenderTraceListener._factories;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x0600230D RID: 8973 RVA: 0x0007221C File Offset: 0x0007041C
		internal static RenderTraceListener CurrentListeners
		{
			get
			{
				if (RenderTraceListener._factories != null && HttpContext.Current != null)
				{
					RenderTraceListener renderTraceListener = HttpContext.Current.Items[typeof(RenderTraceListener)] as RenderTraceListener;
					if (renderTraceListener == null)
					{
						renderTraceListener = RenderTraceListener.CreateListener(HttpContext.Current);
						HttpContext.Current.Items[typeof(RenderTraceListener)] = renderTraceListener;
					}
					return renderTraceListener;
				}
				return RenderTraceListener._nullListener;
			}
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x00072288 File Offset: 0x00070488
		private static RenderTraceListener CreateListener(HttpContext context)
		{
			List<RenderTraceListener> list = new List<RenderTraceListener>();
			foreach (Func<RenderTraceListener> func in RenderTraceListener._factories)
			{
				RenderTraceListener renderTraceListener = func();
				if (renderTraceListener != null)
				{
					list.Add(renderTraceListener);
				}
			}
			RenderTraceListener.RenderTraceListenerList renderTraceListenerList = new RenderTraceListener.RenderTraceListenerList(list);
			renderTraceListenerList.Initialize(context);
			return renderTraceListenerList;
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void Initialize(HttpContext context)
		{
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void SetTraceData(object tracedObject, object traceDataKey, object traceDataValue)
		{
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void ShareTraceData(object source, object destination)
		{
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void BeginRendering(TextWriter writer, object renderedObject)
		{
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void EndRendering(TextWriter writer, object renderedObject)
		{
		}

		// Token: 0x04001C98 RID: 7320
		private static readonly RenderTraceListener _nullListener = new RenderTraceListener.NullRenderTraceListener();

		// Token: 0x04001C99 RID: 7321
		private static List<Func<RenderTraceListener>> _factories;

		// Token: 0x02000985 RID: 2437
		private sealed class NullRenderTraceListener : RenderTraceListener
		{
		}

		// Token: 0x02000986 RID: 2438
		private sealed class RenderTraceListenerList : RenderTraceListener
		{
			// Token: 0x06006A45 RID: 27205 RVA: 0x0017B6EC File Offset: 0x001798EC
			internal RenderTraceListenerList(List<RenderTraceListener> listeners)
			{
				this._listeners = listeners;
			}

			// Token: 0x06006A46 RID: 27206 RVA: 0x0017B6FC File Offset: 0x001798FC
			public override void Initialize(HttpContext context)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.Initialize(context);
				}
			}

			// Token: 0x06006A47 RID: 27207 RVA: 0x0017B750 File Offset: 0x00179950
			public override void SetTraceData(object tracedObject, object traceDataKey, object traceDataValue)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.SetTraceData(tracedObject, traceDataKey, traceDataValue);
				}
			}

			// Token: 0x06006A48 RID: 27208 RVA: 0x0017B7A8 File Offset: 0x001799A8
			public override void ShareTraceData(object source, object destination)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.ShareTraceData(source, destination);
				}
			}

			// Token: 0x06006A49 RID: 27209 RVA: 0x0017B7FC File Offset: 0x001799FC
			public override void BeginRendering(TextWriter writer, object renderedObject)
			{
				foreach (RenderTraceListener renderTraceListener in this._listeners)
				{
					renderTraceListener.BeginRendering(writer, renderedObject);
				}
			}

			// Token: 0x06006A4A RID: 27210 RVA: 0x0017B850 File Offset: 0x00179A50
			public override void EndRendering(TextWriter writer, object renderedObject)
			{
				for (int i = this._listeners.Count - 1; i >= 0; i--)
				{
					this._listeners[i].EndRendering(writer, renderedObject);
				}
			}

			// Token: 0x040038BB RID: 14523
			private readonly List<RenderTraceListener> _listeners;
		}
	}
}
