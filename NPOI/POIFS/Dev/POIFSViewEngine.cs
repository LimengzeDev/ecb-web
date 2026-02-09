using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.FileSystem;

namespace NPOI.POIFS.Dev
{
	// Token: 0x020002DA RID: 730
	public class POIFSViewEngine
	{
		// Token: 0x06001C2F RID: 7215 RVA: 0x0006328C File Offset: 0x0006148C
		public static IList InspectViewable(object viewable, bool drilldown, int indentLevel, string indentString)
		{
			IList list = new ArrayList();
			if (viewable is DictionaryEntry)
			{
				POIFSViewEngine.ProcessViewable(((DictionaryEntry)viewable).Value, drilldown, indentLevel, indentString, list);
			}
			else if (viewable is POIFSViewable)
			{
				POIFSViewEngine.ProcessViewable(viewable, drilldown, indentLevel, indentString, list);
			}
			else
			{
				list.Add(POIFSViewEngine.Indent(indentLevel, indentString, viewable.ToString()));
			}
			return list;
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000632EC File Offset: 0x000614EC
		internal static void ProcessViewable(object viewable, bool drilldown, int indentLevel, string indentString, IList objects)
		{
			POIFSViewable poifsviewable = (POIFSViewable)viewable;
			objects.Add(POIFSViewEngine.Indent(indentLevel, indentString, poifsviewable.ShortDescription));
			if (drilldown)
			{
				if (poifsviewable is POIFSDocument)
				{
					((ArrayList)objects).AddRange(POIFSViewEngine.InspectViewable("POIFSDocument content is too long so ignored", drilldown, indentLevel + 1, indentString));
					return;
				}
				if (poifsviewable.PreferArray)
				{
					Array viewableArray = poifsviewable.ViewableArray;
					for (int i = 0; i < viewableArray.Length; i++)
					{
						((ArrayList)objects).AddRange(POIFSViewEngine.InspectViewable(viewableArray.GetValue(i), drilldown, indentLevel + 1, indentString));
					}
					return;
				}
				IEnumerator viewableIterator = poifsviewable.ViewableIterator;
				while (viewableIterator.MoveNext())
				{
					object viewable2 = viewableIterator.Current;
					((ArrayList)objects).AddRange(POIFSViewEngine.InspectViewable(viewable2, drilldown, indentLevel + 1, indentString));
				}
			}
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x000633AC File Offset: 0x000615AC
		private static string Indent(int indentLevel, string indentString, string data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			for (int i = 0; i < indentLevel; i++)
			{
				stringBuilder2.Append(indentString);
			}
			string result;
			using (StringReader stringReader = new StringReader(data))
			{
				for (string value = stringReader.ReadLine(); value != null; value = stringReader.ReadLine())
				{
					stringBuilder.Append(stringBuilder2).Append(value).Append(Environment.NewLine);
				}
				result = stringBuilder.ToString();
			}
			return result;
		}
	}
}
