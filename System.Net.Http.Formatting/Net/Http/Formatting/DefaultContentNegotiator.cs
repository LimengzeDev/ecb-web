using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	// Token: 0x02000037 RID: 55
	public class DefaultContentNegotiator : IContentNegotiator
	{
		// Token: 0x060001C0 RID: 448 RVA: 0x00007B35 File Offset: 0x00005D35
		public DefaultContentNegotiator() : this(false)
		{
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007B3E File Offset: 0x00005D3E
		public DefaultContentNegotiator(bool excludeMatchOnTypeOnly)
		{
			this.ExcludeMatchOnTypeOnly = excludeMatchOnTypeOnly;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00007B4D File Offset: 0x00005D4D
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00007B55 File Offset: 0x00005D55
		public bool ExcludeMatchOnTypeOnly { get; private set; }

		// Token: 0x060001C4 RID: 452 RVA: 0x00007B60 File Offset: 0x00005D60
		public virtual ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatters == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			if (!formatters.Any<MediaTypeFormatter>())
			{
				return null;
			}
			Collection<MediaTypeFormatterMatch> matches = this.ComputeFormatterMatches(type, request, formatters);
			MediaTypeFormatterMatch mediaTypeFormatterMatch = this.SelectResponseMediaTypeFormatter(matches);
			if (mediaTypeFormatterMatch != null)
			{
				Encoding encoding = this.SelectResponseCharacterEncoding(request, mediaTypeFormatterMatch.Formatter);
				if (encoding != null)
				{
					mediaTypeFormatterMatch.MediaType.CharSet = encoding.WebName;
				}
				MediaTypeHeaderValue mediaType = mediaTypeFormatterMatch.MediaType;
				MediaTypeFormatter perRequestFormatterInstance = mediaTypeFormatterMatch.Formatter.GetPerRequestFormatterInstance(type, request, mediaType);
				return new ContentNegotiationResult(perRequestFormatterInstance, mediaType);
			}
			return null;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007C00 File Offset: 0x00005E00
		protected virtual Collection<MediaTypeFormatterMatch> ComputeFormatterMatches(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatters == null)
			{
				throw Error.ArgumentNull("formatters");
			}
			IEnumerable<MediaTypeWithQualityHeaderValue> enumerable = null;
			Collection<MediaTypeFormatterMatch> collection = new Collection<MediaTypeFormatterMatch>();
			foreach (MediaTypeFormatter mediaTypeFormatter in formatters)
			{
				if (mediaTypeFormatter.CanWriteType(type))
				{
					MediaTypeFormatterMatch item;
					if ((item = this.MatchMediaTypeMapping(request, mediaTypeFormatter)) != null)
					{
						collection.Add(item);
					}
					else
					{
						if (enumerable == null)
						{
							enumerable = this.SortMediaTypeWithQualityHeaderValuesByQFactor(request.Headers.Accept);
						}
						if ((item = this.MatchAcceptHeader(enumerable, mediaTypeFormatter)) != null)
						{
							collection.Add(item);
						}
						else if ((item = this.MatchRequestMediaType(request, mediaTypeFormatter)) != null)
						{
							collection.Add(item);
						}
						else if ((item = this.MatchType(type, mediaTypeFormatter)) != null)
						{
							collection.Add(item);
						}
					}
				}
			}
			return collection;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00007CF4 File Offset: 0x00005EF4
		protected virtual MediaTypeFormatterMatch SelectResponseMediaTypeFormatter(ICollection<MediaTypeFormatterMatch> matches)
		{
			if (matches == null)
			{
				throw Error.ArgumentNull("matches");
			}
			MediaTypeFormatterMatch mediaTypeFormatterMatch = null;
			MediaTypeFormatterMatch mediaTypeFormatterMatch2 = null;
			MediaTypeFormatterMatch mediaTypeFormatterMatch3 = null;
			MediaTypeFormatterMatch mediaTypeFormatterMatch4 = null;
			MediaTypeFormatterMatch mediaTypeFormatterMatch5 = null;
			MediaTypeFormatterMatch mediaTypeFormatterMatch6 = null;
			foreach (MediaTypeFormatterMatch mediaTypeFormatterMatch7 in matches)
			{
				switch (mediaTypeFormatterMatch7.Ranking)
				{
				case MediaTypeFormatterMatchRanking.MatchOnCanWriteType:
					if (mediaTypeFormatterMatch == null)
					{
						mediaTypeFormatterMatch = mediaTypeFormatterMatch7;
					}
					break;
				case MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderLiteral:
					mediaTypeFormatterMatch2 = this.UpdateBestMatch(mediaTypeFormatterMatch2, mediaTypeFormatterMatch7);
					break;
				case MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderSubtypeMediaRange:
					mediaTypeFormatterMatch3 = this.UpdateBestMatch(mediaTypeFormatterMatch3, mediaTypeFormatterMatch7);
					break;
				case MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderAllMediaRange:
					mediaTypeFormatterMatch4 = this.UpdateBestMatch(mediaTypeFormatterMatch4, mediaTypeFormatterMatch7);
					break;
				case MediaTypeFormatterMatchRanking.MatchOnRequestWithMediaTypeMapping:
					mediaTypeFormatterMatch5 = this.UpdateBestMatch(mediaTypeFormatterMatch5, mediaTypeFormatterMatch7);
					break;
				case MediaTypeFormatterMatchRanking.MatchOnRequestMediaType:
					if (mediaTypeFormatterMatch6 == null)
					{
						mediaTypeFormatterMatch6 = mediaTypeFormatterMatch7;
					}
					break;
				}
			}
			if (mediaTypeFormatterMatch5 != null)
			{
				MediaTypeFormatterMatch mediaTypeFormatterMatch8 = mediaTypeFormatterMatch5;
				mediaTypeFormatterMatch8 = this.UpdateBestMatch(mediaTypeFormatterMatch8, mediaTypeFormatterMatch2);
				mediaTypeFormatterMatch8 = this.UpdateBestMatch(mediaTypeFormatterMatch8, mediaTypeFormatterMatch3);
				mediaTypeFormatterMatch8 = this.UpdateBestMatch(mediaTypeFormatterMatch8, mediaTypeFormatterMatch4);
				if (mediaTypeFormatterMatch8 != mediaTypeFormatterMatch5)
				{
					mediaTypeFormatterMatch5 = null;
				}
			}
			MediaTypeFormatterMatch mediaTypeFormatterMatch9 = null;
			if (mediaTypeFormatterMatch5 != null)
			{
				mediaTypeFormatterMatch9 = mediaTypeFormatterMatch5;
			}
			else if (mediaTypeFormatterMatch2 != null || mediaTypeFormatterMatch3 != null || mediaTypeFormatterMatch4 != null)
			{
				mediaTypeFormatterMatch9 = this.UpdateBestMatch(mediaTypeFormatterMatch9, mediaTypeFormatterMatch2);
				mediaTypeFormatterMatch9 = this.UpdateBestMatch(mediaTypeFormatterMatch9, mediaTypeFormatterMatch3);
				mediaTypeFormatterMatch9 = this.UpdateBestMatch(mediaTypeFormatterMatch9, mediaTypeFormatterMatch4);
			}
			else if (mediaTypeFormatterMatch6 != null)
			{
				mediaTypeFormatterMatch9 = mediaTypeFormatterMatch6;
			}
			else if (mediaTypeFormatterMatch != null)
			{
				mediaTypeFormatterMatch9 = mediaTypeFormatterMatch;
			}
			return mediaTypeFormatterMatch9;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007E44 File Offset: 0x00006044
		protected virtual Encoding SelectResponseCharacterEncoding(HttpRequestMessage request, MediaTypeFormatter formatter)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			if (formatter.SupportedEncodings.Count > 0)
			{
				IEnumerable<StringWithQualityHeaderValue> enumerable = this.SortStringWithQualityHeaderValuesByQFactor(request.Headers.AcceptCharset);
				foreach (StringWithQualityHeaderValue stringWithQualityHeaderValue in enumerable)
				{
					foreach (Encoding encoding in formatter.SupportedEncodings)
					{
						if (encoding != null)
						{
							double? quality = stringWithQualityHeaderValue.Quality;
							if ((quality.GetValueOrDefault() != 0.0 || quality == null) && (stringWithQualityHeaderValue.Value.Equals(encoding.WebName, StringComparison.OrdinalIgnoreCase) || stringWithQualityHeaderValue.Value.Equals("*", StringComparison.OrdinalIgnoreCase)))
							{
								return encoding;
							}
						}
					}
				}
				return formatter.SelectCharacterEncoding((request.Content != null) ? request.Content.Headers : null);
			}
			return null;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007F84 File Offset: 0x00006184
		protected virtual MediaTypeFormatterMatch MatchMediaTypeMapping(HttpRequestMessage request, MediaTypeFormatter formatter)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			foreach (MediaTypeMapping mediaTypeMapping in formatter.MediaTypeMappings)
			{
				double value;
				if (mediaTypeMapping != null && (value = mediaTypeMapping.TryMatchMediaType(request)) > 0.0)
				{
					return new MediaTypeFormatterMatch(formatter, mediaTypeMapping.MediaType, new double?(value), MediaTypeFormatterMatchRanking.MatchOnRequestWithMediaTypeMapping);
				}
			}
			return null;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00008018 File Offset: 0x00006218
		protected virtual MediaTypeFormatterMatch MatchAcceptHeader(IEnumerable<MediaTypeWithQualityHeaderValue> sortedAcceptValues, MediaTypeFormatter formatter)
		{
			if (sortedAcceptValues == null)
			{
				throw Error.ArgumentNull("sortedAcceptValues");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			foreach (MediaTypeWithQualityHeaderValue mediaTypeWithQualityHeaderValue in sortedAcceptValues)
			{
				foreach (MediaTypeHeaderValue mediaTypeHeaderValue in formatter.SupportedMediaTypes)
				{
					if (mediaTypeHeaderValue != null)
					{
						double? quality = mediaTypeWithQualityHeaderValue.Quality;
						MediaTypeHeaderValueRange mediaTypeHeaderValueRange;
						if ((quality.GetValueOrDefault() != 0.0 || quality == null) && mediaTypeHeaderValue.IsSubsetOf(mediaTypeWithQualityHeaderValue, out mediaTypeHeaderValueRange))
						{
							MediaTypeFormatterMatchRanking ranking;
							switch (mediaTypeHeaderValueRange)
							{
							case MediaTypeHeaderValueRange.SubtypeMediaRange:
								ranking = MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderSubtypeMediaRange;
								break;
							case MediaTypeHeaderValueRange.AllMediaRange:
								ranking = MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderAllMediaRange;
								break;
							default:
								ranking = MediaTypeFormatterMatchRanking.MatchOnRequestAcceptHeaderLiteral;
								break;
							}
							return new MediaTypeFormatterMatch(formatter, mediaTypeHeaderValue, mediaTypeWithQualityHeaderValue.Quality, ranking);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00008128 File Offset: 0x00006328
		protected virtual MediaTypeFormatterMatch MatchRequestMediaType(HttpRequestMessage request, MediaTypeFormatter formatter)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			if (request.Content != null)
			{
				MediaTypeHeaderValue contentType = request.Content.Headers.ContentType;
				if (contentType != null)
				{
					foreach (MediaTypeHeaderValue mediaTypeHeaderValue in formatter.SupportedMediaTypes)
					{
						if (mediaTypeHeaderValue != null && mediaTypeHeaderValue.IsSubsetOf(contentType))
						{
							return new MediaTypeFormatterMatch(formatter, mediaTypeHeaderValue, new double?(1.0), MediaTypeFormatterMatchRanking.MatchOnRequestMediaType);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x000081D0 File Offset: 0x000063D0
		protected virtual MediaTypeFormatterMatch MatchType(Type type, MediaTypeFormatter formatter)
		{
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			if (!this.ExcludeMatchOnTypeOnly)
			{
				MediaTypeHeaderValue mediaType = formatter.SupportedMediaTypes.FirstOrDefault<MediaTypeHeaderValue>();
				return new MediaTypeFormatterMatch(formatter, mediaType, new double?(1.0), MediaTypeFormatterMatchRanking.MatchOnCanWriteType);
			}
			return null;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00008230 File Offset: 0x00006430
		protected virtual IEnumerable<MediaTypeWithQualityHeaderValue> SortMediaTypeWithQualityHeaderValuesByQFactor(ICollection<MediaTypeWithQualityHeaderValue> headerValues)
		{
			if (headerValues == null)
			{
				throw Error.ArgumentNull("headerValues");
			}
			if (headerValues.Count > 1)
			{
				return headerValues.OrderByDescending((MediaTypeWithQualityHeaderValue m) => m, MediaTypeWithQualityHeaderValueComparer.QualityComparer).ToArray<MediaTypeWithQualityHeaderValue>();
			}
			return headerValues;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00008288 File Offset: 0x00006488
		protected virtual IEnumerable<StringWithQualityHeaderValue> SortStringWithQualityHeaderValuesByQFactor(ICollection<StringWithQualityHeaderValue> headerValues)
		{
			if (headerValues == null)
			{
				throw Error.ArgumentNull("headerValues");
			}
			if (headerValues.Count > 1)
			{
				return headerValues.OrderByDescending((StringWithQualityHeaderValue m) => m, StringWithQualityHeaderValueComparer.QualityComparer).ToArray<StringWithQualityHeaderValue>();
			}
			return headerValues;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000082DB File Offset: 0x000064DB
		protected virtual MediaTypeFormatterMatch UpdateBestMatch(MediaTypeFormatterMatch current, MediaTypeFormatterMatch potentialReplacement)
		{
			if (potentialReplacement == null)
			{
				return current;
			}
			if (current == null)
			{
				return potentialReplacement;
			}
			if (potentialReplacement.Quality <= current.Quality)
			{
				return current;
			}
			return potentialReplacement;
		}
	}
}
