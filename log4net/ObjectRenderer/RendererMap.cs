using System;
using System.Collections;
using System.Globalization;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000BC RID: 188
	public class RendererMap
	{
		// Token: 0x06000554 RID: 1364 RVA: 0x000154D3 File Offset: 0x000144D3
		public RendererMap()
		{
			this.m_map = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000154FC File Offset: 0x000144FC
		public string FindAndRender(object obj)
		{
			string text = obj as string;
			string result;
			if (text != null)
			{
				result = text;
			}
			else
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				this.FindAndRender(obj, stringWriter);
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001553C File Offset: 0x0001453C
		public void FindAndRender(object obj, TextWriter writer)
		{
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				string text = obj as string;
				if (text != null)
				{
					writer.Write(text);
				}
				else
				{
					try
					{
						this.Get(obj.GetType()).RenderObject(this, obj, writer);
					}
					catch (Exception ex)
					{
						LogLog.Error(RendererMap.declaringType, "Exception while rendering object of type [" + obj.GetType().FullName + "]", ex);
						string str = "";
						if (obj != null && obj.GetType() != null)
						{
							str = obj.GetType().FullName;
						}
						writer.Write("<log4net.Error>Exception rendering object type [" + str + "]");
						if (ex != null)
						{
							string str2 = null;
							try
							{
								str2 = ex.ToString();
							}
							catch
							{
							}
							writer.Write("<stackTrace>" + str2 + "</stackTrace>");
						}
						writer.Write("</log4net.Error>");
					}
				}
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001567C File Offset: 0x0001467C
		public IObjectRenderer Get(object obj)
		{
			IObjectRenderer result;
			if (obj == null)
			{
				result = null;
			}
			else
			{
				result = this.Get(obj.GetType());
			}
			return result;
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000156AC File Offset: 0x000146AC
		public IObjectRenderer Get(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_cache[type];
			if (objectRenderer == null)
			{
				Type type2 = type;
				while (type2 != null)
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						break;
					}
					type2 = type2.BaseType;
				}
				if (objectRenderer == null)
				{
					objectRenderer = RendererMap.s_defaultRenderer;
				}
				this.m_cache[type] = objectRenderer;
			}
			return objectRenderer;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00015748 File Offset: 0x00014748
		private IObjectRenderer SearchTypeAndInterfaces(Type type)
		{
			IObjectRenderer objectRenderer = (IObjectRenderer)this.m_map[type];
			IObjectRenderer result;
			if (objectRenderer != null)
			{
				result = objectRenderer;
			}
			else
			{
				foreach (Type type2 in type.GetInterfaces())
				{
					objectRenderer = this.SearchTypeAndInterfaces(type2);
					if (objectRenderer != null)
					{
						return objectRenderer;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x000157BC File Offset: 0x000147BC
		public IObjectRenderer DefaultRenderer
		{
			get
			{
				return RendererMap.s_defaultRenderer;
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000157D3 File Offset: 0x000147D3
		public void Clear()
		{
			this.m_map.Clear();
			this.m_cache.Clear();
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000157F0 File Offset: 0x000147F0
		public void Put(Type typeToRender, IObjectRenderer renderer)
		{
			this.m_cache.Clear();
			if (typeToRender == null)
			{
				throw new ArgumentNullException("typeToRender");
			}
			if (renderer == null)
			{
				throw new ArgumentNullException("renderer");
			}
			this.m_map[typeToRender] = renderer;
		}

		// Token: 0x04000236 RID: 566
		private static readonly Type declaringType = typeof(RendererMap);

		// Token: 0x04000237 RID: 567
		private Hashtable m_map;

		// Token: 0x04000238 RID: 568
		private Hashtable m_cache = new Hashtable();

		// Token: 0x04000239 RID: 569
		private static IObjectRenderer s_defaultRenderer = new DefaultRenderer();
	}
}
