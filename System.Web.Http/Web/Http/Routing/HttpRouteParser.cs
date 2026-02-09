using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing
{
	// Token: 0x02000078 RID: 120
	internal static class HttpRouteParser
	{
		// Token: 0x0600028C RID: 652 RVA: 0x0000B050 File Offset: 0x00009250
		private static string GetLiteral(string segmentLiteral)
		{
			string text = segmentLiteral.Replace("{{", string.Empty).Replace("}}", string.Empty);
			if (text.Contains("{") || text.Contains("}"))
			{
				return null;
			}
			return segmentLiteral.Replace("{{", "{").Replace("}}", "}");
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000B0B8 File Offset: 0x000092B8
		private static int IndexOfFirstOpenParameter(string segment, int startIndex)
		{
			for (;;)
			{
				startIndex = segment.IndexOf('{', startIndex);
				if (startIndex == -1)
				{
					break;
				}
				if (startIndex + 1 == segment.Length || (startIndex + 1 < segment.Length && segment[startIndex + 1] != '{'))
				{
					return startIndex;
				}
				startIndex += 2;
			}
			return -1;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B0F6 File Offset: 0x000092F6
		internal static bool IsSeparator(string s)
		{
			return string.Equals(s, "/", StringComparison.Ordinal);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000B104 File Offset: 0x00009304
		private static bool IsValidParameterName(string parameterName)
		{
			if (parameterName.Length == 0)
			{
				return false;
			}
			foreach (char c in parameterName)
			{
				if (c == '/' || c == '{' || c == '}')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000B146 File Offset: 0x00009346
		internal static bool IsInvalidRouteTemplate(string routeTemplate)
		{
			return routeTemplate.StartsWith("~", StringComparison.Ordinal) || routeTemplate.StartsWith("/", StringComparison.Ordinal) || routeTemplate.IndexOf('?') != -1;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000B174 File Offset: 0x00009374
		public static HttpParsedRoute Parse(string routeTemplate)
		{
			if (routeTemplate == null)
			{
				routeTemplate = string.Empty;
			}
			if (HttpRouteParser.IsInvalidRouteTemplate(routeTemplate))
			{
				throw Error.Argument("routeTemplate", SRResources.Route_InvalidRouteTemplate, new object[0]);
			}
			IList<string> list = HttpRouteParser.SplitUriToPathSegmentStrings(routeTemplate);
			Exception ex = HttpRouteParser.ValidateUriParts(list);
			if (ex != null)
			{
				throw ex;
			}
			IList<PathSegment> pathSegments = HttpRouteParser.SplitUriToPathSegments(list);
			return new HttpParsedRoute(pathSegments);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000B1CC File Offset: 0x000093CC
		private static IList<PathSubsegment> ParseUriSegment(string segment, out Exception exception)
		{
			int i = 0;
			List<PathSubsegment> list = new List<PathSubsegment>();
			while (i < segment.Length)
			{
				int num = HttpRouteParser.IndexOfFirstOpenParameter(segment, i);
				if (num == -1)
				{
					string literal = HttpRouteParser.GetLiteral(segment.Substring(i));
					if (literal == null)
					{
						exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, new object[]
						{
							segment
						});
						return null;
					}
					if (literal.Length > 0)
					{
						list.Add(new PathLiteralSubsegment(literal));
						break;
					}
					break;
				}
				else
				{
					int num2 = segment.IndexOf('}', num + 1);
					if (num2 == -1)
					{
						exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, new object[]
						{
							segment
						});
						return null;
					}
					string literal2 = HttpRouteParser.GetLiteral(segment.Substring(i, num - i));
					if (literal2 == null)
					{
						exception = Error.Argument("routeTemplate", SRResources.Route_MismatchedParameter, new object[]
						{
							segment
						});
						return null;
					}
					if (literal2.Length > 0)
					{
						list.Add(new PathLiteralSubsegment(literal2));
					}
					string parameterName = segment.Substring(num + 1, num2 - num - 1);
					list.Add(new PathParameterSubsegment(parameterName));
					i = num2 + 1;
				}
			}
			exception = null;
			return list;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000B2F8 File Offset: 0x000094F8
		private static IList<PathSegment> SplitUriToPathSegments(IList<string> uriParts)
		{
			List<PathSegment> list = new List<PathSegment>();
			foreach (string text in uriParts)
			{
				bool flag = HttpRouteParser.IsSeparator(text);
				if (flag)
				{
					list.Add(new PathSeparatorSegment());
				}
				else
				{
					Exception ex;
					IList<PathSubsegment> subsegments = HttpRouteParser.ParseUriSegment(text, out ex);
					list.Add(new PathContentSegment(subsegments));
				}
			}
			return list;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000B374 File Offset: 0x00009574
		internal static IList<string> SplitUriToPathSegmentStrings(string uri)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(uri))
			{
				return list;
			}
			int i = 0;
			while (i < uri.Length)
			{
				int num = uri.IndexOf('/', i);
				if (num == -1)
				{
					string text = uri.Substring(i);
					if (text.Length > 0)
					{
						list.Add(text);
						break;
					}
					break;
				}
				else
				{
					string text2 = uri.Substring(i, num - i);
					if (text2.Length > 0)
					{
						list.Add(text2);
					}
					list.Add("/");
					i = num + 1;
				}
			}
			return list;
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000B40C File Offset: 0x0000960C
		private static Exception ValidateUriParts(IList<string> pathSegments)
		{
			HashSet<string> usedParameterNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			bool? flag = null;
			bool flag2 = false;
			foreach (string text in pathSegments)
			{
				if (flag2)
				{
					return Error.Argument("routeTemplate", SRResources.Route_CatchAllMustBeLast, new object[]
					{
						"routeTemplate"
					});
				}
				bool flag3;
				if (flag == null)
				{
					flag = new bool?(HttpRouteParser.IsSeparator(text));
					flag3 = flag.Value;
				}
				else
				{
					flag3 = HttpRouteParser.IsSeparator(text);
					if (flag3 && flag.Value)
					{
						return Error.Argument("routeTemplate", SRResources.Route_CannotHaveConsecutiveSeparators, new object[0]);
					}
					flag = new bool?(flag3);
				}
				if (!flag3)
				{
					Exception ex;
					IList<PathSubsegment> list = HttpRouteParser.ParseUriSegment(text, out ex);
					if (ex != null)
					{
						return ex;
					}
					ex = HttpRouteParser.ValidateUriSegment(list, usedParameterNames);
					if (ex != null)
					{
						return ex;
					}
					flag2 = list.Any((PathSubsegment seg) => seg is PathParameterSubsegment && ((PathParameterSubsegment)seg).IsCatchAll);
				}
			}
			return null;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000B544 File Offset: 0x00009744
		private static Exception ValidateUriSegment(IList<PathSubsegment> pathSubsegments, HashSet<string> usedParameterNames)
		{
			bool flag = false;
			Type left = null;
			foreach (PathSubsegment pathSubsegment in pathSubsegments)
			{
				if (left != null && left == pathSubsegment.GetType())
				{
					return Error.Argument("routeTemplate", SRResources.Route_CannotHaveConsecutiveParameters, new object[0]);
				}
				left = pathSubsegment.GetType();
				if (!(pathSubsegment is PathLiteralSubsegment))
				{
					PathParameterSubsegment pathParameterSubsegment = pathSubsegment as PathParameterSubsegment;
					if (pathParameterSubsegment != null)
					{
						string parameterName = pathParameterSubsegment.ParameterName;
						if (pathParameterSubsegment.IsCatchAll)
						{
							flag = true;
						}
						if (!HttpRouteParser.IsValidParameterName(parameterName))
						{
							return Error.Argument("routeTemplate", SRResources.Route_InvalidParameterName, new object[]
							{
								parameterName
							});
						}
						if (usedParameterNames.Contains(parameterName))
						{
							return Error.Argument("routeTemplate", SRResources.Route_RepeatedParameter, new object[]
							{
								parameterName
							});
						}
						usedParameterNames.Add(parameterName);
					}
				}
			}
			if (flag && pathSubsegments.Count != 1)
			{
				return Error.Argument("routeTemplate", SRResources.Route_CannotHaveCatchAllInMultiSegment, new object[0]);
			}
			return null;
		}
	}
}
