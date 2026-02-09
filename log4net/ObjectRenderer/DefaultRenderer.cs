using System;
using System.Collections;
using System.IO;
using log4net.Util;

namespace log4net.ObjectRenderer
{
	// Token: 0x020000BB RID: 187
	public sealed class DefaultRenderer : IObjectRenderer
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x00015248 File Offset: 0x00014248
		public void RenderObject(RendererMap rendererMap, object obj, TextWriter writer)
		{
			if (rendererMap == null)
			{
				throw new ArgumentNullException("rendererMap");
			}
			if (obj == null)
			{
				writer.Write(SystemInfo.NullText);
			}
			else
			{
				Array array = obj as Array;
				if (array != null)
				{
					this.RenderArray(rendererMap, array, writer);
				}
				else
				{
					IEnumerable enumerable = obj as IEnumerable;
					if (enumerable != null)
					{
						ICollection collection = obj as ICollection;
						if (collection != null && collection.Count == 0)
						{
							writer.Write("{}");
						}
						else
						{
							IDictionary dictionary = obj as IDictionary;
							if (dictionary != null)
							{
								this.RenderEnumerator(rendererMap, dictionary.GetEnumerator(), writer);
							}
							else
							{
								this.RenderEnumerator(rendererMap, enumerable.GetEnumerator(), writer);
							}
						}
					}
					else
					{
						IEnumerator enumerator = obj as IEnumerator;
						if (enumerator != null)
						{
							this.RenderEnumerator(rendererMap, enumerator, writer);
						}
						else if (obj is DictionaryEntry)
						{
							this.RenderDictionaryEntry(rendererMap, (DictionaryEntry)obj, writer);
						}
						else
						{
							string text = obj.ToString();
							writer.Write((text == null) ? SystemInfo.NullText : text);
						}
					}
				}
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001538C File Offset: 0x0001438C
		private void RenderArray(RendererMap rendererMap, Array array, TextWriter writer)
		{
			if (array.Rank != 1)
			{
				writer.Write(array.ToString());
			}
			else
			{
				writer.Write(array.GetType().Name + " {");
				int length = array.Length;
				if (length > 0)
				{
					rendererMap.FindAndRender(array.GetValue(0), writer);
					for (int i = 1; i < length; i++)
					{
						writer.Write(", ");
						rendererMap.FindAndRender(array.GetValue(i), writer);
					}
				}
				writer.Write("}");
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00015434 File Offset: 0x00014434
		private void RenderEnumerator(RendererMap rendererMap, IEnumerator enumerator, TextWriter writer)
		{
			writer.Write("{");
			if (enumerator != null && enumerator.MoveNext())
			{
				rendererMap.FindAndRender(enumerator.Current, writer);
				while (enumerator.MoveNext())
				{
					writer.Write(", ");
					rendererMap.FindAndRender(enumerator.Current, writer);
				}
			}
			writer.Write("}");
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000154A6 File Offset: 0x000144A6
		private void RenderDictionaryEntry(RendererMap rendererMap, DictionaryEntry entry, TextWriter writer)
		{
			rendererMap.FindAndRender(entry.Key, writer);
			writer.Write("=");
			rendererMap.FindAndRender(entry.Value, writer);
		}
	}
}
